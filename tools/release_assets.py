"""Pack, restore, and publish the Unity asset bundle kept outside Git."""

import argparse
import hashlib
import json
import os
import re
import shutil
import subprocess
import tempfile
import zipfile
from pathlib import Path, PurePosixPath


ROOT = Path(__file__).resolve().parents[1]
REPOSITORY = "pythoninthegrass/azdr"
BUNDLE = "unity-assets.zip"
LOCK = "unity-assets.lock.json"
MAX_GIT_BLOB = 5 * 1024 * 1024
MAX_RECOMP_OVERLAY = 40 * 1024 * 1024
RECOMP_IMPORT = "1d14a94b8453b3cd4141aa31d86fd56e978a60d6"
RECOMP_OVERLAY = re.compile(r"recomp/generated/overlays_static(?:_[0-9]{4})?\.c")
PAYLOAD_PATTERN = (
    r"^(?:(?:Assets/|Packages/(?!.*(?:^|/)Documentation~/)).*\.(?i:3dm|aif|aiff|bmp|bytes|dds|dll|dxt5z|exr|"
    r"fbx|flac|gif|jpeg|jpg|mov|mp3|mp4|obj|ogg|otf|png|psd|tga|tif|tiff|ttf|wav|webm|webp)"
    r"|Assets/(?:AzureDreams/(?:Data/Community|Resources|Sprites)|StreamingAssets)/.*\.json)$"
)
PAYLOAD = re.compile(PAYLOAD_PATTERN)


def is_payload(name):
    return PAYLOAD.fullmatch(name) is not None


def git(root, *args):
    return subprocess.check_output(["git", *args], cwd=root)


def digest(path):
    with path.open("rb") as source:
        return hashlib.file_digest(source, "sha256").hexdigest()


def bundle_target(root, name):
    relative = PurePosixPath(name)
    if (
        relative.as_posix() != name
        or ".." in relative.parts
        or "\\" in name
        or ":" in name
        or not is_payload(name)
    ):
        raise ValueError(f"invalid bundle path: {name}")
    target = root.resolve().joinpath(*relative.parts)
    if target.resolve() != target or target.is_symlink():
        raise ValueError(f"bundle path points through a symlink: {name}")
    return target


def pack(root, archive, names):
    names = sorted(set(names))
    if not names:
        raise ValueError("no Unity assets to pack; restore the existing bundle first")
    archive.parent.mkdir(parents=True, exist_ok=True)
    with tempfile.TemporaryDirectory(dir=archive.parent) as temporary:
        staged = Path(temporary) / BUNDLE
        with zipfile.ZipFile(staged, "w") as bundle:
            for name in names:
                source = bundle_target(root, name)
                if not source.is_file():
                    raise ValueError(f"not a regular asset: {name}")
                member = zipfile.ZipInfo(name)
                member.compress_type = zipfile.ZIP_DEFLATED
                member.file_size = source.stat().st_size
                with (
                    source.open("rb") as contents,
                    bundle.open(member, "w") as destination,
                ):
                    shutil.copyfileobj(contents, destination)
        staged.replace(archive)


def restore(root, archive, expected_digest):
    verify(archive, expected_digest)
    with (
        tempfile.TemporaryDirectory(dir=root) as temporary,
        zipfile.ZipFile(archive) as bundle,
    ):
        pending = {}
        seen = set()
        for member in bundle.infolist():
            name = member.filename
            target = bundle_target(root, name)
            if name.casefold() in seen:
                raise ValueError(f"duplicate bundle path: {name}")
            seen.add(name.casefold())
            with bundle.open(member) as contents:
                if target.exists():
                    if not target.is_file() or (
                        digest(target)
                        != hashlib.file_digest(contents, "sha256").hexdigest()
                    ):
                        raise ValueError(f"local file differs: {name}")
                    continue
                staged = Path(temporary) / str(len(pending))
                with staged.open("wb") as destination:
                    shutil.copyfileobj(contents, destination)
                pending[name] = staged
        for name, staged in pending.items():
            target = bundle_target(root, name)
            target.parent.mkdir(parents=True, exist_ok=True)
            os.link(staged, target)


def verify(archive, expected_digest):
    if digest(archive) != expected_digest:
        raise ValueError(f"SHA-256 does not match {LOCK}: {archive}")


def local_payloads(root):
    listing = git(root, "ls-files", "-z", "--", "Assets", "Packages")
    paths = {os.fsdecode(name) for name in listing.split(b"\0") if name}
    return {
        candidate
        for path in paths
        if is_payload(candidate := path.removesuffix(".meta"))
    }


def check_tree(root, revision, *, legacy_recomp=False):
    for entry in git(root, "ls-tree", "-rlz", revision).split(b"\0"):
        if not entry:
            continue
        header, path = entry.split(b"\t", 1)
        _, kind, _, size = header.split()
        name = os.fsdecode(path)
        policy_name = f"recomp/{name}" if legacy_recomp else name
        if is_payload(name) or (
            name.startswith(".tools/")
            and name != ".tools/disc/.gitkeep"
            and not (legacy_recomp and name == ".tools/.gitkeep")
        ):
            yield f"{revision[:12]}: bundle or local-only file is tracked: {name}"
        elif kind == b"blob":
            limit = (
                MAX_RECOMP_OVERLAY
                if RECOMP_OVERLAY.fullmatch(policy_name)
                else MAX_GIT_BLOB
            )
            if int(size) > limit:
                yield (
                    f"{revision[:12]}: file exceeds {limit // (1024 * 1024)} MiB: {name}"
                )


def release_tag(root):
    changelog = (root / "CHANGELOG.md").read_text(encoding="utf-8")
    version = r"[0-9]+\.[0-9]+\.[0-9]+(?:-[0-9A-Za-z.-]+)?(?:\+[0-9A-Za-z.-]+)?"
    heading = re.search(
        rf"^## (?:({version})|\[({version})\]\([^\n]+\))"
        r"(?: \([0-9]{4}-[0-9]{2}-[0-9]{2}\))?[ \t]*$",
        changelog,
        re.MULTILINE,
    )
    if not heading:
        raise ValueError("No release version heading found in CHANGELOG.md")
    return "v" + (heading[1] or heading[2])


def gh(*args):
    return subprocess.check_output(
        ["gh", "release", *args, "--repo", REPOSITORY], text=True
    )


def upload(root, archive, expected_digest):
    if archive.name != BUNDLE:
        raise ValueError(f"release asset must be named {BUNDLE}")
    verify(archive, expected_digest)
    tag = release_tag(root)
    view = ("view", tag, "--json", "isDraft,targetCommitish,assets")
    release = json.loads(gh(*view))
    target = release["targetCommitish"]
    if not re.fullmatch(r"[0-9a-f]{40}", target):
        raise ValueError(f"{tag} must target an exact Git commit")
    release_lock = json.loads(git(root, "show", f"{target}:{LOCK}"))
    if release_lock["sha256"] != expected_digest:
        raise ValueError(f"bundle does not match the lock at {tag}'s target commit")

    if release["isDraft"] and all(
        asset["name"] != BUNDLE for asset in release["assets"]
    ):
        gh("upload", tag, str(archive))
        release = json.loads(gh(*view))
        if release["targetCommitish"] != target:
            raise ValueError(f"{tag}'s target commit changed during upload")

    if not any(
        asset["name"] == BUNDLE
        and asset["state"] == "uploaded"
        and asset["digest"] == f"sha256:{expected_digest}"
        for asset in release["assets"]
    ):
        raise ValueError(f"could not verify the uploaded {BUNDLE} on {tag}")
    if not release["isDraft"]:
        return f"{tag} is already published with the verified {BUNDLE}.\n"
    return gh("edit", tag, "--draft=false")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    commands = parser.add_subparsers(dest="command", required=True)
    pack_command = commands.add_parser(
        "pack", help="Build the archive and update its checksum lock"
    )
    pack_command.add_argument("archive", type=Path)
    restore_command = commands.add_parser(
        "restore", help="Restore the locked archive before opening Unity"
    )
    restore_command.add_argument("--archive", type=Path)
    restore_command.add_argument(
        "--tag", help="Download the archive from a different release tag"
    )
    upload_command = commands.add_parser(
        "upload",
        help="Attach the locked archive, verify it on GitHub, and publish the draft",
    )
    upload_command.add_argument("archive", type=Path)
    guard = commands.add_parser(
        "guard", help="Check the Git tree and any commits after --base"
    )
    guard.add_argument("--base")
    args = parser.parse_args()
    lock = ROOT / LOCK

    if args.command == "guard":
        revisions = ["HEAD"]
        if args.base:
            revisions = (
                git(ROOT, "rev-list", f"{args.base}..HEAD").decode().splitlines()
                or revisions
            )
        # Only the imported second-parent history used the standalone layout.
        legacy_revisions = set()
        if RECOMP_IMPORT in revisions:
            legacy_revisions.update(
                git(ROOT, "rev-list", f"{RECOMP_IMPORT}^2").decode().splitlines()
            )
        violations = [
            problem
            for revision in revisions
            for problem in check_tree(
                ROOT, revision, legacy_recomp=revision in legacy_revisions
            )
        ]
        if violations:
            parser.exit(1, "\n".join(violations) + "\n")
        return

    try:
        if args.command == "pack":
            pack(ROOT, args.archive, local_payloads(ROOT))
            lock.write_text(
                json.dumps({"sha256": digest(args.archive)}, indent=2) + "\n"
            )
            print(f"Packed {args.archive}; updated {LOCK}")
            return

        expected_digest = json.loads(lock.read_text())["sha256"]
        if args.command == "upload":
            print(upload(ROOT, args.archive, expected_digest), end="")
        elif args.archive:
            restore(ROOT, args.archive, expected_digest)
        else:
            with tempfile.TemporaryDirectory() as temporary:
                archive = Path(temporary) / BUNDLE
                gh(
                    "download",
                    args.tag or release_tag(ROOT),
                    "--pattern",
                    BUNDLE,
                    "--dir",
                    temporary,
                )
                restore(ROOT, archive, expected_digest)
    except (
        OSError,
        ValueError,
        KeyError,
        subprocess.CalledProcessError,
        zipfile.BadZipFile,
    ) as error:
        parser.exit(1, f"{error}\n")


if __name__ == "__main__":
    main()
