import subprocess
import tempfile
import unittest
from pathlib import Path
from unittest.mock import Mock

from tools import watch_upstream as watch


class UpstreamRangeTests(unittest.TestCase):
    def setUp(self):
        directory = tempfile.TemporaryDirectory()
        self.addCleanup(directory.cleanup)
        self.repo = Path(directory.name)
        self.git("init", "-q")
        self.git("config", "user.email", "test@example.com")
        self.git("config", "user.name", "Upstream Test")
        self.base = self.commit("README.md", "upstream baseline")

    def git(self, *args):
        return subprocess.check_output(
            ["git", "-C", self.repo, *args], text=True
        ).strip()

    def commit(self, path, message):
        file = self.repo / path
        file.parent.mkdir(parents=True, exist_ok=True)
        file.write_text(message)
        self.git("add", "--", path)
        self.git("commit", "-qm", message)
        return self.git("rev-parse", "HEAD")

    def test_unchanged_and_generated_only_batches(self):
        self.assertEqual(watch.scan(self.repo, self.base, self.base).kind, "unchanged")
        head = self.commit("UserSettings/layout", "generated settings")
        self.assertEqual(watch.scan(self.repo, self.base, head).kind, "skip")

    def test_bundle_and_asset_changes_are_reviewable(self):
        self.commit("Assets/Monster.png.meta", "Update importer")
        head = self.commit("release-assets.lock.json", "Update bundle")
        batch = watch.scan(self.repo, self.base, head)
        self.assertEqual(batch.kind, "review")
        self.assertIn("Assets/Monster.png.meta", batch.paths)
        self.assertIn("release-assets.lock.json", batch.paths)
        self.assertIn("Update bundle", batch.commits)

    def test_rewrite_holds_checkpoint(self):
        old_head = self.commit("Assets/Monster.png", "original history")
        self.git("checkout", "--detach", self.base)
        new_head = self.commit("Assets/Monster.png", "replacement history")
        self.assertEqual(watch.scan(self.repo, old_head, new_head).kind, "rewrite")

    def test_recover_previous_issue_before_reviewing_new_commits(self):
        published = self.commit("Assets/Monster.png", "first batch")
        latest = self.commit("Assets/Hero.png", "second batch")
        batch = watch.scan(self.repo, self.base, latest, published)
        self.assertEqual((batch.kind, batch.head), ("recover", published))

    def test_pending_issue_on_rewritten_history_does_not_advance(self):
        published = self.commit("Assets/Monster.png", "old batch")
        self.git("checkout", "--detach", self.base)
        latest = self.commit("Assets/Hero.png", "replacement batch")
        self.assertEqual(
            watch.scan(self.repo, self.base, latest, published).kind, "rewrite"
        )


class PublishTests(unittest.TestCase):
    base = "a" * 40
    head = "b" * 40

    def setUp(self):
        self.issues = Mock()
        self.tracker = f"Notes\n\n{watch.checkpoint_marker(self.base)}\n"
        self.issues.tracking_body.return_value = self.tracker
        self.issues.find_batch.return_value = None
        self.batch = watch.Batch(
            "review", self.base, self.head, "M\tAssets/A.png", "Fix A"
        )

    def test_failed_checkpoint_update_does_not_duplicate_issue(self):
        self.issues.update_tracker.side_effect = RuntimeError("Temporary failure")
        with self.assertRaises(RuntimeError):
            watch.publish(self.issues, self.batch)
        title, body, label = self.issues.create.call_args.args
        self.assertIn("Assets/A.png", body)
        self.assertIn("No Copilot report", body)
        self.assertEqual(label, "upstream-review")

        self.issues.find_batch.return_value = self.head
        self.issues.update_tracker.side_effect = None
        watch.publish(self.issues, self.batch)
        self.issues.create.assert_called_once()
        self.issues.update_tracker.assert_called_with(
            self.tracker.replace(self.base, self.head)
        )

    def test_stale_rerun_does_not_change_issues_or_tracker(self):
        self.issues.tracking_body.return_value = watch.checkpoint_marker(self.head)
        watch.publish(self.issues, self.batch, "stale report")
        self.issues.create.assert_not_called()
        self.issues.update_tracker.assert_not_called()

    def test_recovery_and_housekeeping_advance_without_creating_issues(self):
        for kind in ("recover", "skip"):
            with self.subTest(kind=kind):
                self.issues.reset_mock()
                watch.publish(self.issues, watch.Batch(kind, self.base, self.head))
                self.issues.create.assert_not_called()
                self.issues.update_tracker.assert_called_once_with(
                    self.tracker.replace(self.base, self.head)
                )

    def test_publish_includes_copilot_checklist(self):
        watch.publish(self.issues, self.batch, "- [ ] Port monster importer fix")
        self.assertIn("Port monster importer fix", self.issues.create.call_args.args[1])

    def test_report_cannot_supply_a_batch_marker(self):
        marker = watch.batch_marker("review", self.base, self.head)
        watch.publish(self.issues, self.batch, f"Attempted marker: {marker}")
        body = self.issues.create.call_args.args[1]
        self.assertEqual(body.count(marker), 1)

    def test_rewrite_issue_does_not_advance_checkpoint(self):
        watch.publish(self.issues, watch.Batch("rewrite", self.base, self.head))
        self.issues.create.assert_called_once()
        self.issues.update_tracker.assert_not_called()
