# Reverse-engineering notes

> Imported from the `azure-dreams-remake` repository (`git clone git@github.com:zookinheimer/azure-dreams-remake.git ~/git/azure-dreams-remake`; copied from `main` at `4890668`). Paths and IDs in this file that do not resolve in this repository (`ref/`, `tools/`, `AD-0xx` task IDs, and `docs/` files not copied here) refer to that repository.

## Verified disc identity

The supplied image is a MAME CHD v5 containing one `MODE2_RAW` track.

| Property | Value |
| --- | --- |
| CHD logical size | 310,768,704 bytes |
| CHD units | 126,948 at 2,448 bytes each |
| CD frames reported in metadata | 126,946 |
| CHD SHA-1 | `0d9bf1202f472ac003f5a6a7106f0bee735990de` |
| CHD data SHA-1 | `8fe8088f2b85bb3e8627a62bbd1e0167a62336fc` |
| CHD SHA-256 | `d6d4991707826760cd53b3652c975c2952e3bd9d48310c141619ab34ae152d04` |
| ISO volume | `KONAMI` |
| ISO creation timestamp | 1998-05-19 10:00:00 |

The raw track SHA-256 is
`2d6843c42ca595687b3780e20ab8c8873705ccead5c8bbc0b69d1fa70bc00a90`.
The derived 2,048-byte-sector ISO SHA-256 is
`13e1deac733a8c37ff1cee4dec46c65d323286db8b891c59ab4f9bc4df27de13`.

## Disc filesystem

The data files are all multiples of a 2,048-byte CD sector. The large BIN files
are therefore best treated first as sector-addressed bundles, not conventional
archives with filenames.

| File | Bytes | Sectors | Likely role |
| --- | ---: | ---: | --- |
| `SLUS_006.14` | 524,288 | 256 | Boot executable |
| `OVMOVIE.BIN` | 3,145,728 | 1,536 | Movie/MDEC code or data overlay |
| `MAIN/MAIN.BIN` | 2,578,432 | 1,259 | Shared boot/menu resources |
| `TOWN/TOWN.BIN` | 16,889,856 | 8,247 | Town code and resources |
| `DUNGEON/DUNGEON.BIN` | 27,813,888 | 13,581 | Dungeon code and resources |
| `STR/*.STR`, `STRT/*.STR` | 208,666,624 total | 101,888 | PlayStation movie streams |

There are 19 files total on the disc: the five files above, `SYSTEM.CNF`, and
13 STR streams. `SYSTEM.CNF` boots `SLUS_006.14`, requests 4 TCBs and 16 events,
and specifies stack address `0x801fff00`.

The ISO extents locate the principal bundles at these logical block addresses:

| File | Start LBA | End LBA (exclusive) |
| --- | ---: | ---: |
| `SLUS_006.14` | 24 | 280 |
| `OVMOVIE.BIN` | 280 | 1,816 |
| `MAIN/MAIN.BIN` | 1,817 | 3,076 |
| `TOWN/TOWN.BIN` | 3,077 | 11,324 |
| `DUNGEON/DUNGEON.BIN` | 12,310 | 25,891 |

Those boundaries are useful search targets when identifying fixed-LBA CD reads,
although an isolated matching integer in code or data is not sufficient proof.

## Executable

`SLUS_006.14` is a little-endian MIPS R3000 PS-X EXE.

| Field | Value |
| --- | --- |
| Entry point | `0x80033930` |
| Load address | `0x8002d000` |
| Payload size | `0x54800` (346,112 bytes) |
| Initial stack in EXE header | `0x801ffff0` |
| SHA-256 | `ae19d8d4bdd2db9a933b1e44d70dd61be670781e441d7cb37da85250a7aed31f` |

Radare2's initial `aaa` pass identifies about 823 candidate functions. This is
only a heuristic starting point; data embedded in the text range and indirect
calls will create false positives and missed functions.

The entry point clears uninitialized memory, establishes the stack and global
pointer, and calls `0x8003c9f8`. That function initializes subsystems and then
enters a persistent update loop using an indirect callback. It is provisionally
named `game_main_loop` in `tools/r2/azure-dreams.r2`; the name is an inference,
not an original symbol.

Sony SDK strings and revision markers are present, including GPU, CD-ROM, DMA,
interrupt, and matrix-library diagnostics. These strings can be matched against
known SDK routines so those routines are separated from game-authored code.

## CD read subsystem and descriptor tables

The next milestone identified the boot executable's CD read path and the packed
format used by its static read tables.

| Address | Provisional name | Confidence and evidence |
| --- | --- | --- |
| `0x8003e39c` | `cd_request_enqueue` | Inferred asynchronous request-ring enqueuer |
| `0x8003e4fc` | `cd_command_enqueue` | Inferred queue convenience wrapper |
| `0x8003e758` | `cd_dispatch_update` | Inferred dispatcher; command 6 issues `CdlReadN` |
| `0x8003f320` | `cd_wait_for_queue` | Inferred update loop that waits for queue drain |
| `0x8003f6d4` | `make_cd_read_descriptor` | Layout confirmed directly from shifts, masks, and stores |
| `0x80041284` | `execute_cd_read_descriptor` | Resolves an optional allocation, queues command 6, and waits |
| `0x8006124c` | `PsyQ_CdIntToPos` | Identified Sony SDK routine; adds 150 and converts LBA to BCD MSF |
| `0x80063224` | `PsyQ_CdRead` | Identified Sony SDK routine |
| `0x80063328` | `PsyQ_CdReadSync` | Identified Sony SDK routine |

Each descriptor is eight little-endian bytes:

```text
word 0 = (sector_count << 23) | (destination & 0x007fffff)
word 1 = absolute disc LBA
```

A zero destination requests allocation by the loader. A nonzero destination is
stored without the `0x80000000` KSEG0 prefix. The executor reconstructs or
allocates the destination before passing the descriptor through the queue.

[`tools/map_cd_reads.py`](../tools/map_cd_reads.py) reads ISO 9660 extents,
decodes descriptors in the executable payload, and reports only long consecutive
runs that fit entirely within one disc file. Its default minimum of eight avoids
most accidental matches in MIPS instructions and arbitrary data:

```bash
./tools/map_cd_reads.py
```

Four long runs currently pass that filter:

| Table address | Entries | Files represented | Notable observation |
| --- | ---: | --- | --- |
| `0x800710f0` | 36 | `DUNGEON.BIN` | Dense one- and two-sector reads around relative sectors 4,757–4,803 |
| `0x80080b9c` | 19 | `TOWN.BIN` | Several fixed `0x80020000` destinations |
| `0x80080c40` | 75 | All principal bundles | Includes an `OVMOVIE.BIN` read at its first sector |
| `0x80080ea0` | 140 | `MAIN.BIN`, `TOWN.BIN`, `DUNGEON.BIN` | Contains paired code/data-looking loads and a complete tail index for `TOWN.BIN` |

Especially useful descriptors include the starts of `MAIN.BIN` at
`0x80081188`, the town pair at `0x80081190`/`0x80081198`, and dungeon pairs at
`0x800811b0`–`0x800811c8`. The `TOWN.BIN` descriptors from `0x80080ef8`
through `0x80081018` tile its final 111 sectors with no gap.

These are strong static candidates, not yet runtime-confirmed overlays. The
scanner deliberately labels them candidates because ordinary executable words
can satisfy the descriptor bit pattern. Emulator CD traces and program-counter
transitions are the next confirmation step.

### Tasklet relocation and the type-9 fixup record (AD-003.15.04)

AD-003.15.02/.03 located town facility/minigame native code in relocated
tasklet images loaded through the `dest=0` descriptor mechanism. This spike
settles the loading-side half of that question — whether the `dest=0` path
reaches the same record dispatcher, and what the type-9 fixup record
actually does byte-for-byte — by direct disassembly of
`extracted/files/SLUS_006.14` (pinned radare2, raw mapping
`file_offset = vram - 0x8002C800`), cross-checked by executing the real
dispatcher bytes under `tools/mips_interp.py`.

| Address | Observed behavior | Confidence |
| --- | --- | --- |
| `0x80041284` | `execute_cd_read_descriptor` entry: calls the GPU callback slot `0x80067014(0)`, then takes `dest = descriptor word0 & 0x007fffff`. | Confirmed from local disassembly |
| `0x800412b8` | Branch delay slot `lui v0, 0x8000` ahead of the `bnez` at 0x800412b4; the fixed-destination branch consumes it at 0x800412f4 (`or s0, s0, v0`) to re-add the `0x80000000` KSEG0 bit stripped by the descriptor mask. | Confirmed; matches the "stored without the KSEG0 prefix" note above |
| `0x800412bc`–`0x800412e8` | `dest=0` allocation branch: buffer base `s0 = D_8008148c`, `D_80081480 = s0`, and `a1 = s0 + ((word0 & 0xff800000) >> 12)` — the sector count shifted to a byte size, i.e. `a1` is the buffer end. | Confirmed from local disassembly |
| `0x8008148c` | The `dest=0` allocation result is this global, not a heap `malloc`: every store site writes a mode-constant (`0x80126804` at 0x8003d7b8 and 0x80040c54, `0x800e6000` or `0x80126804` selected per mode at 0x80040e90–0x80040eb0). | Store sites confirmed; exact arena ownership unresolved (inferred static staging buffer) |
| `0x80041304`–`0x80041324` | Common tail for both branches: queue CD command 6 (`0x8003e4fc` with the descriptor), wait for queue drain (`0x8003f320`), then `jal 0x80041344` with `a0` = buffer base and `a1` = end/staging pointer. | Confirmed: the `dest=0` result handling calls the same record dispatcher |
| `0x80041370` | Dispatcher walk head: `u16 type` at header +0, `u16 length` at +2, nine-entry `u32` jump table at `0x8002D630` indexed by `type - 1` (table words dumped from rodata; type 9 → `0x80041528`), advance by `length` after each handler, and stop on type 0 or a type above 9 at the loop head, or on a zero length after a handler. | Confirmed image-record dispatcher (now instruction-complete) |
| `0x80041528` | Type-9 fixup handler; see below. | Confirmed |

**Type-9 record, instruction-level format.** Header: `u16 type` (=9) at +0,
`u16 length` at +2, `u32 first_entry` at +4 (offset from the fixup base —
the dispatcher's `a0`, the buffer base at which the record table itself
sits), `u16 count` at +8, and `+0xA..0xF` zero in all ten real
representatives. Handler semantics (`0x80041528`–`0x8004154c`, branch delay
slot included): compute `slot = base + first_entry + 4`, and while
`count > 0` execute `u32[slot] = base + u32[slot]` once per count **without
ever advancing the pointer** — the reload at 0x8004153c re-reads the slot
the store at 0x8004154c (the `bgtz` delay slot) just wrote. So `count == 1`
is exactly one clean base-relative → absolute pointer rewrite, `count == 0`
touches nothing, and `count > 1` re-adds the base to the same word per pass
(final value = original + `count` × base, mod 2^32).

The loop behavior was cross-checked empirically: `0x80041344`–`0x80041588`
plus the real jump table loaded into `tools/mips_interp.py` (exact
branch-delay-slot semantics) with a synthetic `[type-9][terminator]`
container, buffer base `0x80015000`, entry values `0x80/0x90/0xA0`.
Measured `count` 0/1/2/3 → slot result unchanged / `0x80015080` /
`0x0002A080` / `0x8003F080`, and the entries after the first never touched.
`tools/decode_modules.py` reproduces these measured outputs.

**Entry shape (corrects the AD-013.02 wording).** At `base + first_entry`
the ten `DUNGEON.BIN` representatives (offsets `0x980830`, `0x982830`,
`0x984830`, `0x986830`, `0x989830`, `0x98b030`, `0x98d030`, `0x98f030`,
`0x991030`, `0x993030`; counts 37–60, each following a monster-sprite
type-1/type-6 pair with the table based at the sector-aligned buffer start)
carry an 8-byte-stride array of `{u32 tag, u32 base-relative payload
offset}` pairs — tags `0x20004`/`0x20006`/`0x20008`, e.g. at `0x980800`:
`(0x20008, 0x166c), (0x20008, 0x1678), (0x20008, 0x1690), (0x20006,
0x16a8), …`. There is no linked chain: the entries do not point at each
other, and the compiled handler rewrites only the first entry's +4 word.
Why shipping data pairs counts of 37–60 with a single-slot, self-accumulating
rewrite is not resolvable statically; it is named here as an open question
(live capture is out of scope by this project's methodology decision).
Confidence: confirmed at the instruction level (disassembly plus interpreter
execution of the real bytes).

**Town tasklet verdict.** The mechanism above is the only relocation the
descriptor-executor path performs — and the three named town runs carry no
container records at all. A faithful walk of each terminates at record 0:
the Gym-candidate run (`TOWN.BIN` file `0x78B800`) opens with the `TOTAL`
debug string (`u16 0x4F54`, out of dispatched range), the town low bank at
sector 1367 (file `0x2AB800`, 19 sectors → `0x80016000`) opens with
`u16 0` (type-0 terminator), and the sector 4072–4075 swap-slot reuse
(file `0x7F4000`) opens with `u16 0x190C`. A stride-4 scan of `TOWN.BIN`
and `MAIN.BIN` for the exact type-9 header shape found 0 hits (`DUNGEON.BIN`:
the 10 above). So the confirmed dispatcher/type-9 mechanism does not explain
these raw tasklet images; whatever fixup they receive happens outside the
record dispatcher — with the `sn` scene/overlay manager code
(`sn_main.c`/`SENGEIxx.BIN` strings, AD-003.15.03) the prime suspect — and
that remains unresolved.

`tools/decode_modules.py` ports the confirmed walk and type-9 fixup
faithfully to `(blob, synthetic_base)` — one fixup-log entry per executed
store, count>1 accumulation included — and its `report`/`relocate` commands
produced the review outputs under the ignored `analysis/local/tasklets/`:
the `DUNGEON.BIN` `0x980800` control (synthetic base `0x80100000`) yields
37 fixups at blob offset `0x194c`; the three town runs yield zero fixups
with the stop reasons above. All base addresses used are candidates, not
runtime-confirmed.

## Container observations

`MAIN.BIN`, `TOWN.BIN`, and `DUNGEON.BIN` begin with the same data through their
early shared region, then diverge. They contain a mixture of executable-looking
MIPS words, graphics-like data, sound data, and padding. They may be memory
overlays assembled into sector bundles rather than self-describing archives.

The first scan found VAB/SEQ magic in the principal bundles. AD-002.05 replaced
those provisional counts with the bounds-checked inventory below: all 23 VAB
and 2 SEQ candidates are structurally valid, and no magic candidate was
rejected.

- No standard TIM image passed strict header, block-length, and bounds checks in
  the initial scan.

The lack of validated ordinary TIM files suggests that much of the artwork is stored as
raw CLUT/pixel rectangles, compressed blocks, or a custom Konami format. A
four-byte TIM-magic search alone is not evidence that a hit is a real image;
each candidate must pass length and bounds validation and then render correctly.

## Texture and CLUT containers

AD-002.06 verified a custom record container in the local NTSC-U executable
and implemented it in [`tools/decode_images.py`](../tools/decode_images.py).
The external `make-img.py` hypothesis was useful for locating the format, but
the local disassembly now supplies the evidence used by this repository:

| Address | Locally observed behavior | Confidence |
| --- | --- | --- |
| `0x800672d8` | Wrapper passes the `LoadImage` diagnostic string to the shared GPU setup routine, then calls the GPU callback slot used for CPU-to-VRAM transfer; adjacent `StoreImage` has the same wrapper shape with the opposite callback slot. | Identified PsyQ `LoadImage` |
| `0x80041284` | Resolves or allocates the descriptor destination, queues CD command 6, waits for the request queue, and passes the resulting source buffer directly to `0x80041344`. | Confirmed CD-read-to-image-dispatch path |
| `0x80041344` | Walks records by the little-endian type and header-length halfwords, dispatches types 1–9 through a nine-entry jump table, and stops on type 0. | Confirmed image-record dispatcher |
| `0x8004068c` | LSB-first literal/back-reference decoder used by the type-1 path and by other resource loaders. A zero long-form token terminates the stream. | Confirmed custom decompressor |
| `0x8003f80c` | Derives a CLUT upload rectangle from a packed coordinate, a count of 16-color banks, and flags, then calls `LoadImage`. | Confirmed CLUT helper |
| `0x80041410` (type 7) | Before the shared CLUT upload, ORs `0x8000` (the BGR555 STP/semi-transparency bit) onto every palette color except the first, then uploads with `flags \| 0x4`. | Confirmed from local disassembly; real representatives in `DUNGEON.BIN` |
| `0x80041460` (type 8) | Before the shared CLUT upload, ORs `0x8000` onto the first 15 of every 16-color bank (the bank's 16th/last entry is left untouched), then uploads with `flags \| 0x2`. | Confirmed from local disassembly; real representatives in `DUNGEON.BIN` |
| `0x800414dc` (type 3) | Calls the type-1 back-reference decompressor with its destination taken from the global `D_80080a8c` (plus a header field), instead of the per-call scratch pointer types 1/3 otherwise share. Writes to a caller-supplied RAM buffer, not a VRAM rectangle. | Confirmed dispatch target; no plausible on-disc header (see below) |
| `0x80041500` (type 4) | Calls the PS1 kernel `memcpy` trampoline (`func_80069ed8`, BIOS `A(2Ah)`) to copy raw bytes into the same `D_80080a8c`-relative buffer. Header fields are three `u32` words, not the `u16` rect used by every other type. | Confirmed dispatch target; no plausible on-disc header (see below) |
| `0x80041528` (type 9) | Reads `u32 first_entry` at header +4 and `u16 count` at +8, then — if `count > 0` — rewrites the single `u32` at `s1 + first_entry + 4` as `s1 + value` once per count, never advancing the slot: `count == 1` is exactly one clean relative → absolute pointer rewrite and larger counts re-add the base to the same word. Operates on already-loaded RAM, not container bytes; produces no pixel data. | [Confirmed at instruction level](#tasklet-relocation-and-the-type-9-fixup-record-ad-0031504); real representatives in `DUNGEON.BIN` |

The bounds-checked decoded subset is:

| Type | 16-byte record body | Payload and action |
| ---: | --- | --- |
| 1 | `u32 offset; u16 x,y,width_words,height` | Custom-compressed texture. Decode to exactly `width_words * height * 2` bytes, then upload that VRAM rectangle. |
| 2 | `u32 offset; u16 clut_code,palette_count,flags,reserved` | Raw BGR555/STP palette data, `palette_count * 16` colors. |
| 5 | Same rectangle fields as type 1 | Raw texture data, exactly `width_words * height * 2` bytes. |
| 6 | Same fields as type 2 | Same CLUT upload plus the runtime helper's type-6 metadata flag (`flags \| 0x2`). |
| 7 | Same fields as type 2 | Same CLUT upload, but every color except the first has its STP bit forced on first (`flags \| 0x4`). See `force_semitransparency` in `tools/decode_images.py`. |
| 8 | Same fields as type 2 | Same CLUT upload, but the first 15 colors of every 16-color bank have their STP bit forced on first (`flags \| 0x2`). See `force_semitransparency`. |

Every supported header must have length 16. Payload offsets are container
relative and may not overlap the header table or one another. Rectangles must
fit 1024×512-word VRAM; raw payloads, CLUTs, compressed reads, back-reference
distances, and decompressed output sizes are all bounded. Pixel depth is not
in the upload record because `LoadImage` transfers 16-bit VRAM words:
rendering therefore uses explicit, evidence-reviewed 4bpp or 8bpp metadata.
This agrees with the [PSX-SPX GPU transfer and texture layout](https://psx-spx.consoledev.net/graphicsprocessingunitgpu/).

Types 7 and 8 are implemented as of AD-013.02: their 16-byte header is
byte-for-byte identical to types 2/6 (same `clut_rect` geometry), and
AD-013.01's scanner found clean, consistently-shaped representatives — e.g.
`DUNGEON.BIN` offset `0x007d6800` (17 records: three type-1 monster-sprite
textures followed by 14 type-7 CLUTs at sequential `clut_code`s `0x7000` +
`64*n`) — that only differ from type 2/6 in the STP-bit-forcing loop each
jump target runs before the shared upload call. That loop mutates the CLUT
colors themselves (not just an upload flag), so `parse_container` applies the
same bit-forcing transform the runtime does, giving `PaletteRecord.payload`
and `.colors` the GPU-visible values rather than the raw on-disc bytes.

Types 3, 4, and 9 remain deliberately unsupported. Their dispatch targets and
header shape are now documented above (satisfying AD-013.02's AC#1), but none
of the three fit `decode_images.py`'s texture/CLUT container model, for
different reasons:

- **Types 3 and 4** write into a global RAM buffer (`D_80080a8c`, a
  caller-supplied pointer that the dispatcher zeroes at the end of every
  outer record loop) instead of uploading a VRAM rectangle. There is no
  pixel/rect data to decode or render. A permissive header-only scan of all
  three bundles (bypassing `parse_container`'s strict validation to look for
  *any* type-3/4 header, real or not) found no instance with a plausible
  16-byte header and in-range fields for either type; every hit had an
  implausible record length or field value consistent with incidental noise
  in compressed/executable-adjacent data rather than a real record. Absent a
  real representative, and given the destination isn't VRAM even when one is
  found, both stay out of scope.
- **Type 9** has a real, common representative (10 clean hits in
  `DUNGEON.BIN`, e.g. offset `0x00980800`, always following a type-1/type-6
  monster sprite+palette pair with a small `u16` count field of 37-60). Its
  behavior is a pointer-relocation fixup over already-loaded RAM — it
  rewrites the first entry's base-relative offset into an absolute address,
  using the live value of `s1` (wherever the caller's buffer landed at
  runtime) as the fixup base. AD-003.15.04 pinned the header, the
  single-slot loop semantics, and the entry shape (an 8-byte-stride
  `(tag, offset)` pair array, not a linked chain) at the instruction level;
  see [tasklet relocation](#tasklet-relocation-and-the-type-9-fixup-record-ad-0031504).
  It carries no pixel data and cannot be
  interpreted from static container bytes alone, so it stays out of scope for
  a texture/CLUT decoder despite being real and common.

[`tools/image_assets.json`](../tools/image_assets.json) pins the MAIN bundle
hash, bounded container ranges, evidence, and render choices. `load_manifest()`
merges it with the `tools/image_assets.d/*.json` fragments (bulk generation in
[AD-013.04](#bulk-manifest-generation-ad-01304)), so the container set spans all
three data bundles rather than MAIN alone. The per-bundle counts below are
generated from the manifests (`tools/asset_coverage_ledger.py`), not counted by
hand:

| Bundle | character | monster | environment | ui | unclassified | Total |
| --- | --- | --- | --- | --- | --- | --- |
| `MAIN.BIN` | 1 | 0 | 1 | 3 | 0 | 5 |
| `TOWN.BIN` | 4 | 1 | 0 | 1 | 104 | 110 |
| `DUNGEON.BIN` | 0 | 34 | 26 | 0 | 25 | 85 |
| **Total** | **5** | **35** | **27** | **4** | **129** | **200** |

The five hand-pinned MAIN containers below stay as the validation cases whose
starts line up exactly with the boot executable's static CD descriptors:

| Container | MAIN offset / relative sector | Static descriptor coverage | Render use |
| --- | --- | --- | --- |
| `main.kewne-loading` | `0x00020000` / 64 | `0x800812c0`, 1 sector | Visually reviewed character sprite; 4bpp 64×64 render; Kewne name externally proposed |
| `main.unknown-1` | `0x00221800` / 1091 | `0x80080e28`, 10 sectors | Eleven-record validation case |
| `main.title-background` | `0x00226800` / 1101 | `0x80080e38`, 97 sectors | Visually reviewed title environment; raw 8bpp 384×512 render |
| `main.title-menu` | `0x00257000` / 1198 | `0x80080e40`, 3 sectors | Visually reviewed title UI; compressed 4bpp 128×128 render |
| `main.unknown-2` | `0x00258800` / 1201 | `0x8007164c`, 9 sectors | Four-record validation case |

These MAIN descriptor mappings are strong static source-to-bundle evidence; only
the rendered title identities and the externally proposed Kewne label remain
content-label judgments rather than runtime call traces. Reproduce validation
or local original-derived renders with:

```bash
task disc:decode-images
task disc:decode-images -- extract
```

The report writes nothing. Extraction refuses to overwrite
`extracted/images/`, emits deterministic RGBA PNGs plus SHA-256 metadata, and
keeps all decoded original art ignored. Committed fixtures contain only newly
authored synthetic bytes and round-trip types 1+6, 5+2, 1+7, and 5+8 through
serialize, parse, decompress, and render paths; malformed fixtures cover
truncation, overlaps, bounds, bad back-references, and unsupported types
(3/4/9).

### Bulk manifest generation (AD-013.04)

The five hand-pinned MAIN containers above stay in `tools/image_assets.json`
unchanged. Everything `tools/scan_containers.py` (AD-013.01) finds as
structurally valid in `TOWN.BIN`/`DUNGEON.BIN` and not already pinned is
regenerated by [`tools/generate_image_manifest.py`](../tools/generate_image_manifest.py)
into `tools/image_assets.d/unclassified.json` -- `load_manifest()` merges
every `tools/image_assets.d/*.json` fragment with the base file so the four
domain-labeling lanes (AD-013.05-.08) can each own a separate fragment
(`character.json`/`monster.json`/`environment.json`/`ui.json`) instead of
serializing edits on one file; entries move out of `unclassified.json` into
the owning fragment as a container's content is identified.

Two things aren't recoverable from the container bytes alone, so both are
recorded as an explicit `confidence` string per render rather than asserted
as fact:

- **Texture<->CLUT pairing.** Records are walked in on-disk order and split
  into runs of consecutive textures followed by consecutive CLUTs; every
  texture in a run is paired with every CLUT in the same run (e.g. a
  `DUNGEON.BIN` run of 7 body-part textures + 15 sequential-`clut_code` CLUTs
  yields 7×15 = 105 renders -- exactly the outfit-color palette swaps the
  Spriters Resource fan rip has no counterpart for).
- **4bpp vs. 8bpp depth.** `LoadImage` moves opaque 16-bit VRAM words; the
  depth used to display a texture lives in code elsewhere, not in the
  container. A CLUT with exactly one 16-color bank (`palette_count == 1`) can
  only be 4bpp, so that case is tagged `confidence: "inferred"`. A CLUT with a
  clean multiple of 256 colors is inferred as 8bpp, but the three
  hand-verified renders above prove this is genuinely ambiguous: two of them
  (`main.kewne-loading`, `main.title-menu`) are 4bpp despite
  `palette_count == 16`, and only `main.title-background` is actually 8bpp
  with the same `palette_count`. That case is tagged
  `confidence: "inferred-ambiguous-depth"` and is exactly what the per-bundle
  contact sheets (below) exist to resolve by eye.

A container that scans as structurally valid but yields no texture, no CLUT,
or no renderable pairing is still listed with a `skip_reason` string (e.g.
"no CLUT record paired with any texture group in this container") rather than
silently dropped; a candidate that fails `parse_container` entirely (likely a
code/audio overlay, per AD-013.01) is reported by `task disc:scan-images`
instead and never enters the manifest. `task disc:decode-images -- extract`
surfaces both: its `manifest.json` gains a top-level `skipped` list, and it
writes one `extracted/images/contact-sheet-<bundle>.html` per bundle grouping
every render (or skip reason) under its source container for a human to
review in one pass -- referenced PNGs stay under the same ignored tree, and
the HTML itself carries no pixel bytes.

```bash
task disc:generate-image-manifest           # rewrite unclassified.json
task disc:generate-image-manifest -- --check  # report counts only
```

## Text tables, dialogue encoding, and font glyphs

The NTSC-U localization stores visible characters as lead-byte-first 16-bit
Shift-JIS codes. It is not an ASCII string pool: the English letters and digits
are the full-width Shift-JIS forms. Normalizing each decoded glyph with Unicode
NFKC produces ordinary human-readable English without changing source bytes.
The complete structural inventory is pinned in
[`tools/text_assets.json`](../tools/text_assets.json), including all four source
hashes. The default decoder report verifies those hashes and emits only ranges,
record/glyph/control counts, and digests:

```bash
task disc:decode-text
```

An explicit local decode is available when reverse-engineering one record:

```bash
task disc:decode-text -- decode --bundle main --offset 0x25d1ec --storage nul
```

That command prints original-derived text and warns accordingly. Do not redirect
its output into a committed file. The manifest and tests contain only offsets,
hashes, short independently known labels, and newly authored synthetic records;
no dialogue dump is committed.

### Encoding and record boundaries

| Bytes | Meaning | Confidence |
| --- | --- | --- |
| `81 xx` | Shift-JIS punctuation/symbol glyph. `0x8140` is the full-width space; the standard Shift-JIS punctuation mapping applies. | Decoded locally; direct BIOS-font path below |
| `82 4f`–`82 58` | Full-width digits `0`–`9`. | Decoded locally |
| `82 60`–`82 79` | Full-width uppercase `A`–`Z`. | Decoded locally |
| `82 81`–`82 9a` | Full-width lowercase `a`–`z`. | Decoded locally |
| `fe 00`, `fe 01` | Dynamic substitution slots. The two slot meanings remain unknown, so the tool preserves them as `<DYNAMIC_0>` / `<DYNAMIC_1>`. | Structure confirmed; semantics unknown |
| `03`, `08`, `0a` | Embedded presentation controls. Their exact layout/wait semantics remain unknown and are preserved losslessly as named tokens. | Confirmed controls; semantics unknown |
| `00` | Terminator for names, menu labels, descriptions, and most system text. Records are normally padded to a 4-byte boundary, with explicitly unaligned tables marked in the manifest. | Confirmed locally |
| `11` | Terminator for dialogue/message-stream records. It is not followed by a required NUL. | Confirmed locally across SLUS, TOWN, and DUNGEON banks |

The scanner deliberately accepts only the localized `81`/`82` glyph subset
and the two `fe` substitutions when inventorying records. This rejects
Shift-JIS-shaped coincidences in textures and code. Explicit one-record decode
supports the full BIOS KROM ranges (`0x8140`–`0x84be` and
`0x889f`–`0x9872`) and fails closed on invalid/truncated pairs, missing
terminators, unknown substitution slots, or caller-supplied bounds.

The distinct verified table families are below. Ranges are bundle-relative and
half-open. A comma separates discontiguous regions belonging to one logical
family; `+ n*0x6000` names all seven repeated copies exactly.

| Bundle / table family | Range(s) | Records | Class / terminator |
| --- | --- | ---: | --- |
| SLUS actor/resource names | `0x00000848..0x00000dc0` | 101 | Names / `00` |
| SLUS content/system text | `0x00000efc..0x0000660a` | 546 | Items, spells, descriptions, system / `00` |
| SLUS dialogue bank A | `0x0003eb32..0x00040427` | 60 | Dialogue / `11` |
| SLUS spell/effect text | `0x00040fc0..0x00041622` | 38 | System / `00` |
| SLUS dialogue bank B | `0x000426bc..0x000448c7` | 68 | Dialogue / `11` |
| SLUS small UI labels | `0x00044c14..0x00044c2c`, `0x00044e8c..0x00044f84`, `0x000541d0..0x0005437c`, `0x00054b04..0x00054be0` | 32 | Menu/system / `00` |
| MAIN item/monster/egg names | `0x00020800..0x00021266` | 133 | Names / `00` |
| MAIN save/load text | `0x0025d0c0..0x0025d922` | 51 | System / `00` |
| MAIN name-entry labels | `0x002652b0..0x00265418` | 5 | Menu / `00` |
| TOWN place/menu/person names | `0x0000b000..0x0000bb60`, `0x0000c22c..0x0000d522` | 235 | Mixed names/menu / `00` |
| TOWN dialogue streams | search envelope `0x002ce000..0x00700000` | 3,714 | Dialogue records separated by other resource data / `11` |
| TOWN compendium headings | `0x008e2840..0x008e2870` | 3 | Menu / `00` |
| TOWN compendium text | `0x008e2998..0x008e97f8` | 577 | Names/descriptions / `00` |
| DUNGEON status/monster labels | `0x0000b53c..0x0000b7f8`, `0x0000c22c..0x0000d522`, `0x000a3002..0x000a3500` | 198 | Mixed names/system / `00` |
| DUNGEON secondary action labels | `0x000a3914..0x000a3a0b` | 8 | Menu / `00` |
| DUNGEON repeated name caches | 11 regions from `0x004c3a0c..0x004c3b2f` through `0x004dafc0..0x004daff1`; exact bounds in the manifest | 48 | Names / `00` |
| DUNGEON shared MAIN name copy | `0x0051d800..0x0051e266` | 133 | Names / `00` |
| DUNGEON dialogue streams | `0x0000bed8..0x0000c1fc`, `0x004bca24..0x004bcfa2`, `0x007d152c..0x007d4611`, `0x01274831..0x012c2ed2`, `0x0135ce4a..0x0135ed06` | 360 | Dialogue / `11` |
| DUNGEON compendium fragment | `0x008e7d78..0x008e7fdc` | 11 | Descriptions / `00` |
| DUNGEON repeated collar messages | `0x00ce2c40..0x00ce2c98 + n*0x6000`, `n=0..6` | 21 | System / `00` |
| DUNGEON repeated floor-limit messages | `0x00d85140..0x00d851eb + n*0x6000`, `n=0..6` | 35 | System / `00` |
| DUNGEON repeated steal messages | `0x00eab09c..0x00eab0ef + n*0x6000`, `n=0..6` | 21 | System / `00` |
| DUNGEON growth/fusion text | `0x0182c000..0x0182c34c` | 24 | System/progression / `00` |
| DUNGEON late navigation labels | `0x01830000..0x01830033` | 4 | Menu / `00` |
| DUNGEON generated-name lexicon | `0x018337ec..0x01834498` | 232 | Names / `00` |

The MAIN table at `0x00020800` and DUNGEON copy at `0x0051d800` decode to the
same 133 records and are byte-identical before their final padding byte. The
shared TOWN/DUNGEON range at `0x0000c22c` is likewise byte-identical. These
independent bundle copies support the table boundaries and record convention.
The decoder also checks two short known in-game labels at fixed offsets: the
familiar name at SLUS `0x00000db4` and the memory-card copying status at MAIN
`0x0025d1ec`. Both normalize to the expected human-readable text, independently
of the scanner that located the surrounding ranges.

The pinned external `forestbelton/azure` scanner and Splat map supplied useful
seed hypotheses for the `81`/`82`/`fe` byte classes and MAIN offsets. Local
hash-locked scans, duplicate-table comparisons, terminator statistics, and the
renderer call path below are the evidence used here; no third-party code was
copied.

### Font source and glyph layout

The boot executable's `0x8006a144` SDK trampoline sets BIOS table `B0` and
function `0x51`, identifying it as `Krom2RawAdd(shiftjis_code)`. TOWN bundle
calls at `0x008e9814` and `0x008eab34` contain the corresponding MIPS `jal`
word. The routine beginning at TOWN `0x008e97f8` passes the stored 16-bit code
unchanged, checks the BIOS failure return, reads 16-bit bitmap rows from the
returned address, and expands set bits into a render cache. Code `0x81f1` is a
game-specific override that substitutes a fixed local glyph source; its visual
identity is not yet named.

PSX-SPX documents KROM character sets 2/3 as 16×15 one-bit glyphs and the same
valid Shift-JIS ranges used by the decoder. A renderer can therefore reproduce
the mapping without guessing:

1. Read each stored glyph as a big-endian 16-bit Shift-JIS code.
2. Map the `82` ranges above to Unicode digits/Latin letters and `81` through
   standard Shift-JIS punctuation; retain `0x81f1` as a custom-glyph ID.
3. Render with 16×15 source-cell metrics (30 one-bit source bytes, 16 bits per
   row for 15 rows) or an independently authored equivalent font atlas.
4. Interpret `fe` pairs and control bytes before glyph lookup; they are not
   KROM glyph codes.

Reference: [PSX-SPX kernel/BIOS KROM functions and ROM character sets](https://psx-spx.consoledev.net/kernelbios/).

### AD-002.10 schema handoff

Content schemas should reference a stable `text_id`, not embed bundle offsets
or decoded source prose in gameplay records. A private research-only provenance
sidecar can carry `bundle`, `offset`, `storage` (`nul` or `message`), encoding
ID, and raw-record digest. Tokenized text must distinguish glyphs, dynamic slots,
and controls; unknown control semantics stay explicitly unknown instead of being
silently converted to newlines or waits. Repeated copies share one logical
`text_id` with multiple provenance locations. This keeps the future simulation
schema engine-independent while preserving enough evidence to validate a
licensed/localized content source later.

## VAB and SEQ audio blocks

[`tools/extract_audio.py`](../tools/extract_audio.py) scans all extracted disc
files, validates each candidate without third-party modules, reports exact
bundle-relative boundaries, and optionally writes the original-derived blocks
under ignored `extracted/audio/` with a JSON manifest:

```bash
task disc:extract-audio
task disc:extract-audio -- extract
```

For a contiguous VAB, the validator checks the 32-byte header, all 128 program
slots, `program_count * 16` 32-byte tone slots, the 256-entry VAG size table,
program/tone/sample references, and 16-byte ADPCM frame alignment. Each VAG
size-table entry is interpreted in 8-byte units. The declared total must equal
the computed header size plus the summed VAG body sizes and remain within the
bundle.

The SEQ files use a 15-byte header: reversed-on-disc magic `pQES`, big-endian
32-bit version 1, quarter-note resolution, 24-bit tempo, and time signature.
The validator follows delta-time VLQs, channel/running-status events, fixed-size
PlayStation tempo meta-events, and the end-of-track event. SEQ has no declared
byte length, so the complete parsed end-of-track event establishes its exact
boundary.

### Complete validated inventory

Sizes are decimal bytes and offsets are hexadecimal bytes relative to the named
bundle. `P/T/V` is program, tone, and VAG count for VABs.

| Bundle | Type | Offset | Size | Header/event detail |
| --- | --- | ---: | ---: | --- |
| `MAIN/MAIN.BIN` | combined VAB v7 | `0x00003000` | 115,472 | P/T/V 3/39/28 |
| `TOWN/TOWN.BIN` | combined VAB v7 | `0x00003000` | 115,472 | P/T/V 3/39/28 |
| `TOWN/TOWN.BIN` | combined VAB v7 | `0x0025b800` | 75,584 | P/T/V 2/19/14 |
| `TOWN/TOWN.BIN` | combined VAB v7 | `0x0026e800` | 248,000 | P/T/V 16/42/40 |
| `TOWN/TOWN.BIN` | combined VAB v7 | `0x003ca000` | 31,424 | P/T/V 1/4/4 |
| `TOWN/TOWN.BIN` | combined VAB v7 | `0x003d2000` | 14,672 | P/T/V 1/4/3 |
| `TOWN/TOWN.BIN` | combined VAB v7 | `0x003d6000` | 59,312 | P/T/V 1/13/4 |
| `TOWN/TOWN.BIN` | combined VAB v7 | `0x0045a000` | 32,960 | P/T/V 1/2/2 |
| `TOWN/TOWN.BIN` | combined VAB v7 | `0x004a2800` | 57,792 | P/T/V 1/3/3 |
| `TOWN/TOWN.BIN` | combined VAB v7 | `0x004da800` | 22,384 | P/T/V 1/3/2 |
| `TOWN/TOWN.BIN` | combined VAB v7 | `0x004fb000` | 65,472 | P/T/V 1/5/5 |
| `TOWN/TOWN.BIN` | combined VAB v7 | `0x00522000` | 61,376 | P/T/V 1/1/1 |
| `TOWN/TOWN.BIN` | combined VAB v7 | `0x00556800` | 66,160 | P/T/V 1/5/5 |
| `TOWN/TOWN.BIN` | combined VAB v7 | `0x00598000` | 11,664 | P/T/V 1/1/1 |
| `TOWN/TOWN.BIN` | combined VAB v7 | `0x005de000` | 45,712 | P/T/V 1/2/2 |
| `TOWN/TOWN.BIN` | combined VAB v7 | `0x00693000` | 46,544 | P/T/V 1/6/6 |
| `TOWN/TOWN.BIN` | combined VAB v7 | `0x00706800` | 66,560 | P/T/V 1/1/1 |
| `TOWN/TOWN.BIN` | combined VAB v7 | `0x0071b800` | 65,824 | P/T/V 1/1/1 |
| `DUNGEON/DUNGEON.BIN` | combined VAB v7 | `0x00003000` | 115,472 | P/T/V 3/39/28 |
| `DUNGEON/DUNGEON.BIN` | SEQ v1/u32 | `0x00017050` | 13,999 | PPQN 480; tempo 517,241; 3,653 events |
| `DUNGEON/DUNGEON.BIN` | SEQ v1/u32 | `0x0001a700` | 14,840 | PPQN 480; tempo 681,818; 3,838 events |
| `DUNGEON/DUNGEON.BIN` | combined VAB v7 | `0x0001e800` | 192,768 | P/T/V 14/43/47 |
| `DUNGEON/DUNGEON.BIN` | combined VAB v7 | `0x0071e800` | 75,536 | P/T/V 2/23/12 |
| `DUNGEON/DUNGEON.BIN` | combined VAB v7 | `0x00731800` | 66,496 | P/T/V 1/11/7 |
| `DUNGEON/DUNGEON.BIN` | combined VAB v7 | `0x00762000` | 251,312 | P/T/V 18/73/48 |

Only two structural types occur: combined VAB version 7 and SEQ version 1 with
a 32-bit version field. Independent parsing used the official VGMTrans v1.1
Linux AppImage (SHA-256
`a9d94aedde9992602fb1b93093783d236a8310a71227b2dd0597914deb4a89bc`).
VGMTrans identified DUNGEON VAB `0x0001e800` (extract SHA-256
`280d814a5071648d7d8e9126787bcbad251920de40d1607fdf46764ed88ef986`)
as both `VAB`/PS1 and a PS1 VAG sample collection. It identified DUNGEON SEQ
`0x00017050` (extract SHA-256
`288c452bf207cdd0d686810818a3110d00f2c11a5c26b3213105274db1e89e47`)
as `PS1 SEQ`. This independently validates one representative of each type;
the extracts and validation captures remain local and ignored.

The format implementation was checked against the archived PlayStation
[File Formats manual](https://psx.arthus.net/sdk/Psy-Q/DOCS/Devrefs/Filefrmt.pdf),
the card's pinned
[external VAB hypothesis](https://github.com/forestbelton/azure/blob/3beb6b4974692cbee80aec5016183f3d2f427b6f/tools/parse-vab.py),
and [VGMTrans](https://github.com/vgmtrans/vgmtrans). The external parser's
8-byte VAG-size interpretation was retained; its shortened table reads and lack
of bounds checks were not.

## Runtime-confirmed CD reads

Traced live in an emulator (SwanStation core, real `SCPH1001.BIN` BIOS) through a RAM-polling bridge. The bridge exposes only inter-frame RAM polling, not program-counter breakpoints, so the async CD request ring (`0x80083968`, confirmed by static disassembly of `cd_request_enqueue`/`cd_dispatch_update`) proved too transient to catch live: every poll across dozens of checkpoints — boot, menus, memory-card flow, cutscenes — read all zero there. What worked instead was diffing RAM content against the bundle files directly: read a region, search for the exact bytes in `MAIN.BIN`/`TOWN.BIN`/`DUNGEON.BIN`, and recover LBA and sector count from the matching file offset. For MAIN.BIN specifically, even that failed live (SPU-bound audio data apparently never lingers in the polled window), so its confirmation instead comes from searching a saved-state file: the emulator's `.state` files are `#RZIP`-chunked zlib streams that, once decompressed, contain a byte-exact copy of PSX main RAM at save time. Locating a known-resident anchor (the executable's own entry point at `0x80033930`) fixes the blob-offset-to-KSEG0 mapping, after which the same file-content search applies.

| Bundle | Relative sectors | LBA | Destination | Triggering transition |
| --- | --- | ---: | --- | --- |
| `MAIN/MAIN.BIN` | 9-63 (55, matches the `0x800811a0` candidate exactly) | 1826-1880 | `0x803e1aec` (auto) | Automatic: resident by the title screen, no input required |
| `MAIN/MAIN.BIN` | 67-72 confirmed (of the `0x80080c48` candidate's 67-80) | 1884-1889 | `0x80088760` (fixed) | Automatic: resident by the title screen, no input required |
| `TOWN/TOWN.BIN` | 41-46 confirmed contiguous (part of a larger run) | 3118-3123 | `0x80081f60` | Selecting "New Game" from the title screen |
| `TOWN/TOWN.BIN` | 22-163, sampled at sectors 22-26, 41, 53, and 163 | 3099-3240 | `0x80088760`-`0x800cf760` (end exclusive) | New Game naming/intro sequence |
| `DUNGEON/DUNGEON.BIN` | 358 (inside the `0x80080c40` candidate's 326-512 range) | 12668 | `0x80088760` (fixed, shared with the MAIN candidate above) | Selecting "New Game" from the title screen |

Each match is a byte-exact run of at least 48 bytes (most spans considerably
longer — the MAIN.BIN run above is 55 contiguous sectors) against content
outside the three bundles' shared 15-sector prefix, so collision with another
bundle's data is not a concern. `0x80088760` is confirmed as a reused
destination: it has held MAIN, TOWN, and DUNGEON content across different
runs depending on what the game last staged there. The TOWN resident-core
mapping below additionally shows phase-specific reuse within one bundle.
Treat it as a load view identified by bundle, source offset, and phase rather
than an address owned by one file.

## Overlay load addresses

Building on the candidate destination addresses above, each fixed (non-`auto`)
TOWN/DUNGEON destination was classified as code-bearing or data-bearing by
disassembling the corresponding bundle bytes as MIPS at their load address
(`.tools/radare2`, per-descriptor `pd`/`pdj`) and counting two opcode-specific
signals: `jal` (call) density and `jr ra` (return) density.

`jal`'s 6-bit opcode field alone gives any random word a small chance of
decoding as a call, so a raised `jal` count is suggestive but not sufficient.
`jr ra` requires a much more specific bit pattern (fixed opcode, funct, and
source register) that effectively never occurs in real data. The two known
quantities were calibrated directly against this executable before trusting
the signal on TOWN/DUNGEON content:

| Sample | Words | `jr ra` rate | `jal` rate |
| --- | ---: | ---: | ---: |
| `SLUS_006.14` CD subsystem, confirmed code (`0x8003e39c`) | 3,200 | 2.16% | 5.03% |
| `SLUS_006.14` early payload, confirmed code | 16,384 | 2.02% | 3.29% |
| `MAIN.BIN` VAB header block, confirmed data | 2,048 | 0.00% | 1.61% |
| `OVMOVIE.BIN` raw movie sector, confirmed data | 8,192 | 0.00% | 0.00% |

Any nonzero `jr ra` count in a TOWN/DUNGEON candidate is therefore strong
evidence of real code somewhere in that range, even diluted by embedded data
tables; a zero count across a large sample is strong evidence the range holds
no code at all.

### Confirmed code-bearing overlays

| Bundle offset | Destination | Evidence | Confidence |
| --- | --- | --- | --- |
| `TOWN.BIN` sectors 41–46+ | `0x80081f60` | Runtime: byte-exact match to live RAM, both in AD-002.02's original capture and independently reconfirmed live in this task (New Game → intro). Static: 90 `jr ra` / 3,072 words (2.93%), 292 `jal` — matches the confirmed-code calibration band. | Confirmed (static + runtime) |
| `TOWN.BIN` sector 53 (phase-specific one-sector copy) | `0x80088760` (shared slot, see below) | Runtime: byte-exact match during the household-intro phase. Static: 17 `jr ra` / 512 words (3.32%), 30 `jal`; execution from this copied view is not yet runtime-confirmed. | Confirmed contents and address; execution unconfirmed |
| `TOWN.BIN` sectors 22–163 (code analysis begins at sector 26) | `0x80088760`–`0x800cf760` (end exclusive) | Runtime: byte-exact anchors at sectors 22-26, 41, 53, and 163 all share one constant file-to-RAM mapping; sector 164 is a zero-filled end marker. Static: direct-call targets align with stack prologues throughout the mapped code window. | Confirmed (static + runtime) |
| `DUNGEON.BIN` sectors 326–512 (the same `0x80080c40` candidate's 187-sector run; AD-002.02 confirmed sector 358 live) | `0x80088760`–`0x800e5f60` (end exclusive) | Runtime: AD-002.02's live confirmation of sector 358. Static: nonzero `jr ra` throughout the sampled run — 11/4,096 (rel. sector 326), 75/6,144 (rel. sector 358), 33/4,096 (rel. sector 480) — confirming code spans the range rather than one lucky sample. | Confirmed (static + runtime) |
| `TOWN.BIN` sectors 4549–4597, plus a 1-sector patch at sector 5110 | `0x8011ac98` | Static only: 66 `jr ra` / 25,088 words (0.26%), 174 `jal`. Below the pure-code calibration band (consistent with a code+data mix, common in overlays) but far above the zero-`jr ra` data baseline. Not reached live — the accessible early-game path (New Game → naming → household intro) never visits whatever facility owns this offset. AD-009.02 added `jal`-resolution and base-control-sweep evidence for the load address — see "Splat disassembly coverage" below. | Candidate code (static evidence only, strengthened) |
| `TOWN.BIN` sectors 3863–3907 | `0x80526400` (KUSEG alias of physical `0x80126400`) | Static only (AD-003.15.05): prologue-consistency sweep — unique base aligning all 12 absolute `0x8052xxxx` call targets onto strict prologues (best shifted 9/12), 27/27 in-window `jal` on prologues, absolute self-pointer tables pinning the base; splatted (67 labels). Gym minigame debug strings embedded. No static descriptor names the destination. | Candidate code (static evidence only) |
| `TOWN.BIN` sectors 4064–4066 | `0x8070200c` (KUSEG alias of physical `0x10200c`) | Static only (AD-003.15.05): jal-anchor prologue sweep 19/19 internal sites; carries the `sn_main.c`/`ov_work` strings and the eleven `\vx035\data\sn\SENGEInn.BIN` scene-name blocks (not disc files — ISO listing) with an 11-entry pointer table and byte→handler dispatch at `func_80702930`. | Candidate code (static evidence only) |

### Reproducible carving and focused annotations

[`tools/r2/overlays.json`](../tools/r2/overlays.json) is the machine-readable
source of truth for the carved views. It pins each bundle hash, source-sector
range, runtime address, narrower analysis window, confidence, candidate entry
roots, and selected high-value direct-call edges. The launcher verifies the
source hash before reporting or opening a view:

```bash
task disc:carve-overlays -- list
task disc:carve-overlays -- report
task disc:carve-overlays -- open town.core
task disc:carve-overlays -- open dungeon.core
```

The `open` command maps the original ignored bundle directly at its runtime
address in the pinned radare2 build and loads the matching focused script from
[`tools/r2/overlays/`](../tools/r2/overlays/). It does not create or commit a
copy of the carved bytes. Automatic traversal to callees is disabled because
addresses outside a given slice may belong to a different simultaneous load
view. The current views are:

| ID | Source sectors | Runtime range | Focused roots/path |
| --- | --- | --- | --- |
| `main.shared-bank` | MAIN 67-80 | `0x80088760`-`0x8008f760` | `0x80088bd0`; sprite-layout calls to `GetClut`/`SetSprt` candidates |
| `town.low-window` | TOWN 41-46 | `0x80081f60`-`0x80084f60` | `0x80082b50` tail-jumps into the resident town core |
| `town.core` | TOWN 22-163 | `0x80088760`-`0x800cf760` | resource wrappers at `0x8008b4b0`/`0x800c181c`; primitive builder and GPU upload candidates |
| `town.shared-copy` | TOWN 53 | `0x80088760`-`0x80088f60` | one-sector phase-specific copy; execution remains unconfirmed |
| `dungeon.core` | DUNGEON 326-512 | `0x80088760`-`0x800e5f60` | boot call to `0x800894a0`; primitive builder, resource loader, GPU upload, and RNG candidate paths |
| `town.facility-candidate` | TOWN 4549-4597 | `0x8011ac98`-`0x80133498` | static-only entries and resource-loader path |
| `town.facility-patch-candidate` | TOWN 5110 | `0x8011ac98`-`0x8011b498` | related one-sector variant with no code signal; ordering unknown |
| `town.sn-gym-tasklet-candidate` | TOWN 3863-3907 | `0x80526400`-`0x8053cc00` | Gym tasklet (alias window, physical `0x80126400`); roots `0x805267E0` and the string-output candidate `0x80526BFC` |
| `town.sn-manager-candidate` | TOWN 4064-4066 | `0x8070200c`-`0x8070380c` | SN scene manager (`sn_main.c`); root `func_80702930` byte→handler-table dispatcher |

All gameplay and facility names remain candidates unless runtime behavior ties
them to an observed screen or action. PsyQ names imported from the pinned
external symbol map remain suffixed `external_candidate` unless local SDK
wrapper evidence upgrades them. AD-002.06 upgraded `LoadImage` only: its
diagnostic string, GPU callback shape, adjacent `StoreImage` wrapper, and local
call paths all agree. The remaining external symbol names are still not
treated as original or confirmed symbols. The complete external audit with
per-finding provenance and confidence is in
[`docs/external-azure-audit.md`](external-azure-audit.md).

### Splat disassembly coverage (AD-009.02)

Every confirmed or candidate code-bearing bank above now has a full-coverage
splat config under [`tools/splat/`](../tools/splat/), regenerable with
`./tools/run_splat.py tools/splat/<config>.yaml` (output stays gitignored
under `analysis/local/`). Section boundaries were hand-verified by walking
prologue/epilogue/padding patterns at each edge with a local rabbitizer
script instead of trusting splat's `create_config` estimate; the per-boundary
evidence lives in each config's header comment.

| Config | Source (file range) | Runtime range | Text (file) | Status |
| --- | --- | --- | --- | --- |
| `slus_006.14.yaml` | `SLUS_006.14` `0x800`–`0x55000` | `0x8002d000`–`0x80081800` | `0x7130`–`0x3e01c` | Disassembled; boundaries confirmed by an embedded EXEC-style section table at file `0x3e028` whose text/data/bss triples tile exactly to the header `gp` (`0x80080994`) and the overlay base (`0x80088760`). File tail `0x55000`–`0x80000` is beyond the header's `t_size` and never loaded (kept as raw bin). |
| `dungeon_core_bank.yaml` | `DUNGEON.BIN` `0xa3000`–`0x100800` | `0x80088760`–`0x800e5f60` | `0xa3d40`–`0xf7700` | Disassembled; text starts exactly at the documented boot-call entry root `0x800894a0`. |
| `dungeon_low_bank.yaml` | `DUNGEON.BIN` `0x2a3000`–`0x2ba000` | `0x80016000`–`0x8002d000` | `0x2a3000`–`0x2ac584` | Disassembled; pointer-table data follows from `0x2ac588` to the end of the bank. |
| `town_core_bank.yaml` | `TOWN.BIN` `0xb000`–`0x52000` | `0x80088760`–`0x800cf760` | `0xd524`–`0x51fc0` | Disassembled; Shift-JIS string data head, zero padding after the last function. |
| `main_shared_bank.yaml` | `MAIN.BIN` `0x21800`–`0x28800` | `0x80088760`–`0x8008f760` | `0x21968`–`0x24114` | Disassembled; contents at the base runtime-observed by AD-002.02, execution not specifically traced. The AD-009.02 density sweep found no other code-signature span in `MAIN.BIN`. |
| `town_facility_bank.yaml` | `TOWN.BIN` `0x8e2800`–`0x8fb000` | `0x8011ac98`–`0x80133498` | `0x8e97f8`–`0x8ee4c4` | Candidate: load address static-only (see below). Single code island; the rest of the 49-sector range is data. |
| `town_low_bank.yaml` | `TOWN.BIN` `0x2ab800`–`0x2b5000` | `0x80016000`–`0x8001f800` | `0x2ab800`–`0x2b1000` (rough) | Candidate (AD-003.15.03): town-phase image of the `0x80016000` swap slot (aliases `dungeon_low_bank` per phase). Boot descriptor sector 1367 count 19 + control sweep 159 vs ≤19. Text boundary a first estimate; 59 glabels. |
| `ovmovie_head.yaml` | `OVMOVIE.BIN` `0x0`–`0x2000` | `0x80176800`–`0x80178800` | `0xac`–`0x19ac` | Candidate: PsyQ libpress MDEC diagnostic strings (`MDEC_rest:bad option(%d)`, `MDEC_in_sync`, `MDEC_out_sync`) followed by library code — likely SDK code, feeds the AD-009.04 identification pass. Load address is the documented OVMOVIE staging address, not runtime-confirmed for execution. |

Function counts in the regenerated output (spimdisasm `glabel`s — estimates
until walked by hand): SLUS 1,328; town core 1,819; dungeon core 863; dungeon
low 76; town facility 66; ovmovie head 29; main shared 26.

**Facility-bank load address (AD-009.02 AC#2).** Runtime confirmation of
`0x8011ac98` remains blocked — the accessible early-game anchor path (New
Game → naming → household intro) never visits the facility that owns this
bank; a future confirm should watch `0x8011ac98` for writes while entering
each town facility. The static case, however, is now much stronger than the
original density signal: all 148 `jal` instructions in the code island
resolve either into boot-EXE text (62 absolute targets in
`0x80033930`–`0x8006a81c`, 34 onto strict `addiu sp` prologues — e.g. the
island's first function calls `func_8006a144`) or within the bank itself
under base `0x8011ac98` (86 targets, 39 onto strict prologues), with zero
strays. A control sweep shifting the assumed base by ±`0x800` through
±`0x10000` collapses the on-prologue internal resolutions from 39 to 0 in
every case — only `0x8011ac98` works.

**TOWN sectors 41–46 dual view.** The runtime-confirmed copy at `0x80081f60`
is a staged view of code that is *linked* for the resident-core view: 156
window-internal `jal` targets resolve inside the window under the core-view
base (`0x80091f60` for that span), ~130 of them onto function prologues,
versus **zero** under the `0x80081f60` base. Local calls from the low copy
therefore target the core-addressed copy. `town_core_bank.yaml`'s single
core-view disassembly is the authoritative one; a function census
(AD-009.03) must not count the low window as a separate code range.

**Boundary-quality notes (AD-009.02 AC#3).**

- The `func_8001C9D0` mis-split (found during AD-008: it was a mis-split
  inside `func_8001C5E4`) is resolved in the regenerated full dungeon-low
  output: `0x8001c9d0` now renders as local label `.L8001C9D0` inside
  `func_8001C5E4`, jumped to from `0x8001ca70`.
- Data-in-text: SLUS text carries small `.word` clusters at
  `0x80064680`–`0x80064684`, `0x80069d78`–`0x80069e0c`, and
  `0x80069fb4`–`0x80069fc8` (jump tables near the text end); the OVMOVIE
  head likewise at `0x80177e38`–`0x80177e68`. The dungeon-core text span
  contains `jr ra`-free, `jal`-shaped blobs around file `0xc8800`–`0xca000`,
  `0xd1800`, `0xea800`, and `0xee000` that spimdisasm decoded as
  instructions — likely inline data or jump tables; function boundaries
  adjacent to those spans are suspect until walked by hand.
- All other function boundaries in the generated `.s` are spimdisasm
  estimates until hand-walked; splits verified during translation work
  (AD-002 slices) take precedence.

### Confirmed data-bearing destinations (not code)

Every other fixed TOWN/DUNGEON destination tested returned **zero** `jr ra`
hits across all sampled sub-ranges, despite some (`0x80020000`, `0x801c4640`,
`0x80175800`/`0x80176800`) showing an elevated `jal`-shaped byte pattern —
exactly the signature the calibration predicts for data, not code:

| Destination | Bundle | Sampled ranges | Likely role |
| --- | --- | --- | --- |
| `0x80020000` | `TOWN.BIN` | 7 of 9 static ranges (sectors 1904–5018), 0 `jr ra` across 51,712 words | Per-room/area data bank reused across many TOWN locations (same bundle, many contents) |
| `0x801bee40` | `TOWN.BIN` | 1 of ~19 static ranges, 0 `jr ra` / 4,096 words | Likely the same kind of reused data bank; not exhaustively sampled |
| `0x80175800` | `TOWN.BIN` | sectors 3726–3908+, 0 `jr ra` / 69,120 words (AD-003.15.03: the original sample evidently missed it — file `0x78B800`–`0x7A2000` inside this range carries the gym/bet minigame code, ~149 `jr ra`) | Large texture/level-art buffer **plus embedded tasklet code** (see density scan below) |
| `0x80077b3c`/`0x80077b60` | `TOWN.BIN` | full 256-sector (512 KB) swap loads, 22 `jr ra` / 131,072 words (0.017%, at the edge of sampling noise) | Bulk swap buffer shared with a raw `STR` movie file (`Q_GUY_M.STR`) — predominantly non-code media/resource staging |
| `0x80016000` | `DUNGEON.BIN` | sectors 4869–4872, 0 `jr ra` / 2,048 words | Same reused-data-bank pattern as `0x80020000` for *this* sector range; a different range (sectors 1350+) into the same base is code — see "DUNGEON.BIN low code bank" below |
| `0x801b9000` | `DUNGEON.BIN` | sectors 3780–3785, 0 `jr ra` / 3,072 words | Same pattern |
| `0x801c4640` | `DUNGEON.BIN` | all 8 static ranges (sectors 3716–3903), 0 `jr ra` across 32,768 words | Per-floor data bank, the DUNGEON counterpart of `0x80020000` |
| `0x80176800` | `DUNGEON.BIN` | sectors 2487–2618, 0 `jr ra` / 67,584 words | Movie/MDEC buffer — `OVMOVIE.BIN` loads its own first 133 sectors to this exact address, and the sizes match. The sampled DUNGEON sectors are data, but `OVMOVIE.BIN`'s own head (file `0x0`–`0x2000`) carries PsyQ libpress MDEC code — see "Splat disassembly coverage" |
| `0x80077b48` | `DUNGEON.BIN` | full 256-sector swap load, 0 `jr ra` / 131,072 words | Same bulk swap buffer as TOWN's `0x80077b3c` |

### DUNGEON.BIN low code bank (`0x80016000`, statically corroborated)

AD-002.20 mapped the dungeon-phase code window below the boot EXE:
`DUNGEON.BIN` file offset `0x2a3000` (relative sector 1350) loads at
`0x80016000`, giving `runtime = file_offset + 0x7fd73000` for the contiguous
window (bounded above by the boot EXE base `0x8002d000`, i.e. at most 46
sectors). Evidence:

- Searching all bundles for the exact `jal` encodings of the resident
  `rand`/`srand` stubs in the pattern AD-002.09 observed live at
  `0x80018a70` (`rand` at X and X+8, `srand` at X+0x60) yields exactly two
  hits, both in `DUNGEON.BIN`, both at the runtime-matching in-sector offset
  — the file carries two byte-identical 2 MiB copies of the bank (relative
  sectors 1350–2374 and 2621–3645).
- The candidate's prologue at file `0x2a5a70` references the documented
  floor-seed mirror `0x80013710`, matching the live routine.
- The disassembled combine at that spot reproduces all five
  `tests/fixtures/seeded-floor-generation.json` seeds byte-for-byte
  (`task c-lang:verify-floor-seed`).

The splat config for the window is
[`tools/splat/dungeon_low_bank.yaml`](../tools/splat/dungeon_low_bank.yaml);
the mapping stays `inferred-local` until a CD-read trace or PC transition
confirms the load event itself.

**Boundary correction (AD-009.10).** The window's very first bytes, file
`0x2a3000`-`0x2a307b` (vram `0x80016000`-`0x8001607b`), are not code despite
spimdisasm's initial estimate calling it the start of `func_80016000`. All
31 words there decode as `lb $at, <offset>($zero)` reading unmapped
addresses like `0xfffffd4fc` -- not something real PS1 code executes.
Read as raw values instead, every word is a valid VRAM pointer into this
same bank (`0x8001d4fc`-`0x8001e944`): two jump tables, which spimdisasm's
own heuristic auto-labels `jtbl_80016000`/`jtbl_80016034` once the config
declares the split. The real function starts at `0x8001607c` (so it is
`func_8001607c`, not `func_80016000`) and is exactly `0x15c` bytes --
`0x7c` (tables) + `0x15c` (function) reproduces spimdisasm's original
`0x1d8`-byte estimate with zero slack, and the next function's boundary is
undisturbed. Same failure mode as the AD-009.02 split at the bank's other
edge (`dungeon_low_bank.yaml`'s header comment), just the opposite end.

### Relocation uncertainty

Two distinct kinds of address reuse showed up, with different implications:

1. **Cross-bundle and phase-specific reuse (`0x80088760`).** AD-002.02 found
   MAIN and DUNGEON content here at different points. The new TOWN mapping
   places the resident core (sectors 22-163) at this base, while a different
   household-intro phase copied TOWN sector 53 to the same base. The earlier
   sectors 41-46 observation at `0x80081f60` is another simultaneous/staged
   view, not the resident core's base. A load address alone is therefore not
   sufficient to identify content; bundle offset and triggering phase must be
   recorded with it. Execution from the one-sector TOWN copy remains
   unconfirmed.
2. **Same-bundle reused data banks (`0x80020000`, `0x801c4640`, and likely
   `0x801bee40`).** Many different sector ranges from the *same* bundle target
   one address (9 TOWN ranges into `0x80020000`, 9 DUNGEON ranges into
   `0x801c4640`), but every sampled range is data, not code. This reads as a
   "current room" or "current floor" content bank swapped in place as the
   player moves — a much lower-uncertainty case than (1) since only one
   bundle ever owns the slot, but still not a fixed single-content address.

`0x8011ac98` and the movie/texture-style destinations (`0x80175800`,
`0x80176800`, `0x80077b3c`/`0x80077b48`) showed no evidence of reuse by a
different bundle in the checks performed, but that was not exhaustively
verified against every possible game state — treat them as single-owner
addresses with moderate, not absolute, confidence.

### TOWN.BIN density scan of unclassified sectors (AD-003.15.03)

The AD-009.02 method (`jr $ra` word-pattern density + `jal`-resolution
control sweep) was run systematically over *all* unclassified `TOWN.BIN`
sectors (8,247 sectors, 2 KB windows; calibration re-measured first: town-core
text 2.59% `jr ra`, facility island 1.34%, every sampled data region 0.00%).
Coverage verdict: **zero `jr $ra` below file `0xB000` and above `0x9F7000`**;
every unclassified hit lies in one band, file `0x2A0000`–`0x8E0000`, forming
34 candidate runs. Walk-based classification (rabbitizer recursive descent
from nop-preceded prologues; validated against the facility island, which
reproduces its known base) resolves the band as follows:

- **Town low bank, sector 1367 (19 sectors) → `0x80016000`** — a town-phase
  image of the same swap slot the dungeon low bank uses (see
  `tools/splat/town_low_bank.yaml`; control sweep 159 on-prologue internal
  resolutions vs ≤57 for any shifted base, and the boot descriptor table
  names sector 1367 count 19 → `0x80016000` independently). Carries the same
  `Assertion failed`/`OSETDT`/`cdhd_cnt` CD-library + object-set code family
  seen elsewhere in the band.
- **Town swap-slot image, sectors 4072–4075 (inside band run 0x7F4800)**: the
  descriptor `0x800812e0` loads these 4 sectors into the `0x80016000` swap
  slot. The surrounding code is the town **scene/overlay manager**: embedded
  strings `\vx\data\sn\SENGEI00.BIN`…`SENGEI10.BIN` (11 named scene-overlay
  files — none present in `extracted/`, which covers only TOWN/MAIN/DUNGEON,
  so they are separate disc files to extract in a follow-up), `ov_work.kind`,
  `sn_main.c`. Neighboring runs 0x832800–0x845000 (`flgtst.o shop.o sn_flg.o
  sn_main.o`, `tobjs.c`, `flgtst.c`) and 0x8CD000–0x8D7800 (references
  `\vx\data\town\st.bin`; sits just before the facility bank at sector 4549)
  belong to the same "sn" scene subsystem.
- **Facility minigame module, run 0x78B800–0x7A2000**: embedded debug strings
  `GYM TEST`, `TIMER=%d`, `SURVIVAL`, `BET 00000`, `GAME OVER`, `SCORE`,
  `RECORD 0000`, `P ANG=%d`. Its 226 walked `jal`s target boot-EXE text
  (170), town core (17) and the `0x80016000` bank (10) with **zero internal
  `jal`s** → a *relocated* tasklet (calls resident code, entered via pointer,
  no fixed link base). No descriptor names its mid-sector start (sector
  3863) — consistent with manager-driven relocation, not a fixed overlay
  load.
- **Library/tasklet modules** (the ~25 remaining runs, each carrying the
  `Assertion failed: file "%s", line %d` + `main.c`/`lshop.c`/`player.c` +
  `((u_long)p - (u_long)ost_w)/sizeof(OSETDT)` + `cdhd_cnt` header block):
  every walked `jal` lands in the fixed `0x80016000`–`0x8002D000` resident
  window or boot/town-core text, never at a consistent internal base →
  same relocation model. Two runs (0x7F4800, 0x832800) produced
  invalid-RAM (`0x8070xxxx`) walk targets and are partly misparsed data
  (data false positives from the density signal).
- **Gold-field verdict (AC#3/#4)**: word-level scan of *all* `TOWN.BIN`
  finds **zero** absolute `0x80012D58` references and zero
  `lui 0x8001`+`0x2D58` access pairs, including in every run above; the only
  `0x80012D5C` occurrence is in the 0x56900 pointer table (see AD-003.15.01).
  No town-side payout writer for the persistent gold lives in previously
  unclassified `TOWN.BIN` sectors. The gym/bet module's score strings confirm
  where betting *logic* runs but it touches no fixed gold field directly —
  consistent with the pointer-table/relocation model, not a new
  confirmed writer.

- **Script symbol table, file `0x80C400`–`0x82B900`** (data, low `jr` density,
  found by string scan rather than code density): a 0x24-stride debug-symbol
  table for a town **script/scene system** with assembler leftovers
  (`section .data`, `include snfg1.equ`, `MODULE`, `(F_far_mode_sameta)&$ff`).
  Entries name the four minigames and the money path directly:
  `sn_minigame_start_fg`, `F_minigame_tyu`, `F_act_bet`,
  `FNO_func_sn_casino`, `FNO_func_sn_casino_slot`, `FNO_start_gym_func`,
  `F_casino_build`/`F_gym_build`/`F_bowling_build`/`F_playland_build`,
  `F_build_ok_gym/lib/bow/sta/hos/sho`, `GOODS_SAVE_FLG_00`–`_49`,
  `S_ARG_MYMONEY`, `S_get_item_buy_money`, `S_get_item_sell_money`,
  `S_rand_sn`, `S_open_buy_dougu/buki/mamono` etc., plus per-scene blocks
  (`F_sbsNN_padMM`, `Ftt_*`). Interpretation: town facility/minigame
  *behavior* is script bytecode run by an interpreter (native side lives in
  the swap-slot/tasklet band above and the boot EXE); the four minigames are
  attributed at subsystem level to this script system — Casino/slot and Gym
  additionally have native-level evidence (`GYM TEST` module at
  `0x78B800`; `FNO_func_sn_casino*`), while Bowling and the Racing Circuit
  keep unresolved native cores (best bowling candidate: the `P ANG=%d` debug
  block at `0x796030` inside the same module). A facility-name list string
  at `0x66CECF` names Fountain, Casino, Gym, Arcade, Circuit, Theater.

Relocation-model consequence: the descriptor format itself (word 0
`sector_count<<23 | dest`, with **zero destination = loader allocates**,
"CD read subsystem") supplies the missing mechanism: `T1`/`T3` contain many
`dest=0` TOWN.BIN reads (e.g. sectors 4540–4548, 5025–5109, 1251–1366), so
allocation-loaded, relocated content is the *documented* load path, not
speculation. Most of the `TOWN.BIN` code band is therefore *not*
fixed-address overlay banks and is therefore outside what the
descriptor+splat pipeline can carve statically; carving them needs a runtime
capture (watch `0x80016000` writes / PC transitions) or relocation-table
recovery. The one firm new bank found is the town low bank at `0x80016000`.

**AD-003.15.05 correction.** Two load-bearing conclusions above are now
revised: the gym/bet run is *not* a relocated selfless tasklet (it is linked
at the KUSEG-alias base `0x80526400`, physical `0x80126400`, where all of its
internal `jal`s resolve on strict prologues — see the next section), and
`SENGEInn.BIN` are *not* separate disc files to extract (a full ISO listing
shows no such files; they are internal scene identifiers in the SN manager).
Which runs keep the relocated-tasklet reading is restated in the next
section.

### Town tasklet link bases and the KUSEG alias-window model (AD-003.15.05)

AD-003.15.05 supersedes three load-bearing assumptions of the density scan
above, and turns the Gym-candidate run into a fully disassemblable native
image.

**ISO enumeration (disc fact).** A full ISO 9660 walk of
`extracted/disc/azure-dreams01.iso` (2048-byte sectors, PVD at sector 16;
note the path table on this disc omits the per-record length byte — root LBA
22, `TOWN` directory LBA `0xC04`) lists exactly: `DUNGEON/DUNGEON.BIN`,
`MAIN/MAIN.BIN`, `OVMOVIE.BIN`, `SLUS_006.14`, `STR/` (11 `.STR` movies),
`STRT/` (3 `.STR`), `SYSTEM.CNF`, `TOWN/TOWN.BIN`. **There are no
`SENGEInn.BIN` files on the disc**, so the AD-003.15.03 expectation that
they were "separate disc files to extract in a follow-up" is closed: the
eleven `\vx035\data\sn\SENGEInn.BIN` strings are internal scene identifiers
embedded in the SN manager module, not file paths to disc extents.

**The alias-window model (why the walk saw "zero internal jal").** PS1 KUSEG
addresses wrap mod the 2 MB RAM: `0x80526BFC` fetches physical `0x126BFC`,
`0x8070200C` fetches physical `0x10200C`. The density-scan walk accepted only
file-linear bases, so images linked for alias windows looked
relocated/selfless. Two tasklet windows are now pinned by control sweeps that
test alias resolution (`target mod 0x200000 − candidate base` landing on
strict `addiu $sp,$sp` prologues, whole-file anchor enumeration):

- **Gym tasklet: file `0x78B800`–`0x7A2000` (sectors 3863–3907) ↔ `0x80526400`
  (physical `0x80126400`).** A prologue-consistency sweep over all of
  TOWN.BIN finds exactly one base aligning all 12 distinct absolute
  `0x8052xxxx` call targets (`0x80526BFC`, `6C90`, `6D34`, `6E4C`, `8998`,
  `9438`, `D62C`, `E4C0`, `E5C8`, `F960`, `FB08`, `FE94`) onto strict
  prologues: `0x80526400` (12/12; best shifted base 9/12). All 27 in-window `jal` call
  sites resolve on prologues. The base is pinned **absolutely, not merely
  relatively**: the image's own data tables hold absolute pointers to itself
  (`0x80526420`–`0x80526400` descending at file `0x7954A0`–`0x7954BC`;
  `0x80529624`/`6E4`/`75C` referenced from the header block at `0x78B838`).
  Splat pass at this base: `tools/splat/town_sn_gym_tasklet.yaml`, 67
  function labels from `func_805267E0`, reviewed clean. The carve report
  (`town.sn-gym-tasklet-candidate`) corroborates native game logic: 39 calls
  to `PsyQ_rand_external_candidate`, 7 to `PsyQ_LoadImage`, plus
  `RotTransPers`/`GetTPage`/`DrawSync` candidates. No static CD-read
  descriptor carries destination `0x126400` — the SN loader computes its
  destination at runtime — so the load remains static-candidate.
- **SN scene manager: file `0x7F8000`–`0x7F9400` (sectors 4064–4066 slice) ↔
  `0x8070200C` (physical `0x10200C`).** Same sweep, 19/19 internal call
  sites resolve. This is the `sn_main.c`/`ov_work`/`tobjs.c` module of
  AD-003.15.03: the eleven SENGEI filenames sit inline at `0x80702778`–
  `0x807028B3`, fronted by an 11-entry stride-8 pair table at `0x80702BB4`
  (constant word `0x00F02778` + filename pointer stepping `0x1C` through the
  blocks). `func_80702930` loads a command byte from per-object state,
  indexes an 8-byte-stride handler table at `0x80702BA8`, and registers the
  entry through a library vtable: `[0x807030B8]->0x64(6, table_entry, 0)`
  (assert/printf-family slots at `[0x807030B8]->0x68(file, line, …)` and
  `->0x74`). Object state arrays at `0x80701DC4`–`0x80701FB8` (32-byte
  stride, indexed via `sll 5`) sit below the mapped window — resident SN
  globals in the same physical page. Sibling density runs `0x7FF800`,
  `0x803000`, `0x832800` emit the same `0x8070xxxx` self-window (bases
  `0x80700530`/`0x80703C4C`/`0x80700000` from the same sweep), consistent
  with scene-manager variants sharing that resident physical page; they are
  not yet individually pinned.

**Interpreter-vs-naming-convention verdict.** Both halves of the question are
now witnessed, not assumed. (1) *Numeric table dispatch exists*:
`func_80702930` (above) is exactly the read-a-value-index-a-table pattern, at
manager level, instruction-cited in `tools/r2/overlays/town-sn-manager-candidate.r2`.
(2) *The minigame bodies themselves are native code, not bytecode*: the Gym
tasklet disassembles as a self-consistent native MIPS image at a real link
base and calls the PsyQ SDK directly (39× `rand`, 7× `LoadImage`) — there is
no interpreter loop inside it. The `FNO_*`/`F_*` sn-symbol-table entries are
debug identifiers for **function numbers**, not addresses: the 0x24-stride
records carry an ID and a name only (`FNO_start_gym_func` = 0xAF,
`FNO_func_sn_casino` = 3, `F_casino_build` = 0x12C6, `F_gym_build` = 0x12C7,
`F_playland_build` = 0x12C8, `F_bowling_build` = 0x12C9 — the four builds
consecutive). A full-file search for external u32 pointers into the
`0x80526400` window finds no clean export table, so the function-number →
native-address mapping (if one exists statically) is still unrecovered.

**Minigame attribution after this spike.** Gym: **attributed** — native
module `0x78B800`–`0x7A2000` ↔ `0x80526400` (this task; overlay
`town.sn-gym-tasklet-candidate`). Racing Circuit: **partially attributed** —
in-game HUD/debug strings `STEP=%d`, `TICKET`, `LAP1`–`LAP4`, `RECORD`,
`0.00`/`999.99` at file `0x8D30C4`–`0x8D3198` inside the `0x8CD000`–`0x8D7000`
module (which also names `\vx035\data\sn\mv05.bin`); that module's link base
is unresolved. Casino and Bowling Alley: **unresolved native cores** — the
Shift-JIS `カジノ` hits (`0x7F0075`, `0x852500`, …) and the `ピン` hits are
town *dialogue*, not game logic; the earlier `P ANG=%d`-as-bowling guess is
rejected (it lives inside the Gym module, beside `GYM TEST`). What remains
for a follow-up: pin the `0x8CD000` module's base, locate casino/bowling
game-logic modules (they exist — the four build function numbers do), and a
runtime capture of the SN manager's `dest`-computation path to confirm both
windows live.

## RNG and seeded floor generation

AD-002.09 confirmed the BIOS linear-congruential RNG, the dungeon transition's
seed handoff, the 64×64 tile grid, room/waypoint tables, and generated placement
regions through controlled runtime captures. The complete evidence boundary,
address table, private-state normalizer, and executable candidate invariants
are documented in
[`rng-and-floor-generation.md`](rng-and-floor-generation.md). Sanitized
captures live in
[`tests/fixtures/seeded-floor-generation.json`](../tests/fixtures/seeded-floor-generation.json);
the original states and floor bytes remain ignored.

## Investigation order

1. ~~Confirm the candidate CD reads at runtime~~ — done above for one MAIN,
   TOWN, and DUNGEON read each. Extend to tower/combat/monster-book/movie
   transitions and correlate remaining candidate-table rows.
2. ~~Determine overlay load addresses and analyze each code-bearing range at
   its correct virtual address~~ — reproducible MAIN/TOWN/DUNGEON views and
   focused entry/call-path annotations are now captured by AD-002.04. Extend
   the annotations function-by-function as their behavior is verified.
3. ~~Extract VAB/SEQ blocks using declared sizes and validate them with
   independent PlayStation audio tools~~ — done by AD-002.05: 23 combined VAB
   v7 banks and 2 SEQ v1/u32 sequences are inventoried and representative
   extracts independently parse in VGMTrans.
4. ~~Find GPU `LoadImage` call sites and trace their source buffers backward to
   document texture/CLUT layouts~~ — AD-002.06 verified the upload dispatcher,
   custom decompressor, CLUT math, five bounded MAIN containers, representative
   character/environment/UI renders, and their static CD descriptor coverage.
5. Trace gameplay tables from behavior: monsters, items, spells, growth curves,
   floor generation, AI decisions, and event flags.
6. Create black-box tests from emulator traces before rewriting each subsystem.

## Why not mass-decompile everything first?

A decompiler can emit C-like text for most detected functions, but stripped PS1
code loses names, types, structs, comments, macros, and source boundaries. Code
loaded as overlays also needs the correct runtime address before references make
sense. Broad output would be large and deceptively authoritative. Small,
behavior-driven slices produce annotations that can be tested and reused.

## No static UV/TPAGE frame table (AD-013.09, candidate)

**Question.** Can the per-animation-frame source rectangles (UV/TPAGE) for one
character be recovered from disc data, so a sprite *frame* (not just a
composite sheet) could be exported?

**Subject.** Koh — the `tools/image_assets.d/character.json` container
`town.c009d0800` (`TOWN.BIN:0x009d0800`, length `0x114f0`), chosen because it
is the lane's top-confidence identity: `visually-reviewed` for the
character-sprite classification, with the name itself **externally proposed**
by a match to the fan rip's labelled sprite rather than call-traced against a
disc symbol. His CD descriptor is the `SLUS_006.14` word pair at `0x80080c24`,
inside the verified town descriptor table beginning at `0x80080b9c`.

**What is static.** Koh's container at `TOWN.BIN:0x9d0800` is 17 type-1
texture records, 3 type-6 CLUT records and a type-0 terminator — 20 records
(320 bytes), then raw pixel data. Each texture record is the documented type-1
layout (`u16 tag, u16 header-length 16, u32 payload offset, u16 VRAM x, u16
VRAM y, u16 width in 4-byte words, u16 height`):

```text
 0 off=0x144  x=0x140 y=0x00 w=64 h=128      9 off=0x95d8  x=0x200 y=0x80 w=64 h=128
 1 off=0x10a4 x=0x180 y=0x00 w=64 h=128     10 off=0xa598  x=0x240 y=0x80 w=64 h=128
 2 off=0x2100 x=0x1c0 y=0x00 w=64 h=128     11 off=0xb4fc  x=0x280 y=0x80 w=64 h=128
 3 off=0x315c x=0x200 y=0x00 w=64 h=128     12 off=0xc3dc  x=0x2c0 y=0x00 w=64 h=128
 4 off=0x41c4 x=0x240 y=0x00 w=64 h=128     13 off=0xd454  x=0x300 y=0x00 w=64 h=128
 5 off=0x524c x=0x280 y=0x00 w=64 h=128     14 off=0xe498  x=0x2c0 y=0x80 w=64 h=128
 6 off=0x6374 x=0x140 y=0x80 w=64 h=128     15 off=0xf4fc  x=0x340 y=0x00 w=32 h=128
 7 off=0x73a0 x=0x180 y=0x80 w=64 h=128     16 off=0xfff8  x=0x340 y=0x80 w=32 h=128
 8 off=0x854c x=0x1c0 y=0x80 w=64 h=128
CLUTs 17-19: type 6, 2 banks each, clut_code 0x7000 / 0x7040 / 0x7080
```

Those 17 records **are** the placement map, and they are a *page/sheet*-level
map: 64-word (128-pixel) columns at `x = 0x140, 0x180, 0x1c0, 0x200, 0x240,
0x280, 0x2c0, 0x300, 0x340`, two rows (`y = 0x00, 0x80`), plus two half-width
(32-word) columns. It records where each compressed block lands in VRAM — not
which sub-rectangle inside a block any one animation frame reads. Frame
selection therefore needs a second structure; this section is about whether
that structure exists in the shipped data.

This is also what makes the negative informative rather than a null result: the
manifest evidence for this very container reads the 17 records as *"a run/attack
animation set"* for one figure, i.e. animation frames are what these pages
contain. A frame table is known to be needed, its subject is the single
best-identified character sheet in the lane, and it still is not on the disc.

**Method note.** Raw signature hunting against these files is worthless in
isolation: a 16-bit `DR_TPAGE` tag (`0x0001`) or a `0x1000` high half occurs
hundreds of thousands of times in 30 MB of compressed texture and executable
bytes. Every search below therefore pairs a signature with a *structural*
predicate — ordered primitive chaining, or same-stride record runs with
monotonic offsets — and the results are reported with the predicate attached.
Ungated counts are recorded only to quantify the noise floor.

**What was searched, and not found.** Across `TOWN.BIN`, `DUNGEON.BIN`,
`MAIN.BIN` and `SLUS_006.14`:

- **Ordered GPU draw sequences.** A `DR_TPAGE` word (`u16 tag 0x01`) followed
  by ≥2 consecutive 16-byte textured-quad headers (`GT_EXPRIM` bit set, GPU
  code `0x20–0x2F`) with all four vertices inside VRAM *and* a 4-byte-aligned
  TPAGE field: **zero hits in all four files**, at 4-byte stride. The noise
  floor for the ungated tag alone is 357 runs of ≥2 in `TOWN.BIN` and 510 in
  `DUNGEON.BIN` — every one is unrelated data whose halfwords happen to start
  `0x0001`; not one chains into a primitive. The game assembles its Ordering
  Table at runtime and ships no stored draw lists.
- **`DR_TPAGE` constant words in the executable.** The `(code<<16)|0x01` forms
  `0x00E10001`/`0x00E20001` and the bare word `0x0000E100` appear **zero**
  times in `SLUS_006.14` — its sprite primitives are not built from baked GPU
  command words. (Independent of the previous bullet, since this one is a
  whole-word match rather than a halfword match.)
- **Type-9 packed records.** Under the strict header predicate `tag == 9 &&
  header length == 16 && 0 < count < 512 && payload offset inside the file`:
  **2** hits in `TOWN.BIN`, **0** in `DUNGEON.BIN`, **0** in `MAIN.BIN`. Both
  are incidental, and neither is in Koh's container. Independently, AD-002.06
  established that type 9 is a runtime pointer-fixup chain over already-loaded
  RAM carrying no geometry (see *Texture and CLUT containers* above), so it is
  not a frame-table carrier even where real.
- **Interleaved UV / rect arrays.** Runs of ≥3 same-stride records (strides
  16…128) whose `s16` pair fields all fall in `x ∈ [0,512)`, `y ∈ [0,256)` and
  which hold ≥3 distinct `u` values per record — the distinct-`u` gate is what
  excludes the flat 2-D terrain heightmaps that a bare range test cannot
  distinguish from UV pairs. Prefixed by a texturing-primitive `code<<16`
  header: **zero** in all four files. Relaxed to any 4-byte-aligned word with
  high half `0x1000`: **zero** at ≥3 distinct `u`, **zero** at ≥2.
- **Region-scoped check on the subject.** Nothing structured sits inside or
  adjacent to Koh's container. Its record table ends at `0x9d0940` (4.5 % of
  the container's `0x114f0` bytes) and the very next byte is the first
  texture's compressed payload at `0x144` past the base — matching record 0's
  offset field — followed in order by the remaining 16 texture payloads and 3
  CLUT payloads. There is no gap in which a frame table could sit, and no
  per-frame descriptor adjacent to the geometry it would describe.

**Interpretation (candidate, not confirmed).** Per-frame source rectangles are
**computed at runtime, not stored**. The static container carries VRAM
destination and block size only; a per-frame draw additionally needs a frame
index and a page/base lookup, and no such table exists in any shipped file.
This is consistent with the verified upload path (`0x800672d8` `LoadImage`
wrapper, `0x80041344` record dispatcher) documented above: the game owns VRAM
placement math, and by the same argument owns per-frame sub-rect selection in
code.

**What this negative does *not* rule out.** It is a disc-data negative, so a
per-frame mapping living in code is exactly the remaining possibility. The
honest reading is that a frame table is *likely a code-resident constant table
or pure arithmetic* — frame index × a fixed cell size, given how regularly the
17 pages tile — rather than some undiscovered data blob: a genuine data table
would have to be either plainly decodable or plainly present, and it is
neither. A table in compressed or encrypted form would also be invisible to
these searches by construction. That is why this stays a candidate conclusion
rather than a confirmation, and why the disassembly route below (route 2) is
the only one that could close it — it was not reachable here.

**Consequence for asset delivery.** Sheet-level export is the ceiling reachable
from static data alone. Frame-level assets would need one of:

1. **Runtime VRAM capture** — the cheaper and decisive route. The game blits each block to a known VRAM coordinate; grabbing VRAM per animation frame through an emulator control interface yields exact frames without recovering any frame format. Cost: a capture rig plus per-character animation driving.
2. **Deeper disassembly** — recover the town-character draw routine and its
   frame-index → (page, x, y, w, h) mapping. `radare2`/`rasm2` are not
   installed in this environment (`command not found`), so this spike could
   not attempt it; that tool gap is the one thing that limited the search.

**Recommendation: no-go.** Route 1 needs a capture rig plus a way to drive one
named character through every animation in town, and still yields only the
frames that particular run happened to reach. Route 2 is a multi-hour
disassembly of an unidentified draw routine. Both are out of scope for a
timeboxed spike, and neither buys anything the remake needs yet: its renderer
can address sub-rects of an exported sheet directly, so standalone frame PNGs
are not a current requirement. No follow-on task is opened. If that changes,
take route 1 — and note the asymmetry the other way, that this spike's negative
is bounded exactly as stated above, so a future attempt should start from the
draw routine rather than re-running the disc scans.
