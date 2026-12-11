import subprocess
import tempfile
import unittest
from pathlib import Path
from unittest.mock import Mock

from tools import watch_upstream as watch


def wrap_report(*lines):
    return "\n".join(["Thinking out loud.", "BEGIN_REPORT", *lines, "END_REPORT"])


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
        self.git("add", "--force", "--", path)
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

    def test_changed_paths_are_not_clipped(self):
        for index in range(1200):
            file = self.repo / "Assets" / f"Generated{index:04d}.png.meta"
            file.parent.mkdir(parents=True, exist_ok=True)
            file.write_text("meta")
        self.git("add", "--all")
        self.git("commit", "-qm", "bulk import")
        head = self.git("rev-parse", "HEAD")
        batch = watch.scan(self.repo, self.base, head)
        self.assertIn("Assets/Generated1199.png.meta", batch.paths)
        self.assertEqual(len(batch.paths.splitlines()), 1200)

    def test_code_patch_covers_scripts_only(self):
        self.commit("Assets/AzureDreams/Scripts/Trap.cs", "stench fix")
        self.commit("Assets/AzureDreams/Resources/Hero.png", "binary art")
        self.commit("Assets/_Recovery/Scratch.cs", "recovery noise")
        head = self.commit("Tools/pivot.py", "pivot tool")
        patch = watch.code_patch(self.repo, self.base, head, 48000)
        self.assertIn("Scripts/Trap.cs", patch)
        self.assertNotIn("Hero.png", patch)
        self.assertNotIn("_Recovery", patch)

    def test_scan_records_language_notes(self):
        self.commit("Assets/Scripts/A.cs", "// poder com afinidade de agua")
        head = self.commit("HANDOFF.md", "Ação nova: o Koh mantém a direção")
        batch = watch.scan(self.repo, self.base, head)
        notes = watch.parse_notes(batch.notes)
        self.assertEqual(notes["Assets/Scripts/A.cs"], watch.LanguageStats(1, 1, 0))
        self.assertEqual(notes["HANDOFF.md"], watch.LanguageStats(1, 1, 0))

    def test_code_patch_drops_portuguese_lines(self):
        file = self.repo / "Assets/Scripts/Trap.cs"
        file.parent.mkdir(parents=True)
        file.write_text("// poder com afinidade de agua\nint Stench = 1;\n")
        self.git("add", "--all")
        self.git("commit", "-qm", "trap")
        head = self.git("rev-parse", "HEAD")
        patch = watch.code_patch(self.repo, self.base, head, 48000)
        self.assertIn("int Stench = 1;", patch)
        self.assertNotIn("afinidade", patch)
        self.assertIn("1 Portuguese lines omitted", patch)

    def test_local_files_lists_tracked_paths(self):
        self.assertEqual(watch.local_files(self.repo), {"README.md"})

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

    def test_publish_includes_validated_copilot_summary(self):
        report = wrap_report("- `Assets/A.png`: Replaces the importer settings.")
        watch.publish(self.issues, self.batch, report)
        body = self.issues.create.call_args.args[1]
        self.assertIn("Replaces the importer settings.", body)

    def test_report_cannot_supply_a_batch_marker(self):
        marker = watch.batch_marker("review", self.base, self.head)
        report = wrap_report(f"- `Assets/A.png`: Attempted marker: {marker}")
        watch.publish(self.issues, self.batch, report)
        body = self.issues.create.call_args.args[1]
        self.assertEqual(body.count(marker), 1)

    def test_unusable_report_is_reported_as_missing(self):
        watch.publish(self.issues, self.batch, "Let me look at the files first.")
        body = self.issues.create.call_args.args[1]
        self.assertIn("No Copilot report", body)
        self.assertNotIn("Let me look", body)

    def test_issue_lists_scripts_without_a_summary(self):
        batch = watch.Batch(
            "review",
            self.base,
            self.head,
            "M\tAssets/A.cs\nM\tAssets/B.cs\nM\tAssets/C.cs",
            "Fix",
            watch.format_notes({"Assets/C.cs": watch.LanguageStats(2, 2, 0)}),
        )
        watch.publish(self.issues, batch, wrap_report("- `Assets/A.cs`: Adds a popup."))
        body = self.issues.create.call_args.args[1]
        self.assertIn("Not summarized (1): `Assets/B.cs`", body)
        self.assertNotIn("`Assets/C.cs`, ", body)
        self.assertNotIn("Not summarized (2)", body)

    def test_complete_report_has_no_missing_list(self):
        batch = watch.Batch("review", self.base, self.head, "M\tAssets/A.cs", "Fix")
        watch.publish(self.issues, batch, wrap_report("- `Assets/A.cs`: Adds a popup."))
        self.assertNotIn("Not summarized", self.issues.create.call_args.args[1])

    def test_issue_body_carries_the_triage_table(self):
        watch.publish(self.issues, self.batch, local_files={"Assets/A.png.meta"})
        body = self.issues.create.call_args.args[1]
        self.assertIn("meta-only", body)
        self.assertIn("Art and audio", body)

    def test_rewrite_issue_does_not_advance_checkpoint(self):
        watch.publish(self.issues, watch.Batch("rewrite", self.base, self.head))
        self.issues.create.assert_called_once()
        self.issues.update_tracker.assert_not_called()


class TriageTests(unittest.TestCase):
    def test_paths_are_grouped_by_area(self):
        cases = {
            "Assets/_Recovery/0 (3).unity": "Upstream housekeeping",
            "HANDOFF.md": "Upstream housekeeping",
            "Documentation/CODE_INDEX.md": "Upstream housekeeping",
            "Tools/install_noise_hd.py": "Upstream housekeeping",
            "Assets/Editor/ProfilerSessionCapture.cs": "Editor tooling",
            "Assets/Editor/ProfilerSessionCapture.cs.meta": "Editor tooling",
            "Assets/AzureDreams/Scripts/MobileCoinFlip.cs": "Scripts",
            "Assets/AzureDreams/Scripts/MobileCoinFlip.cs.meta": "Scripts",
            "Assets/AzureDreams/Prefabs/Monsters/Cyclone.prefab": "Prefabs, scenes and data",
            "Assets/AzureDreams/Resources/Reimagined/Monsters/HD/Frog.json": "Prefabs, scenes and data",
            "Assets/AzureDreams/Resources/Sfx/Retail/TrapStench.mp3": "Art and audio",
            "Assets/AzureDreams/Resources/UI/Hud/collar_red.png.meta": "Art and audio",
            "release-assets.lock.json": "Other",
        }
        for path, group in cases.items():
            with self.subTest(path=path):
                self.assertEqual(watch.group_of(path), group)

    def test_local_presence_distinguishes_ignored_assets(self):
        local = {"Assets/A.cs", "Assets/B.png.meta"}
        self.assertEqual(watch.presence("Assets/A.cs", local), "present")
        self.assertEqual(watch.presence("Assets/B.png", local), "meta-only")
        self.assertEqual(watch.presence("Assets/C.png", local), "absent")

    def test_table_lists_every_path_with_group_counts(self):
        paths = "A\tAssets/New.cs\nM\tAssets/Old.cs\nD\tAssets/Hero.png"
        table = watch.triage_markdown(paths, {"Assets/Old.cs"})
        for path in ("Assets/New.cs", "Assets/Old.cs", "Assets/Hero.png"):
            self.assertIn(path, table)
        self.assertIn("| Scripts | 2 |", table)
        self.assertIn("| Art and audio | 1 |", table)

    def test_meta_files_are_counted_and_listed_separately(self):
        paths = "\n".join(
            [
                "A\tAssets/New.cs",
                "A\tAssets/New.cs.meta",
                "A\tAssets/Other.cs.meta",
                "A\tAssets/Hero.png.meta",
            ]
        )
        table = watch.triage_markdown(paths, {"Assets/Hero.png.meta"})
        self.assertIn("| Group | Files | Meta | Absent in AZDR |", table)
        self.assertIn("| Scripts | 1 | 2 | 1 | 0 | 0 | 0 |", table)
        self.assertIn("| Art and audio | 0 | 1 | 0 | 0 | 0 | 0 |", table)
        self.assertIn("Scripts .meta files (2)", table)
        self.assertIn("<summary>Scripts (1)</summary>", table)

    def test_table_stays_within_the_issue_budget(self):
        paths = "\n".join(f"A\tAssets/Generated/File{i:05d}.png" for i in range(3000))
        table = watch.triage_markdown(paths, set(), budget=20000)
        self.assertLess(len(table), 21000)
        self.assertIn("omitted", table)
        self.assertIn("| Art and audio | 3000 |", table)


class ReportTests(unittest.TestCase):
    paths = "M\tAssets/A.cs\nA\tAssets/B.cs"

    def extract(self, text):
        return watch.extract_report(text, self.paths)

    def test_without_markers_nothing_is_published(self):
        self.assertEqual(self.extract("- `Assets/A.cs`: Changes timing."), "")

    def test_keeps_only_file_summary_lines_from_the_last_block(self):
        text = "\n".join(
            [
                "BEGIN_REPORT",
                "- `Assets/A.cs`: Stale draft.",
                "END_REPORT",
                "Let me check one more thing.",
                "BEGIN_REPORT",
                "## Worth porting",
                "- [x] Port everything",
                "- `Assets/A.cs`: Skips the stench trap damage roll.",
                "- `Assets/Invented.cs`: Hallucinated file.",
                "- `Assets/B.cs`: Adds a popup.",
                "END_REPORT",
            ]
        )
        report = self.extract(text)
        self.assertEqual(
            report.splitlines(),
            [
                "- `Assets/A.cs`: Skips the stench trap damage roll.",
                "- `Assets/B.cs`: Adds a popup.",
            ],
        )

    def test_report_lines_are_bounded_and_escaped(self):
        long_line = "- `Assets/A.cs`: " + "x" * 2000 + " <!-- hidden -->"
        report = self.extract(wrap_report(long_line))
        self.assertLessEqual(len(report), 400)
        self.assertNotIn("<!--", report)

    def test_duplicate_lines_collapse(self):
        line = "- `Assets/A.cs`: Same sentence."
        self.assertEqual(self.extract(wrap_report(line, line)), line)


class SummaryTargetTests(unittest.TestCase):
    def test_targets_are_scripts_that_are_not_portuguese_only(self):
        notes = watch.format_notes({"Assets/Doc.cs": watch.LanguageStats(2, 2, 0)})
        batch = watch.Batch(
            "review",
            "a" * 40,
            "b" * 40,
            "M\tAssets/A.cs\nM\tAssets/Doc.cs\nM\tAssets/Hero.png\nA\tAssets/A.cs.meta",
            "",
            notes,
        )
        self.assertEqual(watch.summary_targets(batch), ["Assets/A.cs"])


class PromptTests(unittest.TestCase):
    def test_prompt_pins_the_output_format_and_evidence(self):
        batch = watch.Batch(
            "review", "a" * 40, "b" * 40, "M\tAssets/A.cs", "bbbb Fix A"
        )
        prompt = watch.build_prompt(batch, "diff --git a/Assets/A.cs b/Assets/A.cs")
        self.assertIn("BEGIN_REPORT", prompt)
        self.assertIn("END_REPORT", prompt)
        self.assertIn("Assets/A.cs", prompt)
        self.assertIn("bbbb Fix A", prompt)
        self.assertIn("diff --git", prompt)
        self.assertIn("Do not call tools", prompt)
        self.assertNotIn("worth porting", prompt.lower())


class LanguageTests(unittest.TestCase):
    def test_portuguese_lines_are_recognized(self):
        for line in (
            "// poder (7 + nivel) * 2 com afinidade elemental de agua.",
            "- **Fonte:** ação 9, o Koh mantém a direção",
            "Pedido do dono: o Kewne entra andando ao lado do Koh, sem a animação",
        ):
            with self.subTest(line=line):
                self.assertTrue(watch.is_portuguese(line))

    def test_english_lines_are_not_flagged(self):
        for line in (
            "Fix the stench trap damage roll",
            "int de = 3; // de-duplicate the list",
            "Beldo's café scene",
            'var label = "Voltar";',
            "",
        ):
            with self.subTest(line=line):
                self.assertFalse(watch.is_portuguese(line))

    def test_diff_scan_counts_added_lines_per_file(self):
        diff = [
            "diff --git a/Assets/A.cs b/Assets/A.cs",
            "--- a/Assets/A.cs",
            "+++ b/Assets/A.cs",
            "@@ -1 +1,3 @@",
            "+// poder com afinidade de agua",
            '+var x = T("Back", "Voltar");',
            "+int y = 1;",
            "-// removido com cuidado para o teste",
        ]
        stats = watch.scan_language(diff)
        self.assertEqual(stats, {"Assets/A.cs": watch.LanguageStats(3, 1, 1)})

    def test_interpolated_pair_calls_are_bilingual_api(self):
        diff = [
            "diff --git a/A.cs b/A.cs",
            "+++ b/A.cs",
            "@@ -0,0 +1 @@",
            '+T($"{name} will follow you.", $"{name} vai acompanhar você.");',
        ]
        self.assertEqual(watch.scan_language(diff)["A.cs"].bilingual, 1)

    def test_notes_round_trip(self):
        stats = {"Assets/A.cs": watch.LanguageStats(4, 1, 2)}
        self.assertEqual(watch.parse_notes(watch.format_notes(stats)), stats)

    def test_triage_flags_portuguese_and_removed_api(self):
        notes = watch.format_notes(
            {
                "Assets/A.cs": watch.LanguageStats(4, 1, 2),
                "HANDOFF.md": watch.LanguageStats(3, 3, 0),
            }
        )
        table = watch.triage_markdown(
            "M\tAssets/A.cs\nM\tHANDOFF.md", set(), notes=notes
        )
        self.assertIn("Portuguese in 1 of 4 added lines", table)
        self.assertIn("uses removed bilingual API (2 lines)", table)
        self.assertIn("Portuguese only", table)

    def test_prompt_requires_english_and_skips_portuguese_only_files(self):
        notes = watch.format_notes({"Assets/Doc.cs": watch.LanguageStats(2, 2, 0)})
        batch = watch.Batch(
            "review",
            "a" * 40,
            "b" * 40,
            "M\tAssets/A.cs\nM\tAssets/Doc.cs",
            "bbbb Fix A",
            notes,
        )
        prompt = watch.build_prompt(batch, "diff")
        self.assertIn("US English", prompt)
        self.assertIn("Assets/A.cs", prompt)
        self.assertNotIn("Assets/Doc.cs", prompt)

    def test_portuguese_summaries_are_dropped(self):
        paths = "M\tAssets/A.cs\nM\tAssets/B.cs"
        report = wrap_report(
            "- `Assets/A.cs`: Muda a ação do Koh para não cair com o nível.",
            "- `Assets/B.cs`: Adds a popup.",
        )
        self.assertEqual(
            watch.extract_report(report, paths), "- `Assets/B.cs`: Adds a popup."
        )
