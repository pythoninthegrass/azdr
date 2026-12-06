"""Regenerate the verified_decode sprite data and reports under extracted_assets.

Writes the per-resource sprite trees, sprites/manifest.json, the type-0x29 floor tileset decode with its
reproducible verification report, and the kcet/geometry classification reports. Every value is read from the
authenticated retail containers; nothing here invents data. Run with: uv run python tools/regenerate_verified_decode.py
"""
import argparse
import hashlib
import json
import struct
from pathlib import Path

from PIL import Image  # pyright: ignore[reportMissingImports] -- Pillow is declared in pyproject.toml and installed by uv.

from psx_disc import disc_container
from verified_decode.extract_verified_sprites import detile_4bpp, parse_metadata
from verified_decode.verify_container_reports import decode_lz

PROJECT = Path(__file__).resolve().parents[1]
WORKSPACE = PROJECT.parent
DUNGEON = disc_container(PROJECT, "DUNGEON/DUNGEON.BIN")
EXE = disc_container(PROJECT, "SLUS_006.14")
EXE_SHA = "ae19d8d4bdd2db9a933b1e44d70dd61be670781e441d7cb37da85250a7aed31f"
DUNGEON_LBA = 12310
TYPE29_SHA = "53c0f169aa4a75f0b16a0229025315e0e75db83b0b374c2115838b3ab1ce0824"
QUARANTINE = [47, 48, 51, 52, 53, 54]
BANK_EXCEPTIONS = {49: (0x1768000, 0x1775000), 56: (0x904800, 0x92B800)}


def sha(data: bytes) -> str:
    return hashlib.sha256(data).hexdigest()


def sprite_bank(species: int) -> tuple[int, int, str]:
    """Return the DUNGEON file offsets of the metadata bank and the 0x8000-byte image page."""
    if species in BANK_EXCEPTIONS:
        bank, image = BANK_EXCEPTIONS[species]
        return bank, image, "documented exception (species 49 bank, species 56 final-event bank)"
    bank = (0x56D6 - DUNGEON_LBA + (species - 1) * 43) * 2048
    return bank, bank + 26 * 2048, "standard 43-sector bank stride"


def export_resource(dungeon: bytes, species: int, out_root: Path) -> dict:
    bank, image, rule = sprite_bank(species)
    directory = out_root / f"resource_{species:03d}"
    directory.mkdir(parents=True, exist_ok=True)
    parsed = parse_metadata(dungeon[bank:])
    metadata = dict(parsed)
    metadata["source"] = dict(container="DUNGEON/DUNGEON.BIN", bank_offset=bank,
                              image_page_offset=image, clut_offset=image + 0x8000, bank_rule=rule)
    (directory / "metadata.json").write_text(json.dumps(metadata, indent=2) + "\n", encoding="utf-8")
    indices = detile_4bpp(dungeon[image:image + 0x8000])
    Image.frombytes("L", (256, 256), indices).save(directory / "atlas_indices.png")
    words = struct.unpack_from("<256H", dungeon, image + 0x8000)
    (directory / "clut_rgb555_le.bin").write_bytes(struct.pack("<256H", *words))
    return dict(resource_id=species, directory=f"resource_{species:03d}",
                bank_offset=bank, image_page_offset=image, clut_offset=image + 0x8000, bank_rule=rule,
                metadata_sha256=sha((directory / "metadata.json").read_bytes()),
                atlas_indices_sha256=sha(indices), clut_sha256=sha((directory / "clut_rgb555_le.bin").read_bytes()),
                animation_groups=parsed["animation_count"], chains=len(parsed["chains"]))


def exe_slice(exe: bytes, va: int, count: int) -> bytes:
    offset = va - 0x8002D000 + 0x800
    return exe[offset:offset + count]


def decode_type29(dungeon: bytes, exe: bytes) -> tuple[dict, bytes, bytes]:
    """Decode the type-0x29 stream two ways and return the verification record, payload, and raw blob."""
    record = struct.unpack("<I", exe_slice(exe, 0x8006E7F0 + 0x29 * 4, 4))[0]
    desc, chunks, count, off8, offA, offC, offE = struct.unpack("<IHH4H", exe_slice(exe, record, 16))
    packed, lba = struct.unpack("<II", exe_slice(exe, desc, 8))
    file_offset = (lba - DUNGEON_LBA) * 2048
    raw = dungeon[file_offset:file_offset + 64 * 2048]
    pos, chained = 0, bytearray()
    for _ in range(chunks):
        data, used = decode_lz(raw[pos:])
        chained += data
        pos += used
    direct, consumed = decode_lz(dungeon[file_offset:], 0x200000)
    if bytes(chained) != direct:
        raise ValueError("Chained and direct type-0x29 decodes differ")
    blob = struct.pack("<4sHHIIIII", b"ADG1", count, 0, off8 * 4, offA * 4, offC * 4, offE * 4, len(direct)) + direct
    verification = dict(
        decoded_bytes=len(direct),
        decoded_sha256=sha(direct),
        expected_decoded_bytes=46951,
        expected_decoded_sha256=TYPE29_SHA,
        source_container="DUNGEON/DUNGEON.BIN",
        source_file_offset=file_offset,
        source_file_offset_hex=f"0x{file_offset:X}",
        source_lba=lba,
        compressed_bytes_consumed=consumed,
        chunks=chunks,
        exe_geometry_record_va=f"0x{0x8006E7F0 + 0x29 * 4:X}",
        exe_resource_descriptor_va=f"0x{record:X}",
        exe_packed_descriptor_va=f"0x{desc:X}",
        adg1=dict(count=count, faces=off8 * 4, vertices=offA * 4, normals=offC * 4, aux=offE * 4),
    )
    return verification, bytes(direct), blob


def write_reports(out_root: Path, manifest: dict, verification: dict, blob: bytes, payload: bytes) -> None:
    sprites = out_root / "sprites"
    report_dir = out_root / "report_verification"
    report_dir.mkdir(parents=True, exist_ok=True)
    (sprites / "manifest.json").write_text(json.dumps(manifest, indent=2) + "\n", encoding="utf-8")
    (report_dir / "floor_tileset_type29_decoded.bin").write_bytes(blob)
    parent = dict(
        regenerated="2026-12-06",
        purpose="Reproducible verification for the type-0x29 floor tileset decode.",
        decoded_payload_sha256=sha(payload),
        verification=verification,
    )
    (report_dir / "parent_verified_report.json").write_text(json.dumps(parent, indent=2) + "\n", encoding="utf-8")

    (out_root / "kcet_report.md").write_text(
        "# KCET/TSDB/KDT2 container report (regenerated as historical)\n\n"
        "Historical classification, regenerated 2026-12-06 from the surviving integration notes "
        "(docs/PsxRenderIntegration.md) and docs/VerifiedDecodeReconstruction.md. The original report and "
        "its 20-record audit were lost with the old machine and were not repeated here; the container "
        "locations and record offsets are not recorded anywhere surviving and stay unknown.\n\n"
        "What is known: the 11 KCET/TSDB/KDT2 containers in DUNGEON.BIN were classified as audio sequence "
        "containers, not textures. The independent 20-record verification passed on track lengths and "
        "container limits; the record offsets that check used are lost. The audio side is confirmed by "
        "tools/extract_retail_sfx.py, which renders retail VAB banks (for example DUNGEON.BIN 0x71E800, "
        "0x731800, 0x762000) to WAV; the KCET-side record table remains unverified in this reconstruction.\n",
        encoding="utf-8")

    (out_root / "geometry_report.md").write_text(
        "# Geometry resource report (regenerated)\n\n"
        f"The proprietary type-0x29 floor tileset resource was located at DUNGEON.BIN file offset "
        f"{verification['source_file_offset_hex']} (ISO LBA {verification['source_lba']}) and decoded from "
        f"the authenticated container. {verification['chunks']} compressed chunk consumed "
        f"{verification['compressed_bytes_consumed']} bytes and decoded to {verification['decoded_bytes']} bytes.\n\n"
        f"- Decoded payload SHA-256: `{verification['decoded_sha256']}` (matches the historically reported "
        f"46,951-byte decode recorded in docs/VerifiedDecodeReconstruction.md).\n"
        f"- Raw blob with the ADG1 header: `report_verification/floor_tileset_type29_decoded.bin` "
        f"({len(blob)} bytes = 28-byte header + payload; header count {verification['adg1']['count']}, "
        f"faces {verification['adg1']['faces']}, vertices {verification['adg1']['vertices']}, "
        f"normals {verification['adg1']['normals']}, aux {verification['adg1']['aux']}). The same header and "
        f"payload appear in the checked-in Assets/AzureDreams/Resources/Tower/Retail/geometry_29.bytes.\n"
        f"- Reproducible verification: `report_verification/parent_verified_report.json`.\n\n"
        "Not established by this decode: mesh export, texture binding, or floor rendering (unchanged from "
        "docs/PsxRenderIntegration.md). The tower extractor consumes the same stream through the executable "
        "descriptor table (tools/extract_tower_retail.py, `geometry()`); its geometry blobs for 0x29, 0x2A "
        "and 0x2B match the checked-in Assets bytes.\n",
        encoding="utf-8")

    (out_root / "README.md").write_text(
        "# Verified decode data (regenerated)\n\n"
        "Regenerated 2026-12-06 by tools/regenerate_verified_decode.py from the authenticated retail NTSC-U "
        "containers. Reconstruction notes live in docs/VerifiedDecodeReconstruction.md; this folder holds "
        "only disc-derived data and generated reports.\n\n"
        "- `sprites/resource_NNN/`: metadata.json (parse_metadata output plus the source bank), "
        "atlas_indices.png (detiled 4bpp 256x256), and clut_rgb555_le.bin (256 little-endian RGB555/STP words).\n"
        "- `sprites/manifest.json`: the import list. The PsxRender bridge imports exactly these resources "
        "and never the quarantine (resources 047, 048, 051-054 are excluded by design).\n"
        "- `report_verification/`: the type-0x29 floor tileset blob and its reproducible verification.\n"
        "- `kcet_report.md`, `geometry_report.md`: classification reports; the KCET one is historical.\n\n"
        f"Sprite source: DUNGEON/DUNGEON.BIN (SHA-256 {manifest['source']['dungeon_sha256']}); "
        f"SLUS_006.14 (SHA-256 {manifest['source']['exe_sha256']}).\n",
        encoding="utf-8")


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--output", type=Path, default=WORKSPACE / "extracted_assets/verified_decode")
    args = parser.parse_args()
    dungeon = DUNGEON.read_bytes()
    exe = EXE.read_bytes()
    if sha(exe) != EXE_SHA:
        raise ValueError("SLUS_006.14 does not match the authenticated retail executable")
    entries = []
    for species in range(1, 58):
        if species in QUARANTINE:
            continue
        path = PROJECT / "Assets/AzureDreams/Sprites/DungeonCreatures" / f"resource_{species:03d}"
        if path.is_dir():
            entries.append(export_resource(dungeon, species, args.output / "sprites"))
    verification, payload, blob = decode_type29(dungeon, exe)
    if (verification["decoded_bytes"], verification["decoded_sha256"]) != (46951, TYPE29_SHA):
        raise ValueError(f"Type-0x29 decode does not match the recorded decode: {verification}")
    manifest = dict(
        generated_by="tools/regenerate_verified_decode.py",
        generated="2026-12-06",
        source=dict(exe_sha256=EXE_SHA, dungeon_sha256=sha(dungeon),
                    containers=["SLUS_006.14", "DUNGEON/DUNGEON.BIN"]),
        import_rule="The PsxRender bridge imports only the resources listed here; the quarantine is never imported.",
        quarantine_excluded=QUARANTINE,
        resources=entries,
        type29=dict(report="report_verification/parent_verified_report.json",
                    decoded_sha256=verification["decoded_sha256"], decoded_bytes=verification["decoded_bytes"]),
    )
    write_reports(args.output, manifest, verification, blob, payload)
    print(f"{len(entries)} resources exported under {args.output}/sprites")
    print(f"type-0x29: {verification['decoded_bytes']} bytes, {verification['compressed_bytes_consumed']} consumed, "
          f"sha256 {verification['decoded_sha256'][:16]}...")


if __name__ == "__main__":
    main()
