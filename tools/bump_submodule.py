"""Pin a submodule to its current (or a given) commit and commit only that pointer."""

import argparse
import subprocess
import sys
from pathlib import Path, PurePosixPath

ROOT = Path(__file__).resolve().parents[1]
DEFAULT_SUBMODULE = "recomp/psxrecomp"


class BumpError(Exception):
    pass


def git(cwd, *args):
    result = subprocess.run(["git", *args], cwd=cwd, capture_output=True, text=True)
    if result.returncode:
        raise BumpError(f"git {' '.join(args)} failed: {result.stderr.strip()}")
    return result.stdout.strip()


def checkout_ref(sub, ref):
    git(sub, "fetch", "--quiet", "origin")
    try:
        git(sub, "rev-parse", "--verify", "--quiet", f"{ref}^{{commit}}")
    except BumpError:
        raise BumpError(f"unknown ref: {ref}") from None
    git(sub, "checkout", "--quiet", "--detach", ref)


def require_publishable(sub):
    if git(sub, "status", "--porcelain"):
        raise BumpError("submodule has uncommitted changes; commit or stash them first")
    remotes = [
        line.strip()
        for line in git(sub, "branch", "-r", "--contains", "HEAD").splitlines()
        if "->" not in line
    ]
    if not remotes:
        raise BumpError("submodule HEAD is not on any remote branch; push it first")


def commit_message(sub, path):
    parts = PurePosixPath(path).parts
    scope = f"({parts[-2]})" if len(parts) > 1 else ""
    sha, subject = git(sub, "log", "-1", "--format=%H%x00%s").split("\0")
    return f"chore{scope}: bump {parts[-1]} to {sha[:8]} ({subject})"


def bump(parent, path, ref=None):
    """Return the commit message, or None when the pin is already current."""
    sub = Path(parent) / path
    if ref:
        checkout_ref(sub, ref)
    require_publishable(sub)
    head = git(sub, "rev-parse", "HEAD")
    pinned = git(parent, "ls-files", "-s", "--", path).split()[1]
    if pinned == head:
        return None
    message = commit_message(sub, path)
    git(parent, "add", "--", path)
    git(parent, "submodule", "update", "--init", "--recursive", "--", path)
    git(parent, "commit", "-m", message, "--", path)
    return message


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument(
        "ref", nargs="?", help="commit, tag, or remote branch to check out first"
    )
    parser.add_argument(
        "--path",
        default=DEFAULT_SUBMODULE,
        help="submodule path (default: %(default)s)",
    )
    args = parser.parse_args()
    try:
        message = bump(ROOT, args.path, args.ref)
    except BumpError as error:
        sys.exit(f"error: {error}")
    print(message or f"{args.path} is already pinned to its current commit")


if __name__ == "__main__":
    main()
