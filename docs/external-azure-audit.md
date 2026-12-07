# External research audit: forestbelton/azure

> Imported from the `azure-dreams-remake` repository (`git clone git@github.com:zookinheimer/azure-dreams-remake.git ~/git/azure-dreams-remake`; copied from `main` at `4890668`). Paths and IDs in this file that do not resolve in this repository (`ref/`, `tools/`, `AD-0xx` task IDs, and `docs/` files not copied here) refer to that repository.

**Repository:** `https://github.com/forestbelton/azure`
**Pinned commit:** `3beb6b4974692cbee80aec5016183f3d2f427b6f`
**Audit date:** 2026-08-06
**Auditor:** local agent (AD-002.18)
**Source:** [`backlog/tasks/ad-002.18`](../backlog/tasks/ad-002.18%20-%20Validate-and-incorporate-external-NTSC-U-reverse-engineering-findings.md)

## Binary identity

`spec.yaml` and Splat configurations declare the following SHA-1 values:

| File | External SHA-1 | Sector | Size |
| --- | --- | ---: | ---: |
| Raw disc (`az.bin`) | `fab68454be5e4e48f7a43ac797cc8c47325c6a20` | — | — |
| `SLUS_006.14` | `e6bfbb95ff6676899e077481221d73ddd4d3bf52` | 24 | 0x80000 |
| `MAIN/MAIN.BIN` | `69f63236b7ab2260e2e9aa2048ce7aa540bdbe6d` | 1817 | 0x275800 |
| `TOWN/TOWN.BIN` | `b946a57aa5fc8cec29db3ecabad6e6b76df418b7` | 3077 | 0x101b800 |
| `DUNGEON/DUNGEON.BIN` | `27f9fcc384a570a991e349b920881e7070c0e13c` | 12310 | 0x1a86800 |

These SHA-1 values were verified against the local NTSC-U files during the
parent task (AD-002.18). The values in `spec.yaml` and the per-file Splat
YAMLs are internally consistent — `slus_006.14.yaml` declares the same
`e6bfbb95...` hash as `spec.yaml`, and `main.bin.yaml` declares
`69f63236...` which matches. Sectors and sizes agree with the local
`docs/reverse-engineering.md` filesystem table.

**Classification:** verified. Offsets are directly comparable between the
external analysis and our local disassembly.

## Runtime address conversion (corrected)

An earlier revision of this audit miscalculated runtime addresses from Splat
file offsets by roughly `0x8800`. The Splat `code` segment for
`slus_006.14.yaml` declares:

```yaml
- type: code
  start: 0x800
  vram: 0x8002D000
```

with the comment "`0x800` was added to all the offsets here to account for
start addr". The correct conversion is therefore:

```text
runtime = 0x8002D000 + (file_offset - 0x800)
```

This is not just inferred from the YAML: the external repo's own
`src/azure/commands/symbols.py` contains the authoritative inverse of this
formula, used to convert *its own* runtime symbol dumps back into Splat file
offsets:

```python
def get_addr(raw_addr: str) -> int:
    addr = int(raw_addr, base=16) - 0x8002D000 + 0x800
    assert addr >= 0
    return addr
```

Recomputed, `0x72a8` maps to `0x80033aa8` and `0x33618` maps to `0x8005fe18`
(not `0x8003c2a8` / `0x80065618` as previously stated). These are **runtime
KSEG0 RAM addresses**, not GPU VRAM — Splat's `vram:` field name is
conventional PSX-modding terminology for "virtual runtime address", unrelated
to the GPU's separate framebuffer address space.

As an independent sanity check on the corrected formula: the segment
immediately before `0x72a8` is `[0x7130, asm, psyq/libsn/SNMAIN]` (the
`__SN_ENTRY_POINT` stub). Converting its start offset gives
`0x8002D000 + (0x7130 - 0x800) = 0x80033930`, which is an exact match for
this project's independently-confirmed EXE entry point
(`docs/reverse-engineering.md`, "Executable" table) and for
`__SN_ENTRY_POINT`'s own address in `slus_006.14_symbol_addrs.txt`. The
formula reproduces a value confirmed by three independent sources.

## Source inventory

The pinned commit tracks 36 files (`git ls-files` at
`3beb6b4974692cbee80aec5016183f3d2f427b6f`). Every one is classified below;
none were skipped.

| Path | Classification | Note |
| --- | --- | --- |
| `.gitignore` | not applicable | build artifact excludes only |
| `Makefile` | not applicable | author's own build pipeline invocation |
| `README.md` | not applicable | project description only |
| `TODO.md` | not applicable | author's task list, no technical content |
| `extract.py` | unverified | root-level disc/spec extractor (pydantic `Spec` over `bincue`); different architecture from our `tools/extract_disc.py`, not used |
| `ghidra/mark_azure_shiftjis_strings.py` | tooling only, incompatible with sibling tool | see "Ghidra Shift-JIS annotator" below |
| `include/gte.inc` | not used | MIPS GTE assembler macros, no project-specific data |
| `include/macro.inc` | not used | generic assembler macros |
| `pyproject.toml` | reviewed for licensing | declares `license = "MIT"` but no LICENSE file at pinned commit; see Licensing |
| `spec.yaml` | verified | disc extraction spec; SHA-1s cross-checked in Binary identity |
| `splat/ext/__init__.py` | not applicable | empty package marker |
| `splat/ext/shiftjis.py` | format hypothesis, accepted with gaps | see below |
| `splat/main.bin.yaml` | verified (container offsets) / inferred (labels) | see below |
| `splat/main.bin_undefined_funcs_auto.txt` | no findings | 0 entries |
| `splat/main.bin_undefined_syms_auto.txt` | no findings | 0 entries |
| `splat/slus_006.14.yaml` | inferred | segment map; runtime math corrected above |
| `splat/slus_006.14_symbol_addrs.txt` | external candidate (6 of 268 corroborated by exact-address overlap) | see "Boot symbol map" below |
| `splat/slus_006.14_undefined_funcs_auto.txt` | accepted as corroboration only | 20 unnamed function candidates; `func_8006124C` corroborates a function boundary at the address this project independently names `PsyQ_CdIntToPos` |
| `splat/slus_006.14_undefined_syms_auto.txt` | accepted as corroboration only | 136 unnamed data-symbol candidates; `D_80088760` corroborates the boot executable referencing the runtime-confirmed shared overlay-load address from AD-002.04 |
| `splat/town.bin.yaml` | rejected | effectively empty (one commented-out segment) |
| `splat/town.bin_undefined_funcs_auto.txt` | no findings | 0 entries |
| `splat/town.bin_undefined_syms_auto.txt` | no findings | 0 entries |
| `src/azure/__about__.py` | not applicable | version string stub |
| `src/azure/__init__.py` | not applicable | empty package marker |
| `src/azure/commands/__init__.py` | not applicable | empty package marker |
| `src/azure/commands/bincue.py` | unverified | BIN/CUE sector reader; different architecture from our `tools/extract_disc.py`, no tests, not used |
| `src/azure/commands/extract.py` | not used | CLI wrapper that extracts symbol names from PSY-Q `.LIB` build artifacts via `psylib.py`; we do not have the original PSY-Q `.LIB` files |
| `src/azure/commands/findstr.py` | format hypothesis, byte rules independently confirmed by AD-002.14 | see below; **its JSON output is incompatible with the Ghidra helper** |
| `src/azure/commands/lib.py` | not used | PSY-Q `.LIB` module add/update/extract CLI (`add_modules`/`update_modules` raise `NotImplementedError` even upstream); no `.LIB` artifacts available |
| `src/azure/commands/shiftjis.py` | not used | build-time `.shiftjis` assembler-directive converter for the author's own Splat/GNU-AS pipeline; this project does not reassemble the executable |
| `src/azure/commands/symbols.py` | accepted, used to correct this audit | contains `get_addr()`, the authoritative runtime-to-file-offset formula; see "Runtime address conversion" above |
| `src/azure/main.py` | not applicable | CLI subcommand dispatcher wiring only |
| `src/azure/psylib.py` | not used | PSY-Q `.LIB` binary codec; no `.LIB` artifacts available, different toolchain |
| `tools/lib2ar.sh` | rejected | different toolchain (we use radare2, not PSY-Q relink) |
| `tools/make-img.py` | verified format hypothesis, reimplemented | see below |
| `tools/parse-vab.py` | partial hypothesis accepted | see below |

### Accepted findings

#### Boot symbol map (`splat/slus_006.14_symbol_addrs.txt`)

268 named entries: 235 `type:func`, 11 `type:asciz`, 16 `type:u32`, 6
`type:u8` (~235 functions / ~33 data locations, matching the original
estimate). A further 9 lines are commented-out unresolved placeholders
(`// ADDR = ??;` or `// ?? = ADDR;`) with no name at all and are excluded
from this count. Overwhelmingly PSY-Q SDK routines (libcd, libgpu, libgte,
libc, libapi, libcard, libds, libetc, libsn).

**Cross-reference against local `tools/r2/azure-dreams.r2` and
`docs/reverse-engineering.md`:** an earlier revision of this audit claimed
the two address sets "do not overlap." That claim was wrong. A direct,
exhaustive intersection of every hex address in the local documents against
every named address in `slus_006.14_symbol_addrs.txt` finds **six** exact
overlaps:

| Address | External name | Local name | Names agree? |
| --- | --- | --- | --- |
| `0x80033930` | `__SN_ENTRY_POINT` | `psx_startup` / EXE entry point | same function, different naming convention |
| `0x8003c9f8` | `main` | `game_main_loop` (provisional) | same function, different naming convention |
| `0x80063224` | `CdRead` | `PsyQ_CdRead` | yes |
| `0x80063328` | `CdReadSync` | `PsyQ_CdReadSync` | yes |
| `0x800672d8` | `LoadImage` | `PsyQ_LoadImage` | yes |
| `0x8006a144` | `Krom2RawAdd` | Krom2RawAdd BIOS trampoline (AD-002.14, identified via `B0`/`0x51` call convention) | yes |

The last row is a new finding from this corrected pass: AD-002.14
independently identified the `0x8006a144` trampoline as `Krom2RawAdd` from
its BIOS table/function call convention, with no knowledge of the external
map. The external map names the identical address `Krom2RawAdd`. This is a
genuine independent corroboration, not a coincidence of overlapping address
ranges.

One name in the external map is **not** corroborated and the earlier
revision's claim about it was wrong: `CdIntToPos` is not in the external
map at all. This project's `PsyQ_CdIntToPos` is at `0x8006124c`; the
external map has no entry there. Its nearest neighbors are
`CdDataCallback` at `0x80061208` and `CdPosToInt` at `0x80061350` — a
different function, at a different address, with a related-but-distinct
name. `CdRead`, `CdReadSync`, and `LoadImage` cannot simultaneously be
"external candidates" (per the earlier revision's own summary table) and
"independently identified locally" for the same address without
contradiction; they are now correctly classified as both — a case where an
external-candidate name is corroborated by independent local evidence, not
merely proposed by the map. `CdIntToPos` remains a local-only identification
with no external corroboration by name, though `slus_006.14_undefined_funcs_auto.txt`
lists `func_8006124C = 0x8006124C` — the external tool's own automated
function-boundary detector found a function there, which corroborates that
*something* callable exists at that address without corroborating the name.

The remaining ~262 named entries do not exact-match any local address and
stay `external_candidate`.

**Classification:** external candidate for all names except the six
addresses above, which are corroborated by independent local
identification and are upgraded accordingly. The remaining ~262 names
remain external candidates until matched to local static or runtime
evidence.

#### Splat segment map (`splat/slus_006.14.yaml`)

Maps the boot executable into named segments (PSY-Q libraries, game code,
Shift-JIS string data). With the corrected runtime formula above, the
region Splat treats as unclaimed by any named PSY-Q library (and therefore
plausibly game-authored) runs from `0x80033aa8` to `0x8005fe18`. This
range contains, but is not identical to, this project's own game-authored
annotation focus (entry point `0x80033930` through `0x80041344`
per `docs/reverse-engineering.md`); the local annotations also separately
extend past `0x8005fe18` for the individually-identified SDK wrapper
functions in the table above.

String segments at `0x541d0`–`0x54240` label character name components
(`boy`, `man`, `cat`, `dog`, etc.). These are plausible but content-label
judgments, not runtime evidence.

**Classification:** inferred. Segment boundaries agree with known MIPS
code/data patterns and our local function addresses, but segment names and
boundaries are not runtime-confirmed.

#### MAIN.BIN Splat config (`splat/main.bin.yaml`)

Maps MAIN.BIN into named regions: a song header (`song1.kdt`), VAB at
`0x3000`, the Kewne loading image at `0x20000`, Shift-JIS string table at
`0x20800` (beldo, rock, storm_wall, ice_wall, fire_wall, selfi, ghosh, guy,
salaman, frog, rainbow, maximum_egg, maximum, vermilion, golem_egg,
cinnabar, tyrant_egg), and image blocks at `0x221800`, `0x226800`,
`0x257000`, `0x258800`.

**Cross-reference:** offsets `0x20000`, `0x221800`, `0x226800`, `0x257000`,
`0x258800` match exactly with our local `tools/image_assets.json` container
boundaries. The Shift-JIS string table start offset `0x20800` also matches
exactly the start of AD-002.14's own independently verified 133-record
`main-item-monster-and-egg-names` table (`tools/text_assets.json`,
`0x00020800`–`0x00021266`) — see the AD-002.14 impact section below for the
upgraded classification.

**Classification:** verified for container/image offsets (confirmed by
`tools/decode_images.py`) and for the MAIN string-table start offset
(confirmed by AD-002.14's independent decode). The semantic labels
themselves (e.g., "beldo", "kewne") remain external candidates —
undecoded content-label guesses this project has not verified.

#### TOWN.BIN Splat config (`splat/town.bin.yaml`)

Entirely `bin` type with one commented-out `az_string` segment. Effectively
empty — provides no actionable information.

**Classification:** rejected. No useful mapping.

#### No DUNGEON.BIN Splat config

The repository does not contain a `dungeon.bin.yaml` or any DUNGEON symbol
map.

**Classification:** not provided.

### Format hypotheses (not confirmed by the external repo)

#### Graphics parser (`tools/make-img.py`)

Proposes a record-based container with types 1 (compressed texture), 2
(CLUT), 5 (raw texture), 6 (CLUT with transform flag), and an LSB-first
literal/back-reference decompressor. Types 3, 4, 7, 8, 9 are explicitly
unimplemented.

**Comparison with local implementation:** our `tools/decode_images.py`
implements the same format with bounds checks, VRAM validation, payload
overlap detection, malformed-input tests, and synthetic round-trip
fixtures. The local implementation was verified against the actual
executable's dispatcher at `0x80041344` and decompressor at `0x8004068c`.
The external script served as the initial hypothesis; our implementation
provides the evidence.

**Classification:** verified format hypothesis, locally reimplemented with
bounds-checked tools. The external code itself was not copied (see
licensing below).

Key differences from the external implementation:

- Our version validates record headers (length == 16), payload offsets,
  VRAM bounds (1024×512), and back-reference distances — the external
  version has no bounds checks.
- Our version handles multiple records per container — the external
  version assumes exactly one texture and one CLUT.
- Our version is stdlib-only — the external version depends on PIL.

#### VAB parser (`tools/parse-vab.py`)

Reads the 32-byte VAB header, all 128 program attribute slots,
`num_programs × 16` tone attribute slots, and the 256-entry VAG offset
table (shifted by 3 for 8-byte units).

**Comparison with local implementation:** our `tools/extract_audio.py`
implements the full VAB validation including the complete VAB header, all
program/tone/VAG references, 16-byte ADPCM frame alignment, and
total-size bounds checking. It also implements SEQ parsing (not present
in the external repo). The external parser's 8-byte VAG-size
interpretation is correct and retained in our implementation.

**Classification:** partial hypothesis accepted (VAG-size interpretation).
The external code was not copied.

#### Shift-JIS string finder (`src/azure/commands/findstr.py`)

Scans for Shift-JIS strings using custom lead-byte rules (0x81/0x82/0xFE)
with embedded control bytes (0x03/0x08/0x0A/0x11) and null termination.
Special case: 0xFE second-byte allows 0x00/0x01.

**Comparison with local implementation:** AD-002.14 independently
implemented a hash-locked scanner and decoder (`tools/decode_text.py`,
`tools/text_assets.json`) and confirmed the same byte-class rules against
known on-screen text (see `docs/reverse-engineering.md`, "Encoding and
record boundaries"). This upgrades the byte rules from format hypothesis
to verified.

**Compatibility issue found:** `findstr.py`'s CLI prints each detected
string as JSON with the key `"length"`:

```python
print(f"""{{
    "offset": {hex(loc.offset)},
    "length": {len(loc.raw)},
    "str": "{escape_surrogates(loc.s)}"
}}""")
```

but `ghidra/mark_azure_shiftjis_strings.py` reads `record["len"]`, not
`record["length"]`:

```python
data = listing.createData(addr, string_dt, record["len"])
```

Piping `findstr.py`'s output directly into the Ghidra helper as documented
would raise `KeyError: 'len'` for every record. This project does not use
either tool (it has its own decoder), so the incompatibility is not
blocking, but it is recorded here as a source-inventory finding per
DoD #1.

**Classification:** format hypothesis, byte rules now verified locally;
the two external tools are mutually incompatible as shipped.

#### Ghidra Shift-JIS annotator (`ghidra/mark_azure_shiftjis_strings.py`)

Takes a JSON list of `{offset, len}` records and creates Ghidra data
annotations. No standalone analysis — depends on external offset lists,
and (see above) is not directly compatible with `findstr.py`'s own output
format.

**Classification:** tooling only, not directly useful without Ghidra, and
incompatible with its sibling tool as shipped.

#### Splat Shift-JIS extension (`splat/ext/shiftjis.py`)

Splat64 segment type that decodes Shift-JIS strings and emits MIPS
assembly. Commented note: "Pretty sure the game uses some special byte
sequences that aren't valid Shift-JIS, will need to expand this."

**Classification:** format hypothesis with acknowledged gaps. The author's
caveat matches this project's own findings: AD-002.14 confirmed the `fe
00`/`fe 01` dynamic-substitution slots and `03`/`08`/`0a` control bytes have
confirmed structure but unknown semantics — i.e., valid but non-standard
Shift-JIS usage, as the external author suspected.

### Code not used

#### `tools/lib2ar.sh` — PSY-Q library converter

Converts `.LIB` to `.a` via `psyq-obj-parser`. Not relevant to this
project's toolchain (we use radare2, not PSY-Q decompilation).

**Classification:** rejected. Different toolchain, no overlap with project
needs.

#### `src/azure/psylib.py`, `src/azure/commands/{extract,lib}.py`, `extract.py` (root), `src/azure/commands/bincue.py`

PSY-Q `.LIB` codec, library management CLI, disc/spec extraction, and raw
BIN/CUE sector reading. Not directly usable — different architecture, no
tests, and (for the `.LIB` tooling) this project holds no original PSY-Q
`.LIB` build artifacts to operate on. `src/azure/commands/symbols.py` is
the one exception from this group: its `get_addr()` function was used
above to correct this audit's runtime-address math.

**Classification:** unverified/not used. Would need independent validation
before use; not currently needed.

#### `include/gte.inc`, `include/macro.inc` — MIPS assembly includes

GTE inline macro definitions and assembler macros.

**Classification:** not used. Standard PS1 assembly conveniences, not
project-specific.

#### `src/azure/commands/shiftjis.py`, `src/azure/main.py`, package `__init__`/`__about__` files

Build-time assembler-directive conversion and CLI wiring for the external
project's own Splat/GNU-AS toolchain. Not applicable — this project does
not reassemble the executable.

**Classification:** not applicable.

## Licensing

`pyproject.toml` declares `license = "MIT"`, but **no standalone LICENSE
file exists** at the pinned commit (HTTP 404 for
`https://raw.githubusercontent.com/forestbelton/azure/3beb6b4974692cbee80aec5016183f3d2f427b6f/LICENSE`).

**Decision:** no third-party code is copied from this repository. All
format hypotheses (graphics parser, VAB parser, Shift-JIS byte rules) were
independently reimplemented with bounds-checked project-owned tools. The
one line of external logic consulted verbatim for this audit —
`symbols.py`'s `get_addr()` runtime-offset formula — is a one-line
arithmetic identity (`addr - 0x8002D000 + 0x800`) used only to check this
audit's own math against an independent source, and is not incorporated
into any project code.

## Confidence conventions

All adopted findings follow the AD-001.05 confidence taxonomy:

- **verified** — independently confirmed by local static disassembly or
  runtime observation. Applies to: SHA-1 hashes, image container offsets,
  MAIN/SLUS string-table start offsets, `LoadImage`/`CdRead`/`CdReadSync`/
  `Krom2RawAdd` addresses and names, decompressor address, record
  dispatcher address, the corrected runtime-address formula, the
  Shift-JIS byte-class rules.
- **inferred** — strong static evidence without runtime confirmation.
  Applies to: segment boundaries from Splat configs, `CdIntToPos`'s
  function-boundary corroboration (address only, not name).
- **external candidate** — name, address, or behavior proposed by the
  external source without local confirmation. Applies to: ~262 remaining
  PSY-Q SDK function names, string semantic labels (e.g., "beldo",
  "kewne", character-name fragments).

No external finding has been upgraded to "confirmed" without local
evidence. PsyQ names imported from the symbol map retain the
`external_candidate` suffix per the convention in
`docs/reverse-engineering.md`, except the six addresses independently
corroborated above.

## Impact on consuming tasks

### AD-002.04 (Carve and annotate code-bearing overlays)

- Symbol map provides a comprehensive SDK name reference. Six addresses
  are corroborated by independent local evidence (`__SN_ENTRY_POINT`/entry
  point, `main`/`game_main_loop`, `CdRead`, `CdReadSync`, `LoadImage`,
  `Krom2RawAdd`); the remaining ~262 names stay `external_candidate`.
- `slus_006.14_undefined_syms_auto.txt` records `D_80088760`, i.e. the
  boot executable's own code/data references the address `0x80088760` —
  this corroborates, from an independent static source, that
  AD-002.04's runtime-confirmed shared MAIN/TOWN/DUNGEON overlay-load
  destination is a real, meaningful constant in the boot executable
  rather than a coincidental match.
- **No DUNGEON mapping available** — our local carving of `dungeon.core`
  (sectors 326–512) has no external corroboration.

### AD-002.05 (Extract and validate VAB/SEQ audio blocks)

- External VAB parser's 8-byte VAG-size interpretation confirmed correct.
- External parser lacks bounds checks, SEQ support, and independent
  validation. Our implementation covers all 23 VABs and 2 SEQs with full
  validation.
- No code was copied from the external parser.

### AD-002.06 (Trace GPU uploads and decode texture/CLUT layouts)

- `make-img.py` provided the initial format hypothesis (record types
  1/2/5/6, back-reference decompressor, CLUT coordinate math). Our
  implementation independently verifies every finding against the
  executable's runtime dispatcher and adds bounds checks.
- `main.bin.yaml` image offsets match our container boundaries exactly.
- Kewne loading sprite name is an `external_candidate` label.

### AD-002.14 (Extract and decode text tables, fonts, dialogue)

- The external scanner's byte-rule hypothesis (lead bytes
  `0x81`/`0x82`/`0xFE`, control bytes `0x03`/`0x08`/`0x0A`/`0x11`, `0xFE`
  second-byte `0x00`/`0x01`) is upgraded to **verified**: AD-002.14's own
  hash-locked scan and decoder confirmed the same rules against known
  on-screen text.
- The external MAIN string-table start offset `0x20800` exactly matches
  the start of AD-002.14's independently verified 133-record
  `main-item-monster-and-egg-names` table (`0x00020800`–`0x00021266`).
  Reproduce with `task disc:decode-text` (hash-checked against
  `tools/text_assets.json`).
- The external SLUS segment start offset `0x541d0` exactly matches the
  start of AD-002.14's independently verified `slus-small-ui-labels`
  family (`0x000541d0`–`0x0005437c`, one of four regions in a 32-record
  table). Same reproduction command.
- The specific candidate semantic labels the external repo guessed (e.g.,
  "beldo", "boy", "man") remain unverified content-label judgments; this
  project does not decode or commit dialogue/label text, so those
  specific labels stay `external_candidate`.
- No decoded dialogue is committed — text findings above cite ranges,
  hash locks, and a reproduction command, never decoded content.

## Summary

| Category | Count | Accepted (verified/local-confirmed) | Rejected | Unverified / external candidate |
| --- | ---: | ---: | ---: | ---: |
| SHA-1 hashes | 5 | 5 | 0 | 0 |
| Symbol map entries | 268 | 6 (exact-address corroborated) | 0 | 262 |
| Undefined-symbol table entries | 156 (20 funcs + 136 syms, SLUS only; MAIN/TOWN empty) | 2 corroborating (`func_8006124C`, `D_80088760`) | 0 | 154 (no local match) |
| Format hypotheses | 4 | 4 (graphics, VAB partial, Shift-JIS byte rules, Krom2RawAdd naming) | 0 | 0 |
| Container offsets (MAIN) | 6 (5 image + 1 string-table start) | 6 | 0 | 0 |
| Splat segment maps | 3 | 1 (partial, inferred) | 1 (TOWN, empty) | 1 (DUNGEON, missing) |
| Non-technical files (docs/build/config) | 9 | n/a (not applicable) | — | — |

The external repository is a useful hypothesis generator and address
cross-reference. Several of its hypotheses — the MAIN/SLUS string-table
start offsets, the Shift-JIS byte-class rules, and one SDK function name
(`Krom2RawAdd`) — turned out to be independently corroborated by this
project's own local work, not merely plausible guesses. Others (most PSY-Q
SDK names, all semantic string labels, the DUNGEON mapping) remain
unconfirmed. No code was copied due to the unresolved licensing question.
