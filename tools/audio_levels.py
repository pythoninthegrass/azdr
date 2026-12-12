#!/usr/bin/env python3
"""Report the duration, peak and RMS of audio files decoded with ffmpeg; exit 1 when a file is silent.

A WebGL player cannot read a compressed clip's samples (AudioClip.GetData fails), so the harness [audio] lines
carry a clip's length but not its level; this checks the shipped files instead (docs/development.md, "Audio verification").
Usage: uv run tools/audio_levels.py [--min-peak 0.001] <file> [<file> ...]
"""

import argparse
import json
import subprocess
import sys
from pathlib import Path

import numpy as np

SAMPLE_RATE = 22050
DEFAULT_MIN_PEAK = 0.001


def clip_levels(path: Path) -> dict:
    decoded = subprocess.run(
        [
            "ffmpeg",
            "-v",
            "error",
            "-i",
            str(path),
            "-f",
            "f32le",
            "-ac",
            "1",
            "-ar",
            str(SAMPLE_RATE),
            "-",
        ],
        capture_output=True,
        check=True,
    ).stdout
    samples = np.frombuffer(decoded, dtype="<f4")
    if samples.size == 0:
        return {"file": str(path), "duration": 0.0, "peak": 0.0, "rms": 0.0}
    return {
        "file": str(path),
        "duration": round(samples.size / SAMPLE_RATE, 3),
        "peak": round(float(np.abs(samples).max()), 4),
        "rms": round(float(np.sqrt(np.mean(samples**2))), 4),
    }


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    parser.add_argument("files", nargs="+", type=Path)
    parser.add_argument("--min-peak", type=float, default=DEFAULT_MIN_PEAK)
    parser.add_argument(
        "--json", action="store_true", help="print one JSON list instead of a table"
    )
    args = parser.parse_args(argv)

    rows = []
    for path in args.files:
        try:
            row = clip_levels(path)
        except subprocess.CalledProcessError as error:
            row = {
                "file": str(path),
                "error": error.stderr.decode(errors="replace").strip()[:200],
            }
        row["silent"] = "error" in row or row["peak"] < args.min_peak
        rows.append(row)

    if args.json:
        print(json.dumps(rows, indent=2))
    else:
        for row in rows:
            status = "SILENT" if row["silent"] else "ok"
            detail = (
                row.get("error")
                or f"duration={row['duration']}s peak={row['peak']} rms={row['rms']}"
            )
            print(f"{status:6} {row['file']} {detail}")
    return 1 if any(row["silent"] for row in rows) else 0


if __name__ == "__main__":
    sys.exit(main())
