#!/usr/bin/env -S uv run --script

# /// script
# requires-python = ">=3.13,<3.14"
# dependencies = [
#     "python-decouple>=3.8",
# ]
# [tool.uv]
# exclude-newer = "2026-10-15T00:00:00Z"
# ///

# pyright: reportMissingImports=false

"""Feeds ghidra/scripts/{SetupPsxMemory,ApplyLabels}.java from symbols.toml + seeds/ghidra_funcs.txt; see taskfiles/re.yml for usage."""

from __future__ import annotations

import sys
import tomllib
from dataclasses import dataclass
from pathlib import Path

try:
    from decouple import config  # noqa: F401  (reserved for future config knobs)
except ModuleNotFoundError:
    pass

MAGIC = b"PS-X EXE"


@dataclass(frozen=True)
class ExeHeader:
    entry: int
    t_addr: int
    t_size: int


def parse_exe_header(raw: bytes) -> ExeHeader:
    if raw[0:8] != MAGIC:
        raise ValueError(f"not a PS-X EXE (magic={raw[0:8]!r})")
    entry = int.from_bytes(raw[0x10:0x14], "little")
    t_addr = int.from_bytes(raw[0x18:0x1C], "little")
    t_size = int.from_bytes(raw[0x1C:0x20], "little")
    return ExeHeader(entry=entry, t_addr=t_addr, t_size=t_size)


def _parse_int(value) -> int:
    if isinstance(value, int):
        return value
    return int(str(value), 0)


def build_labels(
    symbols: list[dict], seeds: list[int], header: ExeHeader
) -> list[tuple[int, str, str]]:
    rows: dict[int, tuple[str, str]] = {pc: ("", "func") for pc in seeds}
    in_image_end = header.t_addr + header.t_size
    for sym in symbols:
        pc = _parse_int(sym["pc"])
        name = str(sym["name"])
        kind = sym.get("kind")
        if kind is None:
            kind = "func" if header.t_addr <= pc < in_image_end else "data"
        rows[pc] = (name, kind)
    return sorted((pc, name, kind) for pc, (name, kind) in rows.items())


def load_seeds(path: Path) -> list[int]:
    seeds = []
    for line in path.read_text(encoding="utf-8").splitlines():
        line = line.split("#", 1)[0].strip()
        if not line:
            continue
        seeds.append(int(line, 16))
    return seeds


def load_symbols(path: Path) -> list[dict]:
    data = tomllib.loads(path.read_text(encoding="utf-8"))
    return list(data.get("func", []))


def cmd_header(exe: Path) -> int:
    header = parse_exe_header(exe.read_bytes())
    print(f"{header.t_addr:x} {header.t_size:x} {header.entry:x}")
    return 0


def cmd_labels(exe: Path, symbols_path: Path, seeds_path: Path) -> int:
    header = parse_exe_header(exe.read_bytes())
    symbols = load_symbols(symbols_path)
    seeds = load_seeds(seeds_path)
    for pc, name, kind in build_labels(symbols, seeds, header):
        print(f"0x{pc:08X},{name},{kind}")
    return 0


USAGE = "Usage: ghidra_labels.py header <exe> | labels <exe> <symbols.toml> <seeds.txt>"


def main() -> int:
    args = sys.argv[1:]
    if not args:
        print(USAGE, file=sys.stderr)
        return 2
    match args:
        case ["header", exe]:
            return cmd_header(Path(exe))
        case ["labels", exe, symbols_path, seeds_path]:
            return cmd_labels(Path(exe), Path(symbols_path), Path(seeds_path))
        case _:
            print(USAGE, file=sys.stderr)
            return 2


if __name__ == "__main__":
    raise SystemExit(main())
