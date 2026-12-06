import sys
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from psx_disc import disc_container


class DiscContainerTests(unittest.TestCase):
    def test_prefers_local_file_and_falls_back_for_missing_file(self):
        with TemporaryDirectory() as directory:
            workspace = Path(directory)
            project = workspace / "project"
            relative = "TOWN/TOWN.BIN"
            legacy = workspace / "extracted_assets/files" / relative
            local = project / ".tools/disc" / relative
            local.parent.mkdir(parents=True)
            legacy.parent.mkdir(parents=True)
            legacy.touch()

            self.assertEqual(disc_container(project, relative, legacy), legacy)
            local.touch()
            self.assertEqual(disc_container(project, relative, legacy), local)

    def test_missing_file_points_to_repo_local_destination(self):
        with TemporaryDirectory() as directory:
            project = Path(directory) / "project"
            self.assertEqual(
                disc_container(project, "SLUS_006.14"),
                project / ".tools/disc/SLUS_006.14",
            )
