import os
import sys
import unittest
from pathlib import Path
from tempfile import TemporaryDirectory
from unittest import mock

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from workspace_paths import tools_data


class ToolsDataTests(unittest.TestCase):
    def test_plain_checkout_uses_its_own_tools_directory(self):
        with TemporaryDirectory() as directory:
            repo = Path(directory) / "repo"
            (repo / ".git").mkdir(parents=True)
            self.assertEqual(tools_data(repo), repo / ".tools")

    def test_linked_worktree_uses_the_main_checkout_tools_directory(self):
        with TemporaryDirectory() as directory:
            main = Path(directory) / "main"
            worktree = Path(directory) / "main.task-1"
            (main / ".git/worktrees/task-1").mkdir(parents=True)
            worktree.mkdir()
            (worktree / ".git").write_text(f"gitdir: {main}/.git/worktrees/task-1\n")
            self.assertEqual(tools_data(worktree), main / ".tools")

    def test_environment_override_wins(self):
        with TemporaryDirectory() as directory:
            repo = Path(directory) / "repo"
            (repo / ".git").mkdir(parents=True)
            with mock.patch.dict(os.environ, {"AD_TOOLS_DIR": "/somewhere/else"}):
                self.assertEqual(tools_data(repo), Path("/somewhere/else"))


if __name__ == "__main__":
    unittest.main()
