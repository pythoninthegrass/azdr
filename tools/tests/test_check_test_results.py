import sys
import unittest
from pathlib import Path
from tempfile import TemporaryDirectory

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from check_test_results import check, main

HARNESS_FIXTURE = '<test-suite type="TestFixture" fullname="AzureDreams.Harness.Tests.CoreCommandsTests" />'
OTHER_FIXTURE = '<test-suite type="TestFixture" fullname="AzureDreams.Reimagined.EditorTests.FooTests" />'


def results_xml(total, *fixtures):
    return f'<test-run total="{total}">{"".join(fixtures)}</test-run>'


class CheckTestResultsTests(unittest.TestCase):
    def write(self, text):
        tmp = TemporaryDirectory()
        self.addCleanup(tmp.cleanup)
        path = Path(tmp.name) / "results.xml"
        path.write_text(text)
        return path

    def test_zero_tests_fails_even_when_filtered(self):
        path = self.write(results_xml(0))
        self.assertTrue(check(path, require_harness=False))
        self.assertTrue(check(path, require_harness=True))

    def test_full_run_without_harness_fixtures_fails(self):
        errors = check(
            self.write(results_xml(332, OTHER_FIXTURE)), require_harness=True
        )
        self.assertEqual(len(errors), 1)
        self.assertIn("AzureDreams.Harness.Tests", errors[0])
        self.assertIn("AZDR_HARNESS", errors[0])

    def test_full_run_with_harness_fixtures_passes(self):
        path = self.write(results_xml(544, OTHER_FIXTURE, HARNESS_FIXTURE))
        self.assertEqual(check(path, require_harness=True), [])

    def test_filtered_run_without_harness_fixtures_passes(self):
        path = self.write(results_xml(3, OTHER_FIXTURE))
        self.assertEqual(check(path, require_harness=False), [])

    def test_missing_results_file_fails(self):
        self.assertTrue(check(Path("/nonexistent/results.xml"), require_harness=True))

    def test_main_exit_codes(self):
        good = self.write(results_xml(544, HARNESS_FIXTURE))
        bad = self.write(results_xml(332, OTHER_FIXTURE))
        self.assertEqual(main([str(good)]), 0)
        self.assertEqual(main([str(bad)]), 1)
        self.assertEqual(main([str(bad), "--filtered"]), 0)


if __name__ == "__main__":
    unittest.main()
