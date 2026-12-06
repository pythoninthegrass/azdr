"""Shared readers for retail sprite metadata, palette previews, and atlases."""

import struct
from collections import Counter

_HEADER = struct.Struct("<10I")
_REFERENCE = struct.Struct("<HHI")
_PART = struct.Struct("<BBbbHHBBBB")


def color(word):
    """Convert a raw RGB555/STP word for a flat preview."""
    channels = (word >> shift & 31 for shift in (0, 5, 10))
    rgb = tuple((channel << 3) | (channel >> 2) for channel in channels)
    return (*rgb, 255 if word else 0)


def detile_4bpp(data):
    """Expand four 128x128 quadrants to a 256x256 row-major index image."""
    if len(data) != 0x8000:
        raise ValueError("A packed 256x256 4bpp atlas requires 0x8000 bytes")
    indices = bytearray(256 * 256)
    for block in range(4):
        left, top = (block // 2) * 128, (block % 2) * 128
        for row in range(128):
            start = block * 0x2000 + row * 64
            packed = data[start:start + 64]
            target = (top + row) * 256 + left
            indices[target:target + 128:2] = bytes(value & 15 for value in packed)
            indices[target + 1:target + 128:2] = bytes(value >> 4 for value in packed)
    return bytes(indices)


def _parse_chain(bank, pointer, anchor, start, end):
    offset = pointer - anchor
    if not start <= offset <= end - _PART.size:
        raise ValueError(f"Sprite chain pointer outside part region: {pointer:#x}")
    parts = []
    while offset + _PART.size <= end:
        flags, gpu_code, x, y, page, clut, u, v, width, height = _PART.unpack_from(bank, offset)
        parts.append(dict(
            metadata_offset=offset, flags=flags, gpu_code=gpu_code, x=x, y=y,
            tpage_raw=page, clut_raw=clut, u=u, v=v, width=width, height=height,
            is_callback=bool(flags & 0x20), texture_mode=(page >> 7) & 3,
            source_page="resource_atlas" if flags & 0x40 else "alternate_shared_page",
        ))
        if flags & 0x80:
            return dict(pointer=pointer, parts=parts)
        offset += _PART.size
    raise ValueError(f"Unterminated sprite chain: {pointer:#x}")


def parse_metadata(bank):
    """Read the animation metadata while retaining the raw on-disc pointers."""
    if len(bank) < _HEADER.size:
        raise ValueError("Truncated sprite metadata header")
    header = _HEADER.unpack_from(bank)
    anchor = header[9]
    table = header[0] - anchor
    count = header[1]
    start = table + count * 4
    end = header[2] - anchor
    parts_end = header[3] - anchor
    if not _HEADER.size <= table <= start <= end <= parts_end <= len(bank):
        raise ValueError("Sprite metadata regions are outside the bank or out of order")
    if (end - start) % _REFERENCE.size:
        raise ValueError("Sprite reference table has a partial record")

    references = []
    kind_counts = Counter()
    chains = {}
    for offset in range(start, end, _REFERENCE.size):
        flags, kind, pointer = _REFERENCE.unpack_from(bank, offset)
        references.append(dict(metadata_offset=offset, flags=flags, kind=kind, pointer=pointer))
        kind_counts[str(kind)] += 1
        if kind == 2 and pointer not in chains:
            chains[pointer] = _parse_chain(bank, pointer, anchor, end, parts_end)
    return dict(
        header_words=list(header), anchor=anchor, animation_table_offset=table,
        animation_count=count, typed_references_end=end, kind_counts=dict(kind_counts),
        references=references, chains=list(chains.values()),
    )
