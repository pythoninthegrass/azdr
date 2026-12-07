"""Locations of the gitignored local data under .tools/, shared by every worktree of this repo."""
import os
from pathlib import Path

REPO_ROOT = Path(__file__).resolve().parents[1]


def tools_data(repo_root: Path) -> Path:
    """Return the .tools directory of the main checkout, so linked worktrees share one copy."""
    override = os.environ.get("AD_TOOLS_DIR")
    if override:
        return Path(override)
    git = repo_root / ".git"
    if git.is_file():
        # A linked worktree's .git file points at <main>/.git/worktrees/<name>.
        gitdir = Path(git.read_text(encoding="utf-8").split("gitdir:", 1)[1].strip())
        if not gitdir.is_absolute():
            gitdir = repo_root / gitdir
        return Path(os.path.normpath(gitdir)).parents[2] / ".tools"
    return repo_root / ".tools"


TOOLS_DATA = tools_data(REPO_ROOT)
EXTRACTED_ASSETS = TOOLS_DATA / "extracted_assets"
COMMUNITY = TOOLS_DATA / "community"
DISC_DIR = TOOLS_DATA / "disc"
DISC_IMAGE = DISC_DIR / "Azure Dreams.bin"
