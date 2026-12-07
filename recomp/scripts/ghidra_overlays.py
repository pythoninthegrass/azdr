#!/usr/bin/env -S uv run --script

# /// script
# requires-python = ">=3.13,<3.14"
# dependencies = []
# [tool.uv]
# exclude-newer = "2026-10-15T00:00:00Z"
# ///

# pyright: reportMissingImports=false

"""Feeds ghidra/scripts/ImportOverlays.java from overlay_captures.json; see taskfiles/re.yml for usage."""

from __future__ import annotations

import base64
import json
import sys
from dataclasses import dataclass
from pathlib import Path

SCHEMA = "psxrecomp overlay capture v3"


@dataclass(frozen=True)
class OverlayCapture:
    block_name: str
    load_addr: int
    size: int
    bin_path: str
    seeds: list[int]


def block_name(load_addr: int, index: int) -> str:
    return f"ovl_{load_addr:08x}_{index}"


def load_captures(path: Path) -> list[dict]:
    if not path.exists():
        return []
    data = json.loads(path.read_text(encoding="utf-8"))
    if isinstance(data, dict):
        data = [data]
    return data


def build_manifest(captures: list[dict], out_dir: Path) -> list[OverlayCapture]:
    rows = []
    for index, cap in enumerate(captures):
        if cap.get("schema") != SCHEMA:
            raise ValueError(f"capture {index}: unexpected schema {cap.get('schema')!r}")
        load_addr = int(cap["load_addr"], 16)
        raw = base64.b64decode(cap["bytes_b64"])
        seeds = [int(pc, 16) for pc in cap.get("seeds", [])]
        name = block_name(load_addr, index)
        bin_path = out_dir / f"{name}.bin"
        rows.append(OverlayCapture(name, load_addr, len(raw), str(bin_path), seeds))
    return rows


def write_bins(captures: list[dict], manifest: list[OverlayCapture]) -> None:
    for cap, row in zip(captures, manifest, strict=True):
        raw = base64.b64decode(cap["bytes_b64"])
        Path(row.bin_path).write_bytes(raw)


def cmd_manifest(captures_path: Path, out_dir: Path) -> int:
    captures = load_captures(captures_path)
    out_dir.mkdir(parents=True, exist_ok=True)
    manifest = build_manifest(captures, out_dir)
    write_bins(captures, manifest)
    for row in manifest:
        seeds = ";".join(f"0x{pc:08X}" for pc in row.seeds)
        print(f"{row.block_name},0x{row.load_addr:08X},{row.size},{row.bin_path},{seeds}")
    return 0


USAGE = "Usage: ghidra_overlays.py manifest <overlay_captures.json> <out_dir>"


def main() -> int:
    args = sys.argv[1:]
    if not args:
        print(USAGE, file=sys.stderr)
        return 2
    match args:
        case ["manifest", captures_path, out_dir]:
            return cmd_manifest(Path(captures_path), Path(out_dir))
        case _:
            print(USAGE, file=sys.stderr)
            return 2


if __name__ == "__main__":
    raise SystemExit(main())
