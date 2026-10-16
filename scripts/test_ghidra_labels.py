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

"""Tests scripts/ghidra_labels.py's pure functions: no Ghidra, no disc files."""

import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))

import pytest

from ghidra_labels import ExeHeader, build_labels, parse_exe_header


def make_header(entry: int, t_addr: int, t_size: int) -> bytes:
    h = bytearray(0x800)
    h[0:8] = b"PS-X EXE"
    h[0x10:0x14] = entry.to_bytes(4, "little")
    h[0x18:0x1C] = t_addr.to_bytes(4, "little")
    h[0x1C:0x20] = t_size.to_bytes(4, "little")
    return bytes(h)


def test_parse_exe_header_reads_entry_taddr_tsize():
    raw = make_header(0x80033930, 0x8002D000, 0x00054800)
    header = parse_exe_header(raw)
    assert header == ExeHeader(entry=0x80033930, t_addr=0x8002D000, t_size=0x00054800)


def test_parse_exe_header_rejects_bad_magic():
    raw = make_header(0x80033930, 0x8002D000, 0x00054800)
    raw = b"XXXXXXXX" + raw[8:]
    with pytest.raises(ValueError):
        parse_exe_header(raw)


def test_build_labels_seed_only_has_empty_name():
    header = ExeHeader(entry=0x80033930, t_addr=0x8002D000, t_size=0x00054800)
    rows = build_labels(symbols=[], seeds=[0x80033930], header=header)
    assert rows == [(0x80033930, "", "func")]


def test_build_labels_named_symbol_wins_over_seed_at_same_address():
    header = ExeHeader(entry=0x80033930, t_addr=0x8002D000, t_size=0x00054800)
    symbols = [{"pc": 0x80033930, "name": "psx_startup"}]
    rows = build_labels(symbols=symbols, seeds=[0x80033930], header=header)
    assert rows == [(0x80033930, "psx_startup", "func")]


def test_build_labels_kind_data_symbol_emits_data_row():
    header = ExeHeader(entry=0x80033930, t_addr=0x8002D000, t_size=0x00054800)
    symbols = [{"pc": 0x80089600, "name": "town_minigame_dispatch_jtbl", "kind": "data"}]
    rows = build_labels(symbols=symbols, seeds=[], header=header)
    assert rows == [(0x80089600, "town_minigame_dispatch_jtbl", "data")]


def test_build_labels_out_of_image_symbol_becomes_data():
    header = ExeHeader(entry=0x80033930, t_addr=0x8002D000, t_size=0x00054800)
    symbols = [{"pc": 0x80012D58, "name": "town_persistent_gold"}]
    rows = build_labels(symbols=symbols, seeds=[], header=header)
    assert rows == [(0x80012D58, "town_persistent_gold", "data")]


def test_build_labels_in_image_symbol_without_kind_is_func():
    header = ExeHeader(entry=0x80033930, t_addr=0x8002D000, t_size=0x00054800)
    symbols = [{"pc": 0x8003C9F8, "name": "game_main_loop"}]
    rows = build_labels(symbols=symbols, seeds=[], header=header)
    assert rows == [(0x8003C9F8, "game_main_loop", "func")]


def test_build_labels_sorted_by_address():
    header = ExeHeader(entry=0x80033930, t_addr=0x8002D000, t_size=0x00054800)
    symbols = [{"pc": 0x8003C9F8, "name": "game_main_loop"}]
    rows = build_labels(symbols=symbols, seeds=[0x80033930], header=header)
    assert [r[0] for r in rows] == [0x80033930, 0x8003C9F8]


if __name__ == "__main__":
    raise SystemExit(pytest.main([__file__, "-v"]))
