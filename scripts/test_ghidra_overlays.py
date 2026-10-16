#!/usr/bin/env -S uv run --script

# /// script
# requires-python = ">=3.13,<3.14"
# dependencies = [
#     "pytest>=8.3.0",
# ]
# [tool.uv]
# exclude-newer = "2026-10-15T00:00:00Z"
# ///

# pyright: reportMissingImports=false

"""Tests scripts/ghidra_overlays.py's pure functions: no Ghidra, no disc files."""

import base64
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))

import pytest
from ghidra_overlays import SCHEMA, OverlayCapture, block_name, build_manifest


def make_capture(load_addr: int, payload: bytes, seeds: list[int] | None = None) -> dict:
    return {
        "schema": SCHEMA,
        "load_addr": f"0x{load_addr:08X}",
        "size": len(payload),
        "guard_bytes": 4,
        "bytes_b64": base64.b64encode(payload).decode("ascii"),
        "executed_pcs": [],
        "dispatch_entry_pcs": [],
        "dispatch_entry_segments": {"kseg0": [], "kseg1": [], "kuseg": []},
        "function_entry_pcs": [],
        "seeds": [f"0x{pc:08X}" for pc in (seeds or [])],
    }


def test_block_name_includes_load_addr_and_index():
    assert block_name(0x80002000, 0) == "ovl_80002000_0"
    assert block_name(0x80002000, 1) == "ovl_80002000_1"


def test_build_manifest_single_capture():
    cap = make_capture(0x80002000, b"\x00" * 16, seeds=[0x80002004])
    rows = build_manifest([cap], Path("/tmp/out"))
    assert rows == [
        OverlayCapture(
            block_name="ovl_80002000_0",
            load_addr=0x80002000,
            size=16,
            bin_path="/tmp/out/ovl_80002000_0.bin",
            seeds=[0x80002004],
        )
    ]


def test_build_manifest_same_load_addr_gets_distinct_block_names():
    captures = [
        make_capture(0x8010E000, b"\x01" * 8),
        make_capture(0x8010E000, b"\x02" * 8),
    ]
    rows = build_manifest(captures, Path("/tmp/out"))
    names = [row.block_name for row in rows]
    assert names == ["ovl_8010e000_0", "ovl_8010e000_1"]
    assert len(set(names)) == 2
    bin_paths = [row.bin_path for row in rows]
    assert len(set(bin_paths)) == 2


def test_build_manifest_rejects_unexpected_schema():
    cap = make_capture(0x80002000, b"\x00" * 4)
    cap["schema"] = "psxrecomp overlay capture v2"
    with pytest.raises(ValueError):
        build_manifest([cap], Path("/tmp/out"))


if __name__ == "__main__":
    raise SystemExit(pytest.main([__file__, "-v"]))
