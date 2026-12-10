"""Fail an EditMode results report that ran zero tests or silently lacks the harness fixtures."""

import argparse
import sys
import xml.etree.ElementTree as ET
from pathlib import Path

HARNESS_NAMESPACE = "AzureDreams.Harness.Tests"


def check(path, require_harness):
    try:
        root = ET.parse(path).getroot()
    except (OSError, ET.ParseError) as exc:
        return [f"cannot read test results {path}: {exc}"]
    errors = []
    if int(root.get("total", "0")) == 0:
        errors.append(
            "the run executed zero tests (a filter that matches nothing, or no results)"
        )
    if require_harness and not any(
        (s.get("fullname") or "").startswith(f"{HARNESS_NAMESPACE}.")
        for s in root.iter("test-suite")
    ):
        errors.append(
            f"no {HARNESS_NAMESPACE} fixtures in the results: the AZDR_HARNESS define was not active, "
            "so a smaller suite ran; activate Assets/Settings/Build Profiles/Web-Dev.asset and rerun"
        )
    return errors


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("results", type=Path)
    parser.add_argument(
        "--filtered",
        action="store_true",
        help="a filtered run; skip the harness fixture check",
    )
    args = parser.parse_args(argv)
    errors = check(args.results, require_harness=not args.filtered)
    for error in errors:
        print(f"check_test_results: {error}", file=sys.stderr)
    return 1 if errors else 0


if __name__ == "__main__":
    sys.exit(main())
