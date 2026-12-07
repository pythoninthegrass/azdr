import os
import subprocess
import sys
import unittest
from pathlib import Path
from tempfile import TemporaryDirectory
from unittest import mock

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from bump_submodule import BumpError, bump

GIT_ENV = {
    "GIT_CONFIG_GLOBAL": os.devnull,
    "GIT_CONFIG_SYSTEM": os.devnull,
    "GIT_CONFIG_COUNT": "2",
    "GIT_CONFIG_KEY_0": "protocol.file.allow",
    "GIT_CONFIG_VALUE_0": "always",
    "GIT_CONFIG_KEY_1": "commit.gpgsign",
    "GIT_CONFIG_VALUE_1": "false",
    "GIT_AUTHOR_NAME": "Test",
    "GIT_AUTHOR_EMAIL": "test@example.com",
    "GIT_COMMITTER_NAME": "Test",
    "GIT_COMMITTER_EMAIL": "test@example.com",
}


def git(cwd, *args):
    return subprocess.run(
        ["git", *args], cwd=cwd, check=True, capture_output=True, text=True
    ).stdout.strip()


def commit_file(repo, name, text, message):
    (Path(repo) / name).write_text(text)
    git(repo, "add", name)
    git(repo, "commit", "-m", message)
    return git(repo, "rev-parse", "HEAD")


class BumpSubmoduleTests(unittest.TestCase):
    def setUp(self):
        patcher = mock.patch.dict(os.environ, GIT_ENV)
        patcher.start()
        self.addCleanup(patcher.stop)
        tmp = TemporaryDirectory()
        self.addCleanup(tmp.cleanup)
        root = Path(tmp.name)

        seed = root / "seed"
        seed.mkdir()
        git(seed, "init", "-q", "-b", "master")
        self.first = commit_file(seed, "a.txt", "1", "feat: first")
        self.origin = root / "engine.git"
        git(root, "clone", "-q", "--bare", str(seed), str(self.origin))

        self.parent = root / "parent"
        self.parent.mkdir()
        git(self.parent, "init", "-q", "-b", "main")
        commit_file(self.parent, "README.md", "x", "chore: init")
        git(self.parent, "submodule", "add", "-q", str(self.origin), "recomp/engine")
        git(self.parent, "commit", "-q", "-m", "chore: add engine")
        self.sub = self.parent / "recomp" / "engine"

    def advance_and_push(self, name="b.txt", message="feat: second"):
        sha = commit_file(self.sub, name, "2", message)
        git(self.sub, "push", "-q", "origin", "HEAD:refs/heads/master")
        return sha

    def test_bumps_the_pin_to_a_pushed_submodule_head(self):
        new = self.advance_and_push()
        message = bump(self.parent, "recomp/engine")
        self.assertEqual(git(self.parent, "rev-parse", "HEAD:recomp/engine"), new)
        self.assertEqual(git(self.parent, "log", "-1", "--format=%s"), message)
        self.assertEqual(
            message, f"chore(recomp): bump engine to {new[:8]} (feat: second)"
        )
        self.assertEqual(
            git(self.parent, "show", "--name-only", "--format=", "HEAD"),
            "recomp/engine",
        )

    def test_commits_only_the_submodule_even_with_other_staged_changes(self):
        self.advance_and_push()
        (self.parent / "other.txt").write_text("o")
        git(self.parent, "add", "other.txt")
        bump(self.parent, "recomp/engine")
        self.assertEqual(
            git(self.parent, "show", "--name-only", "--format=", "HEAD"),
            "recomp/engine",
        )
        self.assertEqual(
            git(self.parent, "diff", "--cached", "--name-only"), "other.txt"
        )

    def test_does_nothing_when_the_pin_is_current(self):
        before = git(self.parent, "rev-parse", "HEAD")
        self.assertIsNone(bump(self.parent, "recomp/engine"))
        self.assertEqual(git(self.parent, "rev-parse", "HEAD"), before)

    def test_refuses_a_dirty_submodule(self):
        self.advance_and_push()
        (self.sub / "a.txt").write_text("dirty")
        before = git(self.parent, "rev-parse", "HEAD")
        with self.assertRaisesRegex(BumpError, "uncommitted"):
            bump(self.parent, "recomp/engine")
        self.assertEqual(git(self.parent, "rev-parse", "HEAD"), before)

    def test_refuses_a_head_that_is_not_on_a_remote_branch(self):
        commit_file(self.sub, "b.txt", "2", "feat: local only")
        before = git(self.parent, "rev-parse", "HEAD")
        with self.assertRaisesRegex(BumpError, "not on any remote branch"):
            bump(self.parent, "recomp/engine")
        self.assertEqual(git(self.parent, "rev-parse", "HEAD"), before)

    def test_checks_out_the_given_ref_before_bumping(self):
        new = self.advance_and_push()
        git(self.sub, "checkout", "-q", "--detach", self.first)
        bump(self.parent, "recomp/engine", "origin/master")
        self.assertEqual(git(self.parent, "rev-parse", "HEAD:recomp/engine"), new)
        self.assertEqual(git(self.sub, "rev-parse", "HEAD"), new)

    def test_rejects_an_unknown_ref(self):
        with self.assertRaisesRegex(BumpError, "unknown ref"):
            bump(self.parent, "recomp/engine", "no-such-ref")


if __name__ == "__main__":
    unittest.main()
