"""Exercise the asset bundle boundary and the clean checkout restore."""

import json
import tempfile
import unittest
import zipfile
from pathlib import Path
from unittest.mock import call, patch

from tools import release_assets


class ReleaseAssetsTest(unittest.TestCase):
    def setUp(self):
        workspace = tempfile.TemporaryDirectory()
        self.addCleanup(workspace.cleanup)
        self.root = Path(workspace.name)
        self.texture = "Assets/StreamingAssets/HdArt/Town/sample.dxt5z"
        self.archive = self.root / "unity-assets.zip"

    def write(self, name, data):
        target = self.root / name
        target.parent.mkdir(parents=True, exist_ok=True)
        target.write_bytes(data)
        return target

    def test_asset_policy_preserves_unity_source_and_sidecars(self):
        for name in (
            self.texture,
            "Assets/Town.PNG",
            "Assets/AzureDreams/Resources/Town/generated.json",
            "Packages/embedded/Runtime/plugin.dll",
        ):
            self.assertTrue(release_assets.is_payload(name), name)

        for name in (
            self.texture + ".meta",
            "Assets/Scenes/Town.unity",
            "Assets/Town.prefab",
            "Assets/Player.cs",
            "Assets/Town.mat",
            "Packages/embedded/package.json",
            "Packages/embedded/Documentation~/Images/guide.png",
            ".tools/disc/Azure Dreams.bin",
            "docs/diagram.png",
        ):
            self.assertFalse(release_assets.is_payload(name), name)

    def test_guard_allows_only_expected_generated_overlay_sizes(self):
        allowed = (
            ("recomp/generated/overlays_static.c", 40 * 1024 * 1024),
            ("recomp/generated/overlays_static_0003.c", 35 * 1024 * 1024),
        )
        rejected = (
            ("recomp/generated/overlays_static_0004.c", 40 * 1024 * 1024 + 1),
            ("recomp/generated/overlays_static_0003.bin", 6 * 1024 * 1024),
            ("generated/overlays_static_0003.c", 6 * 1024 * 1024),
            ("recomp/other/overlays_static.c", 6 * 1024 * 1024),
        )
        listing = b"".join(
            f"100644 blob {'0' * 40} {size}\t{path}\0".encode()
            for path, size in (*allowed, *rejected)
        )
        with patch.object(release_assets, "git", return_value=listing):
            violations = list(release_assets.check_tree(self.root, "HEAD"))

        self.assertEqual(
            [problem.split(": ")[-1] for problem in violations],
            [path for path, _ in rejected],
        )

    def test_round_trip_is_repeatable_and_preserves_sidecar(self):
        texture = self.write(self.texture, b"original")
        meta = self.write(self.texture + ".meta", b"guid: existing")
        release_assets.pack(self.root, self.archive, [self.texture])
        digest = release_assets.digest(self.archive)
        texture.unlink()

        release_assets.restore(self.root, self.archive, digest)
        release_assets.restore(self.root, self.archive, digest)
        self.assertEqual(texture.read_bytes(), b"original")
        self.assertEqual(meta.read_bytes(), b"guid: existing")

    def test_restore_does_not_overwrite_local_edits_or_partially_restore(self):
        texture = self.write(self.texture, b"original")
        portrait = self.write("Assets/portrait.png", b"portrait")
        release_assets.pack(
            self.root, self.archive, [self.texture, "Assets/portrait.png"]
        )
        portrait.unlink()
        texture.write_bytes(b"local edit")

        with self.assertRaisesRegex(ValueError, "local file differs"):
            release_assets.restore(
                self.root, self.archive, release_assets.digest(self.archive)
            )

        self.assertFalse(portrait.exists())
        self.assertEqual(texture.read_bytes(), b"local edit")

    def test_restore_rejects_bad_digest_and_unapproved_paths(self):
        with zipfile.ZipFile(self.archive, "w") as bundle:
            bundle.writestr(self.texture, b"texture")
            bundle.writestr("Assets/../../outside.png", b"outside")

        with self.assertRaisesRegex(ValueError, "SHA-256"):
            release_assets.restore(self.root, self.archive, "0" * 64)
        with self.assertRaisesRegex(ValueError, "invalid bundle path"):
            release_assets.restore(
                self.root, self.archive, release_assets.digest(self.archive)
            )

        self.assertFalse((self.root / self.texture).exists())

    def test_pack_preserves_previous_archive_on_failure(self):
        self.write(self.texture, b"original")
        release_assets.pack(self.root, self.archive, [self.texture])
        digest = release_assets.digest(self.archive)
        with self.assertRaisesRegex(ValueError, "not a regular asset"):
            release_assets.pack(self.root, self.archive, ["Assets/missing.png"])
        self.assertEqual(release_assets.digest(self.archive), digest)

    def test_upload_publishes_only_after_verifying_the_attachment(self):
        self.write(self.texture, b"original")
        self.write("CHANGELOG.md", b"# Changelog\n\n## 0.1.0 (2026-12-07)\n")
        release_assets.pack(self.root, self.archive, [self.texture])
        digest = release_assets.digest(self.archive)
        target = "a" * 40
        draft = {"isDraft": True, "targetCommitish": target, "assets": []}
        attachment = {
            "name": self.archive.name,
            "state": "uploaded",
            "digest": f"sha256:{digest}",
        }
        ready = {**draft, "assets": [attachment]}
        view = call("view", "v0.1.0", "--json", "isDraft,targetCommitish,assets")
        publish = call("edit", "v0.1.0", "--draft=false")

        with (
            patch.object(
                release_assets,
                "gh",
                side_effect=[json.dumps(draft), "", json.dumps(ready), "published"],
            ) as gh,
            patch.object(
                release_assets, "git", return_value=json.dumps({"sha256": digest})
            ) as git,
        ):
            self.assertEqual(
                release_assets.upload(self.root, self.archive, digest), "published"
            )
            git.assert_called_once_with(
                self.root, "show", f"{target}:{release_assets.LOCK}"
            )
            self.assertEqual(
                gh.call_args_list,
                [view, call("upload", "v0.1.0", str(self.archive)), view, publish],
            )

        with (
            patch.object(release_assets, "gh", return_value=json.dumps(draft)) as gh,
            patch.object(release_assets, "git", return_value='{"sha256": "different"}'),
        ):
            with self.assertRaisesRegex(ValueError, "does not match the lock"):
                release_assets.upload(self.root, self.archive, digest)
            gh.assert_called_once()

        with patch.object(
            release_assets, "git", return_value=json.dumps({"sha256": digest})
        ):
            for existing, expected_calls in (
                (ready, [view, publish]),
                ({**ready, "isDraft": False}, [view]),
            ):
                with (
                    self.subTest(is_draft=existing["isDraft"]),
                    patch.object(
                        release_assets, "gh", return_value=json.dumps(existing)
                    ) as gh,
                ):
                    release_assets.upload(self.root, self.archive, digest)
                    self.assertEqual(gh.call_args_list, expected_calls)

            for bad_asset in (
                {**attachment, "digest": "sha256:wrong"},
                {**attachment, "digest": None},
                {**attachment, "state": "starter"},
            ):
                with (
                    self.subTest(asset=bad_asset),
                    patch.object(
                        release_assets,
                        "gh",
                        side_effect=[
                            json.dumps(draft),
                            "",
                            json.dumps({**draft, "assets": [bad_asset]}),
                        ],
                    ) as gh,
                ):
                    with self.assertRaisesRegex(ValueError, "could not verify"):
                        release_assets.upload(self.root, self.archive, digest)
                    self.assertEqual(
                        gh.call_args_list,
                        [view, call("upload", "v0.1.0", str(self.archive)), view],
                    )

    def test_release_tag_uses_first_version_heading_with_a_compare_link(self):
        self.write(
            "CHANGELOG.md",
            b"# Changelog\n\n## Unreleased\n\n"
            b"## [0.2.0](https://example.com/compare/v0.1.0...v0.2.0) (2026-12-08)\n\n"
            b"## 0.1.0 (2026-12-07)\n",
        )
        self.assertEqual(release_assets.release_tag(self.root), "v0.2.0")

    def test_release_tag_reports_missing_version_heading(self):
        self.write("CHANGELOG.md", b"# Changelog\n\n## Unreleased\n")
        with self.assertRaisesRegex(ValueError, "version heading.*CHANGELOG.md"):
            release_assets.release_tag(self.root)
