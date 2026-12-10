import struct
import sys
import tempfile
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from verified_decode.extract_verified_sprites import color, detile_4bpp, parse_metadata
from regenerate_verified_decode import write_reports
from verified_decode.verify_container_reports import decode_lz

DECOMP_LZ = Path(__file__).resolve().parents[3] / "azure-dreams-decomp/tools/decoded/lz.py"


class VerifiedDecodeTests(unittest.TestCase):
    @unittest.skipUnless(DECOMP_LZ.is_file(), f"needs the sibling decomp checkout: {DECOMP_LZ}")
    def test_lz_returns_payload_and_consumed_size(self):
        # Literal A, short reference of length two at distance one, then terminator.
        stream = b"\x26A\x01\x00\x00padding"
        self.assertEqual(decode_lz(stream), (b"AAA", 5))
        with self.assertRaisesRegex(ValueError, "exceeds limit"):
            decode_lz(stream, 2)
        with self.assertRaisesRegex(ValueError, "truncated"):
            decode_lz(stream[:4])

    def test_preview_colors_leave_stp_out_of_alpha(self):
        self.assertEqual(color(0), (0, 0, 0, 0))
        self.assertEqual(color(0x8000), (0, 0, 0, 255))
        self.assertEqual(color(0x801F), (255, 0, 0, 255))
        self.assertEqual(color(0x7FE0), (0, 255, 255, 255))
        self.assertEqual(color(0x0018), (198, 0, 0, 255))

    def test_detile_uses_column_major_quadrants_and_low_nibble_first(self):
        packed = b"".join(bytes([value]) * 0x2000 for value in (0x21, 0x43, 0x65, 0x87))
        indices = detile_4bpp(packed)
        top_row = bytes([1, 2]) * 64 + bytes([5, 6]) * 64
        bottom_row = bytes([3, 4]) * 64 + bytes([7, 8]) * 64
        self.assertEqual(indices, top_row * 128 + bottom_row * 128)
        with self.assertRaises(ValueError):
            detile_4bpp(packed[:-1])

    def test_metadata_keeps_raw_pointers_and_resolves_offsets(self):
        anchor = 0x80010000
        bank = bytearray(84)
        struct.pack_into("<10I", bank, 0, anchor + 40, 1, anchor + 60, anchor + 84,
                         0, 0, 0, 0, 0, anchor)
        struct.pack_into("<I", bank, 40, anchor + 44)
        struct.pack_into("<HHIHHI", bank, 44, 8, 2, anchor + 60, 0, 1, anchor + 44)
        struct.pack_into("<BBbbHHBBBB", bank, 60, 0x40, 44, -5, 3, 0, 2, 7, 8, 9, 10)
        struct.pack_into("<BBbbHHBBBB", bank, 72, 0xA0, 44, 0, -4, 0x80, 0x7A00, 0, 0, 0, 0)

        metadata = parse_metadata(bank)
        self.assertEqual(metadata["anchor"], anchor)
        self.assertEqual(metadata["animation_table_offset"], 40)
        self.assertEqual(metadata["animation_count"], 1)
        self.assertEqual(metadata["typed_references_end"], 60)
        self.assertEqual(metadata["references"], [
            dict(metadata_offset=44, flags=8, kind=2, pointer=anchor + 60),
            dict(metadata_offset=52, flags=0, kind=1, pointer=anchor + 44),
        ])
        self.assertEqual(metadata["kind_counts"], {"2": 1, "1": 1})
        chain, = metadata["chains"]
        self.assertEqual(chain["pointer"], anchor + 60)
        self.assertEqual(chain["parts"], [
            dict(metadata_offset=60, flags=0x40, gpu_code=44, x=-5, y=3, tpage_raw=0,
                 clut_raw=2, u=7, v=8, width=9, height=10, is_callback=False,
                 source_page="resource_atlas", texture_mode=0),
            dict(metadata_offset=72, flags=0xA0, gpu_code=44, x=0, y=-4, tpage_raw=0x80,
                 clut_raw=0x7A00, u=0, v=0, width=0, height=0, is_callback=True,
                 source_page="alternate_shared_page", texture_mode=1),
        ])
        bank[72] &= 0x7F
        with self.assertRaisesRegex(ValueError, "Unterminated"):
            parse_metadata(bank)

    def test_type29_report_file_is_the_bare_payload(self):
        payload = bytes(range(251)) * 3
        verification = dict(
            source_file_offset_hex="0x7E4000", source_lba=1, chunks=1, compressed_bytes_consumed=2,
            decoded_bytes=len(payload), decoded_sha256="00",
            adg1=dict(count=1, faces=2, vertices=3, normals=4, aux=5),
        )
        with tempfile.TemporaryDirectory() as tmp:
            out = Path(tmp)
            (out / "sprites").mkdir()
            write_reports(out, dict(source=dict(dungeon_sha256="00", exe_sha256="00")), verification, payload)
            written = (out / "report_verification" / "floor_tileset_type29_decoded.bin").read_bytes()
        self.assertEqual(written, payload)

