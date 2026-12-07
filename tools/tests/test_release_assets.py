"""Exercise the asset bundle boundary and the clean checkout restore."""

import json
import tempfile
import unittest
import zipfile
from pathlib import Path
from unittest.mock import patch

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

    def test_upload_uses_the_draft_target_lock(self):
        self.write(self.texture, b"original")
        self.write("version.txt", b"0.1.0\n")
        release_assets.pack(self.root, self.archive, [self.texture])
        digest = release_assets.digest(self.archive)
        target = "a" * 40
        draft = json.dumps({"isDraft": True, "targetCommitish": target})

        with (
            patch.object(release_assets, "gh", side_effect=[draft, "attached"]) as gh,
            patch.object(
                release_assets, "git", return_value=json.dumps({"sha256": digest})
            ) as git,
        ):
            self.assertEqual(
                release_assets.upload(self.root, self.archive, digest), "attached"
            )
            git.assert_called_once_with(
                self.root, "show", f"{target}:{release_assets.LOCK}"
            )
            gh.assert_called_with("upload", "v0.1.0", str(self.archive))

        with (
            patch.object(release_assets, "gh", return_value=draft) as gh,
            patch.object(release_assets, "git", return_value='{"sha256": "different"}'),
        ):
            with self.assertRaisesRegex(ValueError, "does not match the lock"):
                release_assets.upload(self.root, self.archive, digest)
            gh.assert_called_once()
