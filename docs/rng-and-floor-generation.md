# RNG and seeded floor-generation evidence

> Imported from the `azure-dreams-remake` repository (`git clone git@github.com:zookinheimer/azure-dreams-remake.git ~/git/azure-dreams-remake`; copied from `main` at `4890668`). Paths and IDs in this file that do not resolve in this repository (`ref/`, `tools/`, `AD-0xx` task IDs, and `docs/` files not copied here) refer to that repository.

This document records the AD-002.09 runtime evidence used by
[`seeded-floor-generation.json`](../tests/fixtures/seeded-floor-generation.json).
It describes the local NTSC-U executable and a pinned SwanStation 1.22.2
session. The addresses and function names are inferred research labels, not
original symbols.

All savestates, screenshots, RAM dumps, source tile triples, and decoded game
data remain under ignored local paths. The checked-in fixture contains only
hashes, addresses, controlled inputs, opaque numeric content descriptors, and
newly authored mechanical topology.

## RNG implementation

Live disassembly identifies the resident stubs at `0x80069ef8` and
`0x80069f08` as BIOS A0 calls `0x2f` (`rand`) and `0x30` (`srand`). The BIOS
stores their 32-bit state at `0xa0009010`, exposed by SwanStation at CHEEVOS
and main-RAM offset `0x00009010`.

The recurrence is:

```text
state = state * 0x41c64e6d + 0x00003039  (mod 2^32)
result = (state >> 16) & 0x7fff
```

This was independently checked in three ways:

1. the local BIOS instructions load the multiplier and increment above;
2. ten consecutive live state transitions matched the recurrence exactly;
3. controlled writes followed by live `rand` calls produced the predicted
   15-bit results.

The floor-transition routine observed at `0x80018a70` calls `rand` at
`0x80018b44` and `0x80018b4c`, combines the results into a 32-bit candidate,
mixes in the halfword at `0x80083164`, stores the generated floor seed at
`0x80081468` (and mirror `0x80013710`), then calls `srand` at `0x80018ba4`.
The fixture records both the explicitly controlled BIOS state immediately
before confirmation and the generated seed read after the new floor loads; it
does not pretend those two values are interchangeable.

Static disassembly of the routine (`DUNGEON.BIN` low code bank, file offset
`0x2a5a70` -- see `tools/splat/dungeon_low_bank.yaml` and
`~/git/azure-dreams-remake/docs/c-reference-implementation.md` "Slice 2") resolved the exact combine on
the fresh-floor path at `0x80018b44`-`0x80018ba8`:

```text
floor_seed = (rand() | (rand() << 16)) ^ u16[0x80083164]
```

The halfword at `0x80083164` is a 16-bit main-loop iteration counter in
boot-EXE bss, incremented once per pass at `0x8003ca70`-`0x8003ca80` inside
`game_main_loop` (`0x8003c9f8`) -- no overlay populates it.
`tools/verify_floor_seed.py` (`task c-lang:verify-floor-seed`) re-derives
the routine's rand-pair position and counter value from the fixture for all
five runs (draws 184/185 after the controlled write, counter
`0xe40d`/`0xe40e`, shifting by one together -- one rand consumer per frame)
and reproduces every recorded seed byte-for-byte.

## Runtime floor representation

The following regions were confirmed by live RAM inspection, local
disassembly, and independent parsing of private savestates:

| Runtime address | Shape | Observed role |
| --- | --- | --- |
| `0x80081468` | `u32, u16, u16` | Generated floor seed, floor number, active room count |
| `0x800ea000` | `64 * 64 * 6` bytes | Row-major tiles: `u16 appearance, i16 height, u16 status` |
| `0x800e2970` | `36 * 20` bytes | Room slots with bounds, elevation, waypoint count, and waypoint pointer |
| `0x800e3cd8` | `4 * 8` bytes | Elevator slots: encoded kind, cell, and height |
| `0x800e3548` / `0x800e36c8` | `64 * 4` / `64 * 12` bytes | Item descriptors and paired instances; instance bytes 0–1 are the cell |
| `0x800e3648` / `0x800e39c8` | `32 * 4` / `32 * 24` bytes | Trap descriptors and paired instances; instance bytes 6–7 are the cell |
| `0x8008347c` | `u16` | Initial monster count |
| `0x80082e80 + 0x24` | two bytes | Player cell |

The tile-clear routine walks exactly `0x1000` six-byte entries. Grid-indexing
code computes `(y << 6) + x` and multiplies by six. Room waypoints must be
followed through each room's pointer; they are not stored at a fixed
room-indexed stride.

Initial monster instances are dynamically allocated rather than retained in
the trap staging array. The capture parser finds the allocation records,
follows each record's parent pointer, and reads its cell at offset
`0x24`. The counter at `0x8008347c` selects the live prefix. Allocation slots
beyond that prefix retain structurally valid stale data, so the parser requires
at least the reported number of candidates and ignores later pool residue.

## Normalization boundary

The fixture deliberately does not reproduce the original six-byte tile
entries. Each of the 4,096 cells is mapped to one authored mechanical class:

- `s`: generated surface, identified by a negative observed tile height;
- `b`: generated non-surface boundary;
- `p`: the observed appearance-3 perimeter sentinel;
- `v`: the observed appearance-0 void sentinel.

Every row also stores a run-length encoding of its signed heights. This retains
complete normalized geometry while the SHA-256 of the private source grid
provides an exact audit key. The classification is an executable candidate for
AD-002.13, not a claim that these four labels are original engine enums or a
complete collision policy.

Room bounds/waypoints and all player, elevator, item, trap, and monster cells
are transcribed as numeric mechanics. Item and trap descriptor bytes remain
explicitly opaque until AD-002.10 assigns stable content IDs.

## Controlled capture protocol

Each run begins from the same private 2F elevator interaction anchor, with all
network input released and the emulator paused. The harness then:

1. advances one input-flush frame;
2. writes and reads back a distinct 32-bit BIOS RNG state at `0x00009010`;
3. confirms the elevator interaction with Cross;
4. advances 360 frames;
5. selects `No` at the early-save-specific `QUIT?` prompt and confirms it;
6. advances 480 frames, before any 3F player command;
7. reads the floor metadata and saves the private output state.

The early memory-card save is part of the precondition: it avoids replaying the
intro and causes the `QUIT?` branch during the transition. Exact held/released
frame counts are embedded in the checked-in fixture. Any capture-only change
used to make the elevator interaction reachable is made before the controlled
RNG write and is recorded in the anchor assumption.

All five outputs are Tower 3F and contain one active elevator:

| Controlled BIOS state | Generated floor seed | RNG after saved capture | Rooms | Items | Traps | Monsters | Normalized topology SHA-256 |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `0x00000000` | `0x2319e7da` | `0x9e7f3fe1` | 7 | 9 | 5 | 6 | `98b9d63b7db7cd886ed823c6bf47ecc2e072bacdca8c0461453db19a644b3977` |
| `0x12345678` | `0x68b0df9b` | `0x5968a962` | 6 | 9 | 3 | 9 | `7cb20171fce0e4983fd81018512adcef3e8997e1bfc050c41c7c329e1317665b` |
| `0x89abcdef` | `0x3ef3aeb9` | `0x012a953c` | 6 | 8 | 5 | 5 | `ed558f343f1acbd60bb2b831d450c9484829fff606ecbb54b8bc8d588d3d3d5e` |
| `0xcafebabe` | `0x3474823f` | `0x4011ed7a` | 7 | 8 | 4 | 6 | `967e22aee34204c4d74a22b47e31e31c1e2e11304fd96be5612a861103984d22` |
| `0xffffffff` | `0x52b8d54e` | `0xf7a024e5` | 5 | 12 | 4 | 7 | `cc472b6e6e996fdc52f2407f3eea3e017ef1e772703d8a8101f491a3617909bf` |

Regenerate the sanitized suite from ignored states with:

```bash
./tools/capture_floor_fixtures.py \
  --anchor-sha256 ANCHOR_SHA256 \
  --run RUN_ID_1 0xSEED_1 .tools/private/run-1.state \
  --run RUN_ID_2 0xSEED_2 .tools/private/run-2.state \
  --run RUN_ID_3 0xSEED_3 .tools/private/run-3.state \
  --run RUN_ID_4 0xSEED_4 .tools/private/run-4.state \
  --run RUN_ID_5 0xSEED_5 .tools/private/run-5.state \
  --output tests/fixtures/seeded-floor-generation.json
```

The parser never writes a source path into the fixture. It records only the
savestate hash needed to match a private capture later.

## Executable candidate invariants

The fixture tests intentionally assert only relationships observed across the
controlled run set:

- all 64 topology rows and all 64 height-RLE rows cover exactly 64 cells;
- room bounds are positive and remain inside the grid;
- every waypoint and placement cell remains inside the grid;
- player, elevator, trap, waypoint, and initial-monster cells land on normalized
  surface; item cells land on surface or generated boundary;
- active table lengths equal their independently observed counters;
- every captured floor has one active elevator;
- distinct controlled pre-confirmation states produce distinct generated floor
  seeds and distinct normalized topology hashes;
- every generated surface component is cardinally connected.

These are candidate generation fixtures, not proof of retry limits, draw counts
inside every placement loop, content rarity, or the final replay/save schema.
AD-002.13 owns that promotion step.

## AD-002.21 forced-flag reuse capture

The floor-transition routine at `0x80018a70` checks a flag halfword at
`0x80013714` (main-RAM offset `0x00013714`, adjacent to the seed mirror at
`0x00013710`) before doing any seed work. Two paths besides the fresh-floor
path documented above are gated by this halfword: bit `0x1` (seed reuse) and
bit `0x2` (seed-plus-delta). A setter for bit `0x1`/`0x4` is visible in-bank
at `func_800163F4` (`0x80016574`): `flags |= 0x5` when the byte at
`0x80082e6b >= 0x12`. Azure Dreams is a one-way roguelike (floors are never
re-entered in normal play); the reuse/delta paths exist for the
QUEST-marked-save-then-Continue reload, not for revisiting a floor.

Static disassembly alone cannot exercise this halfword without reaching that
reload flow, so it was captured with a **controlled forced-flag write**: the
direct analog of the controlled BIOS-RNG-state write above, but writing the
seed mirror and the flags halfword instead of the BIOS RNG state, immediately
before a real elevator transition. This makes the transition's own reuse-path
code run for real, rather than being reproduced from disassembly alone.

Reuse formula (bit `0x1`), confirmed live with two distinct injected seeds
(`0x11111111`, `0xdeadbeef`):

```text
floor_seed <- floor_seed_mirror   (unchanged; no rand() draw)
```

Both runs also showed the flags halfword reading back as `0x0000` after the
transition completed. **This corrects an earlier static-disassembly-only
note that the reuse path does not clear its own trigger bit** -- that
reading was an inference from `0x80018a70`/`0x80018b00` without runtime
confirmation. Treat "flags cleared after reuse" as the confirmed behavior;
whether the reuse branch itself clears it or later code in the same
transition does is not resolved by this capture, only the net RAM effect is.

Capture procedure (repeated per run, from a checkpoint one input away from
confirming the elevator's `QUIT?` prompt with `No`):

1. Pause.
2. Write a distinct 32-bit seed to the mirror (`0x00013710`).
3. Write `0x0001` to the flags halfword (`0x00013714`) -- forces reuse, all
   other bits clear.
4. Read back both writes to confirm they landed.
5. Unpause.
6. Confirm `No` at the `QUIT?` prompt -- this is what actually fires the
   floor-transition routine.
7. Wait for the transition animation to finish.
8. Read back the generated floor seed (`0x00081468`), the mirror, and the
   flags halfword; save the private output state.

Regenerate the sanitized suite from ignored states with:

```bash
./tools/capture_floor_fixtures.py \
  --capture-mode controlled-flag-write \
  --run RUN_ID_1 0xSEED_1 .tools/private/reuse-run-1.state \
  --run RUN_ID_2 0xSEED_2 .tools/private/reuse-run-2.state \
  --anchor-sha256 ANCHOR_SHA256 \
  --output tests/fixtures/seeded-floor-reuse.json
```

Bit `0x2` (seed-plus-delta) reuses this same capture technique with
`forced_flags = 0x0002`; see "AD-002.22 forced-flag delta capture" below.

## AD-002.22 forced-flag delta capture

Bit `0x2` of the same flags halfword gates the seed-plus-delta path, checked
*before* bit `0x1` by the floor-transition routine at `0x80018a70`. It was
captured with the identical controlled-forced-flag-write technique as
AD-002.21 above -- same anchor checkpoint (Tower 2F, one input away from
confirming the elevator's `QUIT?` prompt with `No`), same 8-step procedure,
`forced_flags = 0x0002` instead of `0x0001`. The private anchor state was
reused directly (copied into this task's own `.tools/ad-002.22/anchor/`
directory) rather than re-navigated from scratch, since AD-002.21 had
already reached it.

Delta formula (bit `0x2`), confirmed live with two distinct injected seeds
(`0x33333333`, `0xcafef00d`):

```text
secondary_state <- old_seed              // func_800A6D98(old_seed)
delta <- (secondary_state * 0x41c64e6d + 0x3039) >> 16 & 0x7fff   // func_800A6D30(), one LCG step
floor_seed <- old_seed + delta           // ADD, mod 2^32
```

i.e. `func_800A6D30`/`func_800A6D98` are the same BIOS LCG recurrence
(`RNG implementation` above), parameterized over a local state distinct
from the BIOS's resident global rather than being a genuinely separate
algorithm -- `func_800A6D98(seed)` seeds it, `func_800A6D30()` steps it once
and returns the 15-bit result. This resolved AD-007/AD-002.22's AC#1 blocker
without needing to extend `tools/splat/slus_006.14.yaml`'s segment
boundaries.

Both captured runs matched the formula above exactly (`0x33333333` ->
`0x3333a60b`, delta `0x72d8`; `0xcafef00d` -> `0xcaff02cb`, delta `0x12be`)
and both read back the flags halfword as `0x0000` after the transition,
extending AD-002.21's "flags cleared after transition" finding from bit
`0x1` to bit `0x2`.

Regenerate the sanitized suite from ignored states with:

```bash
./tools/capture_floor_fixtures.py \
  --capture-mode controlled-flag-write \
  --forced-flags 0x2 \
  --suite-id ad-002.22.seeded-floor-delta \
  --purpose "AD-002.22 controlled forced-flag capture of the floor-seed delta path" \
  --run RUN_ID_1 0xSEED_1 .tools/private/delta-run-1.state \
  --run RUN_ID_2 0xSEED_2 .tools/private/delta-run-2.state \
  --anchor-sha256 ANCHOR_SHA256 \
  --output tests/fixtures/seeded-floor-delta.json
```

**AC#2 (the bit-`0x2` setter) is resolved: the persistent setter is the
title-menu Continue handler in `MAIN.BIN` at `0x800251a4`, confirmed by a
live capture of the full Continue flow** (see "Bit-`0x2` setter taxonomy"
below). The dispatch-table trail that was exhausted first is retained here
as negative evidence -- it explains why byte-exact `jal` searches never
found the setter (it is reached through a stored callback pointer, not a
direct call). Static analysis traced the shared bit-`0x1` setter
`func_800163F4` to a 4-entry
function-pointer dispatch table (`D_8006D138`,
`analysis/local/slus_006.14/asm/data/C68.data.s`) reached via an indirect
`jalr` -- the reason AD-002.21's exhaustive `jal`-encoding byte search never
found a caller. All four entries have now been characterized, and none sets
bit `0x2`:

- `func_8001625C` -- CD-read save-loading, branches on shared dispatch byte
  `D_80082E6B == 5`; sets no flag bits under any input.
- `D_800479AC` -- an exhaustive scan of every load/store/`ori`/`andi`
  instruction word in this undifferentiated data blob found zero references
  to `0x80013714`; `$gp`-relative addressing was also ruled out (the target
  offset from `$gp` is far outside the +-0x8000 range).
- `func_800163F4` -- the confirmed bit-`0x1`/`0x4` setter (`flags |= 0x5`
  when `D_80082E6B >= 0x12`); does not touch bit `0x2` on any branch.
- `0x800BCFC4` -- resolved to `DUNGEON.BIN` file offset `0xD7864` (formula
  `file_offset = vram - 0x80088760 + 0xA3000`, derived from
  `dungeon_core_bank.yaml`'s own overlay mapping, per
  `docs/reverse-engineering.md`'s confirmed `dungeon.core` range
  `0x80088760`-`0x800e5f60`) and disassembled via a second window added to
  `tools/splat/dungeon_core_bank.yaml`. It is a CD-command dispatcher gated
  on `D_80082E6B == 0x11` and (on a further branch) the floor-number field at
  `0x8008146c == 0x28`, calling `func_80033BC0`/`func_80040AA0` and then
  `cd_command_enqueue`/`cd_wait_for_queue` -- structurally a sibling of the
  already-ruled-out `func_8001625C`, not the bit-`0x1` setter's pattern. Its
  full 0xB0-byte body contains no reference to `0x80013714`/`0x13710`
  (confirmed by grepping the disassembled instruction words); ruled out.

The earlier "outside all configured splat windows" / "needs dedicated
overlay-boundary research" framing was based on an incomplete check -- it
only tested the three *already-configured* splat windows, not the full
confirmed `dungeon.core` overlay range. Re-deriving the mapping from
`dungeon_core_bank.yaml`'s own formula (not `dungeon_low_bank`'s, which does
not apply this far into the overlay) resolved the address cleanly with no
boundary ambiguity.

With all four `D_8006D138` entries ruled out, the bit-`0x2` setter is not
reached through this table -- the table's presence only explains
`func_800163F4`'s indirect-call pattern (it happens to also set flags as a
side effect of its own gate condition), not a distinct bit-`0x2` caller.

### Bit-`0x2` setter taxonomy

A whole-binary scan of every executable and overlay for instructions whose
16-bit immediate is `0x3714` (filtered by opcode: `sh`, `lhu`, `ori`,
`andi`) enumerated every store to the flags halfword. The writers fall into
exactly two classes plus the already-known bit-`0x1` setter:

1. **The persistent setter -- `MAIN.BIN` title-menu Continue handler,
   vram `0x800251a4`** (file `0x2621a4`; `MAIN.BIN` low-bank mapping
   `vram = file_offset + 0x7fdc3000`, bank base file `0x24d000` <->
   `0x80010000`). The `sh` at vram `0x800251e4` writes
   `flags = 0x0003` (bits reuse+delta) when the menu-state struct's field
   `+0x44` is zero, or `flags = 0x0001` (reuse only) otherwise. The same
   handler then sets the game-state halfword at `0x80082e76 |= 0x2`
   ("resuming from save") and requests overlay mode 5 (when the halfword at
   `0x80010208` is nonzero) or 6 via `func_80040AA0`. The handler is never
   `jal`ed: it is installed as a state callback (`addiu v0, v0, 0x51a4;
   sw v0, -0x10(s0)` at vram `0x80025280`) and invoked through `jalr`,
   which is why AD-002.21's exhaustive `jal`-encoding search and the
   dispatch-table trail above both missed it.
2. **Transient save/restore brackets** that set bit `0x2` and put the old
   value back, and therefore never *arm* the delta path:
   - SLUS `func @0x80042560` (file `0x15d60`): reads the flags halfword
     into a saved register, `ori 0x2`, restores the original value in its
     epilogue. Per-familiar entity-restore helper; called from the
     `DUNGEON.BIN` core bank (vrams `0x80093984`, `0x80094d8c`,
     `0x80095c64`, `0x800a55d0`).
   - `DUNGEON.BIN` core-bank party-restore loop at vram `0x80094988` (file
     `0xaf228`): prologue saves the incoming bit-`0x2` state, sets the bit,
     runs a 20-slot familiar-restore loop, and the epilogue clears the bit
     only if it was clear on entry -- an externally-armed bit `0x2`
     survives the bracket. These brackets are what the attract-mode RAM
     watches saw as `0x0005 -> 0x0007 -> 0x0005` windows; they are
     restore-in-progress markers, not delta-path triggers.

Two corollaries close earlier loose ends. First, the attract-mode demo
scenes do **not** exercise the live delta path: each demo scene loads a
canned save blob from `DUNGEON.BIN` data (layout `mirror(4) | flags(2) =
0x0000 | index(2) | pad(4) | ptr 0x80013720`; five blobs found by scanning
for the observed demo seeds), and the seed relationships between scenes are
baked into the blob data at build time. Demos run the *reuse* path via
`func_800163F4` (`flags |= 0x5` when the dispatch byte is `>= 0x12`).
Second, the real memory-card save stores the flags field as `0x0000` (the
QUIT-save block in the live `.srm` holds `mirror = 0x0909f7c0, flags =
0x0000`), so Continue-time arming comes entirely from the handler's write,
not from deserialization.

### Live Continue-flow capture

The decisive confirmation is a live RAM watch (NCI `READ_CORE_RAM` polling
of `0x13710..0x13717`, the dispatch byte `0x82e6b`, and the game-state
halfword `0x82e76` at ~350 Hz) while driving the real title-screen Continue
flow (Continue -> memory-card slot 1) against the QUIT save described
above:

```text
t+0.000s  mirror=0x0909f7c0 flags=0x0000 dispatch=0x03  st76=0x0000  ; memcard blob deserialized, flags as stored
t+0.078s  mirror=0x0909f7c0 flags=0x0000 dispatch=0x03  st76=0x0002  ; handler: 0x82e76 |= 2
t+0.082s  mirror=0x0909f7c0 flags=0x0003 dispatch=0x03  st76=0x0002  ; handler: sh 0x0003 -> 0x13714
t+0.104s  mirror=0x0909f7c0 flags=0x0003 dispatch=0x05  st76=0x0002  ; overlay mode 5 requested (0x10208 != 0)
t+0.424s  mirror=0x0909f7c0 flags=0x0003 dispatch=0x11  st76=0x0002  ; DUNGEON overlay running
t+0.444s  mirror=0x0909f7c0 flags=0x0003 dispatch=0x11  st76=0x0000  ; resume bit consumed
t+0.449s  mirror=0x090a38fb flags=0x0000 dispatch=0x11  st76=0x0000  ; floor rebuilt: seed = old + delta
t+0.539s  mirror=0x090a38fb flags=0x0002 dispatch=0x11  st76=0x0000  ; transient party-restore bracket
t+0.636s  mirror=0x090a38fb flags=0x0000 dispatch=0x11  st76=0x0000  ; bracket closed
```

`0x090a38fb - 0x0909f7c0 = 0x413b`, exactly the delta the AC#1 formula
predicts from `old_seed = 0x0909f7c0` -- the natural Continue flow
reproduces the controlled-flag-write behavior bit for bit. Because the
floor-transition routine checks bit `0x2` before bit `0x1`, `flags =
0x0003` resolves to the delta path for the resume floor build.

**Player-facing trigger condition**: selecting **Continue** on the title
menu and loading a save. The handler arms `flags = 0x0003`, so resuming a
mid-dungeon QUIT save rebuilds the current floor with `new_seed = old_seed

- delta` -- deterministic across repeated reloads of the same save, but a
*different* layout from the floor the player quit on. This is the
anti-save-scum design the delta path exists for: save-quit-reload always
yields the same regenerated floor, and re-rolling by repeated reloading is
impossible. Still open (does not block AC#2): the exact player-facing
meaning of menu-struct field `+0x44` (nonzero selects the `flags = 0x0001`
reuse-only variant; written at vram `0x80025acc` from a resource-handle
call) and of the mode-select halfword `0x80010208`.

## AD-002.23 floor-state reset tail

Around its `srand()` call, `ad_floor_seed_generate()`'s three paths each run
a "reset tail" over a handful of fields adjacent to the seed mirror at
`0x00013710`: struct `+0x6`/`+0x8`/`+0xA` (`0x00013716`/`0x00013718`/
`0x0001371a`), the floor-number mirror at `0x8008146c` (copied from
`ad_floor_number` at `0x00010234`), and a 0x2000-byte clear at `0x00013720`.
Full per-path table and translation: `~/git/azure-dreams-remake/docs/c-reference-implementation.md`
"Slice 5".

The clear at `0x00013720` runs through `func_80069EC8`, a resident BIOS
A0-table trampoline for call `0x28` (`bzero(dst, len)`) -- confirmed via
Context7/psx-spx against the same BIOS A-function table that already backs
`rand_bios_stub`/`srand_bios_stub`. The reuse path (bit `0x1`) skips this
call entirely, which is directly observable at a plain post-transition
snapshot (no frame-precise pre-build capture needed): fresh and delta runs
read the region fully zero, reuse runs read a stale non-zero header carried
over from the prior floor's build.

The `+0x6`/`+0x8`/`+0xA`/floor-number-mirror fields are a documented
observability limit, not an unresolved question: `tests/fixtures/seeded-floor-reset.json`
re-parses the same nine local savestates already checked in for
AD-002.09/.21/.22 and every run reads the same values regardless of path,
because every capture already held those values (`0x0000`, and the target
floor number) before the transition ran. A real-hardware capture cannot
distinguish "this path wrote it" from "it was already that." The per-path
claims for these fields (which path zeroes/copies which) rest on static
disassembly (`analysis/local/dungeon_low_bank/asm/2A3000.s` lines
3030-3144), corroborated instead by sentinel-prefilled unit tests
(`ref/tests/test_floor_gen.c`) that pre-fill `g_ram` with non-zero values so
a skipped write is distinguishable from a zeroing one.

**Correction to the Slice 3 write-up above:** struct `+0x8` is not
"unchanged" across the reuse captures -- all three paths explicitly zero it;
every capture available at Slice 3 time already held `0x0000` there, which
read as unchanged only because the pre-existing value happened to match.
Struct `+0xC` (the next halfword, `0x0001371c`) genuinely is untouched by
the reset tail: it reads a stable `0x3720` across all nine local
savestates, the same 16-bit value as the region offset above -- noted, not
claimed as a confirmed pointer, since nothing in this slice's disassembly
reads or writes it.

## AD-002.24 floor-build pipeline map

This is a **locate-first spike** (no C translation; see
`~/git/azure-dreams-remake/docs/c-reference-implementation.md` "Extending this pipeline" step 1). It
traces, by static disassembly only, what `dungeon_floor_transition`
(`0x80018a70`) calls *after* the `srand()` covered by Slice 5/AD-002.23, up
to the routines that populate the runtime structures in "Runtime floor
representation" above. Evidence lives in
`analysis/local/dungeon_low_bank/asm/2A3000.s` (existing
`tools/splat/dungeon_low_bank.yaml` window) and
`analysis/local/dungeon_core_bank/asm/D2000.s` (a new third window added to
`tools/splat/dungeon_core_bank.yaml` for this spike, `0xD2000`-`0xD3000`,
vram `0x800B7760`+; regenerate with `./tools/run_splat.py
tools/splat/dungeon_core_bank.yaml`).

### Call chain out of the transition tail

Addresses below continue directly from Slice 5's reset tail
(`2A3000.s` lines 3030-3144):

1. `0x80018BB0` -- second `func_800A6D98(new_seed)` reseed of the secondary
   LCG state (distinct from the BIOS `srand()` two lines above it).
2. `0x80018BB8` -- `jal func_800A0E44`, called with no visible argument
   setup. Not yet disassembled in any local window; open question below.
3. `0x80018BC0`-`0x80018BD4` -- clears halfword `D_80082E76` and word
   `D_800E3D6C` (`0x800E3CD8 + 0x94`, inside the elevator-slot region), then
   calls `func_8001F32C()` and `func_8001E96C()`. Neither body is
   disassembled yet; call sites only.
4. `0x80018BE0`-`0x80018BFC` -- zeroes the halfword at offsets `0x18`,
   `0x10`, `0x08` of the elevator-slot array `D_800E3CD8` (3 of its 4
   entries, walked backward). Confirms elevator-slot reset is part of this
   tail, matching the `0x800e3cd8` region in "Runtime floor representation".
5. `0x80018C00`-`0x80018C14` -- clamps floor-number global `D_80010234` to a
   maximum of `0x63` (99).
6. `0x80018C18` -- `jal func_80018E80()` returns a count in `$s0`.
   - If `s0 == 0`: falls to a track/music-selection branch
     (`.L80018CE4`, `D_80012090` compare) unrelated to structure
     population -- not traced further.
   - Else: processes exactly the *last* entry (index `s0-1`) of a 5-byte
     descriptor table at `D_8001F62C` (via a pointer table at
     `D_8001F588` into CD-read descriptors). That entry drives:
     - `func_800B0544`, `execute_cd_read_descriptor` -- loads the floor's
       tileset/resource data from CD.
     - `func_80046E38` -- not yet disassembled.
     - `jal func_8001744C` -- **grid init**: zeroes all `0x1000` (4096)
       six-byte cells of the tile grid `D_800EA000` (matches the documented
       64x64x6-byte layout: appearance halfword, height halfword, status
       halfword). **Translated (AD-002.25, Slice 6):** all three fields are
       cleared per cell, not just two -- see
       `~/git/azure-dreams-remake/docs/c-reference-implementation.md` "Slice 6".
     - `jal func_800177A8` -- clears fields `+0xA`/`+0xE` (halfword) and
       `+0x10` (word) across all 36 room slots at `D_800E2970` (full
       per-slot reset, complementary to `func_80017560` below).
       **Translated (AD-002.26, Slice 7)** as `ad_floor_room_slot_reset` --
       see `~/git/azure-dreams-remake/docs/c-reference-implementation.md` "Slice 7".
     - `jal func_80019AF8` -- **the room-layout generator**, see next
       section.

### The room-layout generator: `func_80019AF8`

Called directly from the transition tail at `0x80018E14`, right after the
grid/room-slot resets above (`0x80019AF8`-`0x8001A710`, ~823 instruction
words):

- Heaviest RNG consumer found this spike: 18 direct calls to
  `func_800A6D30` (the secondary-LCG rand step already confirmed in Slice 4)
  and 6 to `func_800A6DA4` (same `C11A0.s` window, adjacent to
  `func_800A6D98`). **Resolved (AD-002.30, Slice 11):** `func_800A6DA4` is a
  bounded-rand wrapper over `func_800A6D30` (`ad_bounded_rand` in
  `ref/src/floor_gen.c`) -- confirmed while translating the trap placers
  reachable from this same generator's room-feature roll; the generator
  itself (`func_80019AF8`) remains untranslated.
- Calls `func_80017584` (`0x80019E68`) -- tests a candidate room rectangle
  against the grid's status bits; returns pass/fail. This is the
  room-placement collision test.
- Calls `func_80017668` (`0x80019EB0`) -- stamps a room ID/height into the
  grid cells across a rectangle. This is the room-placement stamp.
- Calls `func_800176EC` (`0x8001A6C0`) -- compacts the room-slot array
  (drops entries whose `+0xA` halfword is still zero, copies survivors
  down, clears trailing slots), then stores the surviving count to
  `D_8008146E` (a room-count mirror). **Translated (AD-002.26, Slice 7)** as
  `ad_floor_room_slot_compact` -- see `~/git/azure-dreams-remake/docs/c-reference-implementation.md`
  "Slice 7".
- Calls `func_80017530` (`0x8001A6C8`) -- clears the status halfword across
  the *whole* 64x64 grid (`func_80017480(0, 0, 0x40, 0x40, mask=0)`),
  presumably preparing the grid for a following stage (e.g. corridor
  carving) not yet located. **Translated (AD-002.25, Slice 6)** as
  `ad_floor_grid_status_clear`/`ad_floor_grid_status_and_rect` -- see
  `~/git/azure-dreams-remake/docs/c-reference-implementation.md` "Slice 6". The room-layout generator
  itself (`func_80019AF8`, this call's caller) remains untranslated.

Net picture: `func_80019AF8` places candidate rooms via the secondary RNG,
tests each with `func_80017584`, stamps accepted ones with `func_80017668`,
then finalizes with `func_800176EC` (room-list compaction) and
`func_80017530` (grid status clear for the next stage).

### Item and trap arrays: fixed-floor loader found (AD-002.29/Slice 10); trap placement resolved for the general case (AD-002.30/Slice 11)

AD-002.24 flagged `0x800A6E28`-`0x800A71FC` (`dungeon_core_bank.yaml`'s
`C11A0.s` window) as where `D_800E3548`/`D_800E36C8` (item
descriptors/instances) were "written." AD-002.29 read that whole range
(`func_800A6E10`, `func_800A6E8C`, `func_800A7030`, `func_800A70E4`,
`func_800A71F4`) and found it is **not** placement code at all -- it is
five read-side query/utility functions over the already-populated arrays
(count-at-cell, find-nearest, remove-at-cell, find-in-range-of-a-path,
count-active/find-free-slot). Only `func_800A7030` writes anything, and
only as part of removing an item (zeroing its descriptor word on pickup),
never assigning a new one.

The actual write is elsewhere: `func_80018464`
(`analysis/local/dungeon_low_bank/asm/2A3000.s` lines 2613-3025), called
directly by `dungeon_floor_transition` (line 3177, address `0x80018CA4`)
right after the grid-init and room-lifecycle-reset calls, but **only when
the current floor is listed in a fixed-floor table** (`D_8001F62C`,
gated at lines 3173-3176; the lookup index comes from `func_80018E80()`).
`func_80018464` issues a synchronous CD-ROM sector read, then decodes a
serialized blob into a room list, the item list (lines 2814-2859: 5 raw
bytes/entry -- cell X, cell Y, 3 descriptor bytes, one of which is
resolved through the undisassembled `func_800A7A38`), the trap list
(lines 2874-2927, AD-002.30/Slice 11's scope), a third `D_800E296C`-keyed
list (not analyzed), and finally an `image_backref_decompress` call onto
`D_800EA000` -- the same address as the 64x64 tile grid Slice 6
translated the init helpers for. See
`~/git/azure-dreams-remake/docs/c-reference-implementation.md` "Slice 10" for the full
carve-out writeup and `ref/include/ad_ram.h` for the named item-array
accessors this reading produced.

**None of this is RNG-driven** -- every field is copied verbatim from a
disc-authored blob for a specific, enumerable set of floors. The
mechanism (if any) that populates `D_800E3548`/`D_800E36C8` for the
general procedurally-generated tower floors -- where `func_80018E80()`
returns zero and control instead takes the `.L80018CE4` branch (a
floor-number/RNG music-or-room-type selection, unrelated to item
placement) -- remains unlocated.

- `D_800E3648`/`D_800E39C8` (trap descriptors/instances): the same
  `func_80018464` loader writes these too, at lines 2874-2927 (fixed-floor
  data only, same caveats as above). **Resolved for the general,
  procedurally-generated case (AD-002.30, Slice 11):** the low bank's
  `0x80017900`-`0x80019100` range hits (`2A3000.s` lines 1817-1820,
  2883-2978, 3423-3430, 7852) are driven by `func_8001CFB8` (single-trap
  RNG placer, translated) and `func_8001D0F4` (bulk RNG placer, carved
  out), both dispatched from `func_8001D4AC` -- itself called from
  `func_8001CE44`, called from `func_80019AF8` (the room-layout generator
  above). A third writer, a hardcoded floor-31 quest trap inside
  `func_80018E80`, writes one trap directly outside this dispatcher. See
  `~/git/azure-dreams-remake/docs/c-reference-implementation.md` "Slice 11".

### Monster placement (AC#2): `dungeon_rng_cluster_candidate` confirmed as a spawn primitive

`dungeon_rng_cluster_candidate` (`0x800B7D74`, `tools/r2/overlays.json`
`dungeon.core`) disassembles cleanly in the new `D2000.s` window as
`func_800B7D74`:

- Allocates a heap entity slot (`func_8003FC64`), registers an update
  callback (`func_800B7C14`) and a behavior-data pointer
  (`func_8004491C`) -- the same allocate+register shape
  `func_800B7B60` (below) uses for a *different* callback
  (`func_800B7774`), i.e. a generic spawnable-entity constructor pattern in
  this overlay.
- Stores the caller's `(a0, a1, a2)` triple into the new instance's
  position fields, then dispatches on `a3` (an archetype index, 0-4) via
  `jtbl_80089340`: **all five archetypes 0-4** pull a fixed per-type data
  table (`D_8006E5D4`/`D_8006E24C`/`D_8006E258`/`D_8006E51C`/`D_8006E57C`
  respectively -- corrected by AD-002.27/Slice 9's fresh disassembly read;
  archetype 0 does *not* skip the table lookup as this section previously
  said, it reads `D_8006E5D4` via `func_8003DB94` the same way archetypes 3
  and 4 do). Archetypes 1-4 additionally RNG-jitter a facing/stat field via
  `rand_bios_stub` plus `func_80064584`/`func_800644B8`
  (angle-relative-to-player helpers, reading player position at
  `D_80083178 + 0xB0`); the true no-table-lookup path is `a3 >= 5`, which
  `func_800B8024` never actually passes. Every path then unconditionally
  RNG-jitters three behavior-struct fields (offsets `0x10`/`0x14`/`0x16`)
  via three more `rand_bios_stub` calls; offset `0x1C` (and `0x1E`) are
  fixed-constant stores of `0x1000`, not RNG-jittered -- see
  `~/git/azure-dreams-remake/docs/c-reference-implementation.md` "Slice 9" for the exact per-archetype
  formulas and the full nine-call-site accounting.
- This matches "Runtime floor representation"'s note that monster instances
  are dynamically allocated rather than held in a fixed staging array.
- Called by `func_800B8024` (same window) exactly 5 times with the *same*
  `(a0, a1, a2)` triple: archetypes 1, 2, 3, 4, then a 10-iteration loop of
  archetype 0 -- a fixed "4 named + 10 generic" spawn group at one location,
  not a loop keyed to the `0x8008347c` "Initial monster count" global.
- `func_800B8024` is itself called once, by `func_800B7B60`, which does its
  own allocate+register (callback `func_800B7774`), copies a 3-field
  descriptor (offsets `0x2`/`0x6`/`0xA` of a pointer loaded from
  `*(a0 - 0x18)` -- corrected by AD-002.27/Slice 9; not directly from `a1`
  as this section previously said) into the new object, triggers the spawn
  group, and increments a counter at `D_80083460 + 0xA`.
- `func_800B7B60`'s own caller was not found in any of the four locally
  disassembled windows (`dungeon_low_bank`, `dungeon_core_bank` x3);
  AD-002.27/Slice 9 repeated this same bounded search against freshly
  regenerated copies of all four windows and confirmed the same absence.
  Per the AD-002.22 precedent for the bit-`0x2` flag setter, it is likely
  reached indirectly (a stored callback or dispatch table) rather than a
  direct `jal`, or it lives in an undisassembled part of the core overlay.

**AC#2 verdict:** CONFIRMED as a build-pipeline monster-spawn constructor,
not AI/behavior-policy code -- this also answers
`~/git/azure-dreams-remake/docs/monster-ai-familiars-and-raising.md`'s `AMB-AI-01` open question in
the negative for this address (it is the spawn primitive, not an AI
archetype policy). `tools/r2/overlays.json`'s entry is renamed from
`dungeon_rng_cluster_candidate` to `dungeon_monster_spawn` with updated
evidence, per `docs/reverse-engineering.md`'s confidence ladder: this is
`inferred-local` (identified from local static disassembly, no runtime
capture yet), one step above the prior `external-candidate`-flavored tag.
Whether the "4+10" spawn group is generic per-floor content or a scripted
room feature (e.g. a monster nest/lair) remains open until
`func_800B7B60`'s caller is found.

### Open questions

- `func_800A0E44`, `func_8001F32C`, `func_8001E96C`, `func_80046E38` --
  call sites confirmed, bodies not yet disassembled/read.
- Item placement -- structures are written (see above), but not yet traced
  back to a caller reachable from the transition tail or the room-layout
  generator.
- Trap placement's bulk placer `func_8001D0F4` -- caller chain and behavior
  fully traced/read (AD-002.30, Slice 11), but not translated: depends on
  undisassembled `func_8009A21C`, an unconfirmed `D_80073414+0x1B0`
  per-dungeon-type table, and an unconfirmed trap-type-roll modulus. See
  `~/git/azure-dreams-remake/docs/c-reference-implementation.md` "Slice 11".
- `func_800B7B60`'s caller -- unresolved (re-confirmed absent from all four
  disassembled windows by AD-002.27/Slice 9, carved out as a documented
  follow-up per that task's own escape-hatch AC); determines whether the
  monster spawn group is generic per-floor content or a scripted feature.
- `func_80064584`/`func_800644B8` (angle-relative-to-player trig-table
  lookups feeding the spawned instance's facing/velocity fields) -- a
  full fixed-point sin/cos implementation backed by multi-KB tables shared
  across the whole game, not spawn-specific; carved out of AD-002.27/Slice
  9 as a candidate for its own dedicated trig-primitives slice. See
  `~/git/azure-dreams-remake/docs/c-reference-implementation.md` "Slice 9".
- `D_8006E5D4`/`D_8006E24C`/`D_8006E258`/`D_8006E51C`/`D_8006E57C` -- the
  per-archetype monster data tables the spawn primitive reads. AD-002.27/
  Slice 9 named these offsets and confirmed their per-entry layout as read
  by `func_8003DB94` (8-byte stride, a byte at +0x0 and a word at +0x4);
  only entry index 0 is exercised by any call site found so far, so entries
  beyond index 0 remain unparsed.
- Corridor/connectivity carving -- **resolved (AD-002.31, Slice 12):** the
  candidate is `func_80019AF8`'s own corridor retry loop
  (`func_8001A710`/`func_8001A768`/`func_8001AC4C`, 2A3000.s lines
  4729-4958), not a separate hand-off through `func_80017530`. It is
  confirmed dead code in the retail build -- the attempts-remaining gate at
  line 4794 (`beqz $v1,.L8001A4F0`, address `8001A3D8`) never opens on any
  seed, so no corridor is ever carved and `ad_corridor_connected_tally` is
  provably always 0. See `~/git/azure-dreams-remake/docs/c-reference-implementation.md` "Slice 12".
- Near-total post-build grid rewrite (found during AD-002.25/Slice 6): a
  live-capture feasibility check re-parsed the three already checked-in
  AD-002.09 savestates with `tools/capture_floor_fixtures.py`'s grid parser
  and found 0 of 4096 cells retaining any grid-init-consistent state at the
  only reachable post-transition capture point. Whatever rewrites the grid
  between grid-init and that capture point goes well beyond narrow
  corridor/connectivity carving -- it looks closer to a near-total floor
  regeneration pass. No candidate function identified yet; this refines
  (does not resolve) the corridor-carving open question above and means no
  live capture, primary or auxiliary, can corroborate grid-init behavior
  directly -- see `~/git/azure-dreams-remake/docs/c-reference-implementation.md` "Slice 6".
- Room-slot compaction IS real-capture-corroborated (found during
  AD-002.26/Slice 7) -- a positive counterpoint to the grid-rewrite finding
  above. Unlike the tile grid, the room-slot array's post-transition state in
  all 6 checked-in AD-002.09 savestates satisfies `func_800176EC`'s
  post-compaction invariant (contiguous occupied prefix matching the
  room-count mirror, zeroed tail). The savestates also independently confirm
  that compaction copies each survivor's waypoint pointer (`+0x10`) verbatim
  rather than recomputing it for the new position -- occupied slots' pointers
  resolve to the waypoint-row formula for their pre-compaction call-time
  index, not their final array position. This is still not a byte-exact
  before/after oracle diff (same no-frame-boundary constraint as Slice 6), so
  it is checked separately by `tools/verify_floor_room_slot_invariant.py`
  rather than folded into the byte-exact fixture -- see
  `~/git/azure-dreams-remake/docs/c-reference-implementation.md` "Slice 7".

### Proposed decomposition into future oracle-gated sub-slices

Per `~/git/azure-dreams-remake/docs/c-reference-implementation.md`'s honest-scale note, one function
or tightly-coupled group at a time, each with its own runtime capture
before translation:

1. **Grid init** -- `func_8001744C`, `func_80017480`, `func_80017530`. No
   RNG; smallest, best first slice. **Done (AD-002.25, Slice 6)** -- see
   `~/git/azure-dreams-remake/docs/c-reference-implementation.md` "Slice 6".
2. **Room-slot lifecycle** -- `func_80017560`, `func_800177A8`,
   `func_800176EC`, `func_800177D8`. No RNG; mechanical
   reset/compaction/accessor helpers. **Done (AD-002.26, Slice 7)** -- see
   `~/git/azure-dreams-remake/docs/c-reference-implementation.md` "Slice 7".
3. **Room placement algorithm** -- `func_80019AF8`, `func_80017584`,
   `func_80017668`. The RNG-heavy core; read `func_800A6DA4` first.
   **Done (AD-002.28/AD-002.31, Slices 8 and 12)** -- the pure-RNG placement
   double-loop (`func_80019AF8` lines 4194-4606 only, plus
   `func_80017584`/`func_80017668` in full) is translated by Slice 8. The
   remaining stage -- the room-count branch, `func_80019A84`, and corridor
   generation via `func_8001A710`/`func_8001A768`/`func_8001ABC8` -- is
   translated by Slice 12 (AD-002.31), which also confirmed the corridor
   retry loop is dead code in the retail build. `func_8001AC4C`'s carve-
   success body (unreachable, Priority Low) is fully disassembled,
   documented, and translated to C by AD-002.32/AD-008 (Slice 13), against a
   synthetic fixture since no seed reaches this function. See
   `~/git/azure-dreams-remake/docs/c-reference-implementation.md` "Slice 8", "Slice 12", and
   "Slice 13".
4. **Monster spawn** -- `func_800B7D74` and its `func_800B8024` group
   orchestrator. **Done (AD-002.27, Slice 9)** -- see
   `~/git/azure-dreams-remake/docs/c-reference-implementation.md` "Slice 9". `func_800B7B60`'s caller
   remains unresolved (carved out per that task's own escape-hatch AC).
5. **Item placement** -- structures at `D_800E3548`/`D_800E36C8`; driving
   function not yet found.
6. **Trap placement** -- structures at `D_800E3648`/`D_800E39C8`. **Done,
   partial (AD-002.30, Slice 11)** -- the single-trap RNG placer
   `func_8001CFB8` is translated; the bulk RNG placer `func_8001D0F4` is
   carved out pending `func_8009A21C`'s disassembly. See
   `~/git/azure-dreams-remake/docs/c-reference-implementation.md` "Slice 11".

No sub-slice tasks are created by this spike; they are scoped from these
findings per the parent task's decision.

## AD-002.37 floor-40 climax / ending-trigger locate spike

This is a **locate-first spike** (no C translation; see
`~/git/azure-dreams-remake/docs/c-reference-implementation.md` "Extending this pipeline" step 1), in the
same shape as the AD-002.24 map above and AD-002.36's town-minigame spike in
`~/git/azure-dreams-remake/docs/town-progression-events-inventory-and-saves.md`. It answers one question
with disassembly, on the user's explicit direction to read the game's own code
rather than play to floor 40: **does the game contain a floor==40-triggered
epilogue/credits/ending path?** **Verdict: no such mechanism is reachable by
static analysis.** Every `floor_number == 0x28` comparison found on disk feeds
floor-*content* selection, not an ending/credits/FMV dispatch, and the one
genuinely endings-adjacent artifact (`F_end_ending`) is reached only through a
stored-callback table with no `jal` to follow. No new splat window was needed;
evidence is in `analysis/local/dungeon_low_bank/asm/2A3000.s`,
`analysis/local/slus_006.14/asm/`, and live radare2
(`.tools/radare2/usr/bin/r2`, needs
`LD_LIBRARY_PATH=.tools/radare2/usr/lib/x86_64-linux-gnu`) against
`extracted/files/*`. Source blobs were first confirmed byte-identical to their
splat configs' declared `sha1` (`SLUS_006.14` `e6bfbb95…`, `TOWN.BIN`
`b946a57a…`, `DUNGEON.BIN` `27f9fcc3…`, `MAIN.BIN` `69f63236…`, `OVMOVIE.BIN`
`4f6f2cb2…`) and `tools/r2/overlays.json`'s `sha256` pins.

### Correction to the starting premise: the 99-clamp was never the trigger, and the real floor-40 checks are content-selection, not ending logic

AD-002.24 step 5's clamp (`0x80018C00`-`0x80018C14`, `D_80010234` bounded to
`0x63`) is a generic safety bound, confirmed not a narrative threshold — that
is why this spike could not reuse it. The actual floor-40 comparisons live
elsewhere, and there are exactly **three** `floor_number == 0x28` equality
tests in the disassembled dungeon banks (grepping each `lh …, D_8008146C` load
for its successor immediate compare; `0x28` appears twice, `0x1F` twice, and
`0x2`/`0x7`/`0xC`/`0xF` once each):

1. **`0x8001788C`/`0x80017890` in `func_8001784C`** — `lh $v1, D_8008146C` /
   `addiu $v0, $zero, 0x28` / `beq $v1, $v0, .L80017A78`, and `.L80017A78` is
   the function's register-restore **epilogue**. On floor 40 the whole item-drop
   pass (the `D_800E3548`/`D_800E36C8` item arrays) is skipped. This matches the
   walkthrough's floor-40 "no items" note and is the *item-suppression* half of
   `loop.floor40-no-replay`, not an ending.
2. **`0x80018F58`/`0x80018F80`/`0x80018F84` in `func_80018E80`** — a `slti
   $a1, 0x28` range gate plus `bne $v1, 0x28` selecting a *fixed-floor layout*
   via `func_80033BC0`/`func_80019A74` and `func_80019684` (room stamping).
   `func_80033BC0` is a **feature-flag bit test**, not a CD/record read: it
   sign-extends its `a0` argument (`sll`/`sra 16`) and calls `func_80033B2C`,
   which indexes a bit table at `0x80010000 + (a0>>5)*4` and returns the bit at
   `a0 & 0x1F`. So the floor-40 branch tests feature-flag `0xA2` and, if unset,
   sets special-layout return value `$s0 = 7`; the floor-31 (`0x1F`) sibling at
   `0x80019004` tests flag `0x1389` and sets a `D_800E39C8` byte. Floor-content
   selection in both cases, not an ending.
3. **`0x8001F48C`/`0x8001F490` in `func_8001F450`** — `bne $v1, 0x28` picks
   between two string pointers (`D_80077E00` vs `D_80077DE8`) handed to the HUD
   text helper `func_8001F354`. `func_8001F450` has **zero** `jal` sites and is
   reached as a stored callback (`D_8006D080` function-pointer table, entry at
   `0x8006D0E4`) — a floor-40 label/announcement string swap, and its owner is
   not statically nameable (the same wall as AD-002.24's `func_800B7B60` and
   AD-002.36's `D_80100B70 + 0x50`).

### AC#1 candidate 1 — the step-6 CD-descriptor dispatch: RULED OUT as an ending trigger

The task asked whether floor 40 gets a distinct descriptor entry in the
per-floor CD-resource dispatch. It does not. The descriptor table
`D_8001F62C` (5-byte entries, consumed at `0x80018C34`-`0x80018C7C`) is a list
of `(tileset-id, fixed-floor-flag, cd-id, descriptor-index, ?)` tuples for
*specific authored floors*, and the `0x28` seen at `D_8001F62C`'s first byte is
that table's index/marker value (`0x0101012A` = entries `{0x2A,0x01,0x01,0x01}`),
**not** a floor-number comparison — floor 40 is not one of the special
fixed-floor descriptors here (those are handled by candidate-1's site 2 above,
which is layout selection). No descriptor entry branches to any
credits/epilogue/FMV routine. Ruled out.

### AC#1 candidate 2 — `slus_006.14` boot EXE for a completion-flag / FMV dispatch: RULED OUT

The boot EXE is a plausible home for persistent "game completed" state, so it
was swept directly. Results: (a) zero `0x1C80`-style `lui`/`addiu` immediate
forming `0x…1C800` address bases anywhere across `slus_006.14`/`MAIN`/`TOWN`/
`DUNGEON`/`OVMOVIE` (r2 `/ad` full-file disasm, `lui …, 0x1c8` grep count 0 in
every bundle) — so there is no `D_8001C800`-style "floor record table at
0x1C800-byte stride" idiom to follow; (b) zero ASCII `.STR` filename
references in any of the five code binaries (r2 `/ .STR` and `grep -aF ".STR"`,
0 hits each) — the movie files (`STAFROLL.STR` 77 MB, `Q_GUY_M.STR`,
`KONAMI.STR`, `LOP1/2_WS.STR`, `TOP_WS.STR`, `MERGE.STR`) are ISO-9660
*directory entries only* (found at one packed directory-record block at ISO
offset ~53,025,000), reached by sector number from the descriptor tables, never
by name from code; (c) zero ending/credits/staff ASCII strings in
`slus_006.14`/`MAIN.BIN` (r2 `/ STAFROLL`, `/ ending`, `/ staff`, `/ credit` all
0 hits). The only floor-40-relevant code in the boot EXE is
`func_8004A918` (`0x8004A918`, called once at `0x80016468` during floor-state
init): a `memset`/bzero over a `0x50`-byte record at `0x80013564` — a **reward
record clear**, structurally the floor-clear reward-item bookkeeping, not a
credits routine. No completion-flag write and no FMV dispatch found.

### AC#1 candidate 3 — `ovmovie_head` / OVMOVIE.BIN: RULED OUT

`ref/src/ovmovie_head.c`/`ref/include/ovmovie_head.h` are a one-function stub
(`ad_ovmovie_head_halfword_get`, a 0xC-byte `lhu` leaf getter over
`func_80177838`). The bank's head island (per `tools/splat/ovmovie_head.yaml`
and `docs/reverse-engineering.md` "Splat disassembly coverage") is PsyQ
**libpress MDEC** library code — the diagnostic strings `MDEC_rest:bad
option(%d)`, `MDEC_in_sync`, `MDEC_out_sync` — and `0x80176800` is a
documented *staging* address (`docs/reverse-engineering.md`: OVMOVIE.BIN loads
its first 133 sectors to `0x80176800`, matching the DUNGEON `0x80176800` buffer
reuse), not a runtime-confirmed code address. OVMOVIE.BIN is the movie/MDEC
data buffer; no floor-40-adjacent call site reaches this head code, and there is
no credits-specific entry point. Ruled out.

### What IS endings-adjacent: the `F_end_ending` script-name entries, and why they stay candidate

The one positive signal this spike found: `TOWN.BIN` carries a narrative-script
name table (a `{u32 id; char name[32]; …}` record array starting at file
`0x80c000`, 36-byte records, ids ascending) whose entries include
`F_end_ending` (id `0xa1`, file `0x80d6c8`) and `F_end_ending_step0` (id
`0xa2`, file `0x80d6ec`) — confirmed unique to `TOWN.BIN` across all five code
binaries (`grep -aF "F_end_ending"` → TOWN=1, others=0; r2 `/ F_end` → 2 hits,
both here). So the game *does* ship named ending-script hooks. But the table is
a **name registry consumed by an interpreter**, and every plausible consumer
(`func_8001F450` and its `D_8006D080` callback-table siblings) is reached only
through a stored function pointer, so there is no `jal` linking "floor 40 boss
defeated" to "dispatch `F_end_ending`". Establishing that link needs the
callback interpreter, not more `jal` tracing.

### AC#2 outcome and honest limits

`AMB-STORY-ENDING-01` in `~/git/azure-dreams-remake/docs/story-beats-and-cutscene-sequencing.md` is
updated from **unresolved** to **partially resolved**: no floor==40-triggered
epilogue/credits/ending *mechanism* is reachable by static analysis, with the
three candidates and the negative sweeps above recorded as exactly what was
checked. Licensed by this evidence: the three floor-40 sites are content-
selection (item-drop / layout / HUD-string), not ending logic; the 99-clamp was
never a trigger; there is no ASCII `.STR` dispatch or completion-flag write in
the boot EXE; `F_end_ending`/`F_end_ending_step0` exist in `TOWN.BIN`.
**Not licensed:** any claim that the game has *no* ending — `F_end_ending`
shows ending content exists as scripts; that its trigger is or is not floor-40
boss defeat; the meaning of `F_end_ending`'s content; or a confirmed-runtime
identity for any of the three floor-40 sites (all stay `candidate`-tier per
`docs/reverse-engineering.md`'s taxonomy — the disassembly is unambiguous about
what each branch *skips/selects*, but their owning callback is unattributed).

### Proposed follow-up slice (proposed, NOT created)

**Resolve the `D_8006D080` stored-callback interpreter to settle whether
`F_end_ending` fires on floor-40 boss defeat.** Scope: (1) find the dispatcher
that walks the `D_8006D080` function-pointer table (the boot-EXE loop that
`jalr`s into entries like `func_8001F450`); (2) locate the code that reads a
`F_`-prefixed name from the `TOWN.BIN` `0x80c000` table and invokes it, and the
game-state predicate that gates `F_end_ending`; (3) confirm whether that
predicate is "floor 40 cleared". This is the same next-step shape AD-002.36
recommended (follow the callback owner, not the `jal` graph) and the only
statically-pursuable path to a positive answer. A single floor-40 boss-defeat
emulator capture of the frame sequence that follows remains the fallback if
the interpreter proves as opaque as `D_80100B70 + 0x50` was for AD-002.36. No
sub-slice tasks are created by this spike.

## External-source boundary

Public Azure Dreams projects were used only as search leads. The forestbelton
repository snapshot has no license and contributed no copied code. The
ProGrammar de-randomizer is MPL-2.0 but changes the game's randomization path;
its behavior is not treated as vanilla evidence. Every address, structure, and
fixture assertion above was independently checked against the local NTSC-U
runtime or private savestates.
