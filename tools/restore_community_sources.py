"""Rebuild the sibling community/ raw-sources folder from hash-verified committed copies."""
from pathlib import Path
import hashlib
import json
import subprocess
import sys
from workspace_paths import TOOLS_DATA

PROJECT = Path(__file__).resolve().parents[1]
MAIN_REPO = TOOLS_DATA.parent
INIT_COMMIT = "2caca86271e1da668050b4f5cd1fe2d4a0d2ad8b"
COMMUNITY = TOOLS_DATA / "community"
SOURCES = PROJECT / "docs/community/sources"
DOCS = ["Azure Dreams - Items List - PlayStation - By Thundercleese - GameFAQs.mhtml",
        "AzureDreams_GameObjectives.ods",
        "Baldwin's Enemy Monster Compendium - Google Planilhas.pdf",
        "JustDevin's Azure Dreams Stuff - Google Planilhas.pdf"]
ROOT_PNGS = ["guy.png", "kewne.png", "koh-walking-animation.png", "monsters.png", "monsters2.png"]
INIT_PATHS = {"guy.png": "Assets/AzureDreams/Sprites/Characters/Guy/Community/guy.png",
              "koh-walking-animation.png": "Assets/AzureDreams/Sprites/Characters/Koh/Community/koh-walking-animation.png",
              "monsters.png": "Assets/AzureDreams/Sprites/Monsters/Community/Sheets/monsters.png",
              "monsters2.png": "Assets/AzureDreams/Sprites/Monsters/Community/Sheets/monsters2.png"}
FRAME_DIR = "Assets/AzureDreams/Sprites/Monsters/Community/"


def sha256(path: Path) -> str:
    return hashlib.sha256(path.read_bytes()).hexdigest()


def git_blob(commit: str, path: str) -> bytes:
    result = subprocess.run(["git", "-C", str(MAIN_REPO), "show", f"{commit}:{path}"],
                            capture_output=True, check=True)
    return result.stdout


def place(community: Path, name: Path, data: bytes, expected: dict) -> str:
    target = community / name
    digest = hashlib.sha256(data).hexdigest()
    if target.is_file():
        existing = target.read_bytes()
        if hashlib.sha256(existing).hexdigest() == expected["sha256"]:
            return "already present"
        raise RuntimeError(f"{target} exists with different bytes; refusing to overwrite")
    if digest != expected["sha256"]:
        raise RuntimeError(f"{name} bytes do not match the recorded hash ({digest})")
    community.mkdir(parents=True, exist_ok=True)
    target.parent.mkdir(parents=True, exist_ok=True)
    target.write_bytes(data)
    return "restored"


def main() -> int:
    if len(sys.argv) > 2:
        print(__doc__)
        print("usage: restore_community_sources.py [--community <dir>]")
        return 2
    community = Path(sys.argv[2]) if sys.argv[1:2] == ["--community"] else COMMUNITY
    try:
        manifest = {entry["file"]: entry for entry in
                    json.loads((PROJECT / "docs/community/source_manifest.json").read_text(encoding="utf-8"))}
        inventory = json.loads((PROJECT / "docs/community/sprite_inventory.json").read_text(encoding="utf-8"))
    except (OSError, ValueError, KeyError) as error:
        print(f"FAIL: cannot read the committed manifests: {error}", file=sys.stderr)
        return 1
    by_source = {entry["source"]: entry for entry in inventory["images"]}
    failures = []
    counts = {"restored": 0, "already present": 0}
    try:
        for name in DOCS:
            source = SOURCES / name
            committed = sha256(source)
            if committed != manifest[name]["sha256"]:
                failures.append(f"committed copy of {name} does not match the manifest ({committed})")
                continue
            status = place(community, Path(name), source.read_bytes(), manifest[name])
            counts[status] += 1
            print(f"{status}: {name}")
        for name in ROOT_PNGS:
            if name == "kewne.png":
                # The init commit kept the pack kewne as kewne2.png under a different name.
                blob = git_blob(INIT_COMMIT, "Assets/AzureDreams/Sprites/Characters/Kewne/Community/kewne2.png")
            else:
                blob = git_blob(INIT_COMMIT, INIT_PATHS[name])
            status = place(community, Path(name), blob, manifest[name])
            counts[status] += 1
            print(f"{status}: {name}")
        listing = subprocess.run(["git", "-C", str(MAIN_REPO), "ls-tree", "-r", INIT_COMMIT, "--", FRAME_DIR],
                                 capture_output=True, check=True, text=True).stdout.splitlines()
        frames = 0
        for line in listing:
            fields = line.split("\t", 1)
            if len(fields) != 2:
                failures.append(f"unexpected ls-tree line: {line}")
                continue
            mode_kind, path = fields
            if not mode_kind.startswith("100644 blob "):
                continue
            if "frame_" not in path or not path.endswith(".png"):
                continue
            name = path.rsplit("/", 1)[1]
            if ".." in Path(name).parts:
                failures.append(f"init frame path escapes the target directory: {path}")
                continue
            entry = by_source.get("community/monster_animations/" + name)
            if entry is None:
                failures.append(f"init frame {name} has no sprite_inventory.json entry")
                continue
            data = git_blob(INIT_COMMIT, path)
            status = place(community / "monster_animations", Path(name), data, entry)
            counts[status] += 1
            frames += 1
        print(f"init-commit frames processed: {frames}")
        print("counts:", counts)
    except (subprocess.CalledProcessError, OSError, ValueError, RuntimeError) as error:
        print(f"FAIL: {error}", file=sys.stderr)
        failures.append(str(error))
    for line in failures:
        print(f"FAIL: {line}", file=sys.stderr)
    return 1 if failures else 0


if __name__ == "__main__":
    raise SystemExit(main())