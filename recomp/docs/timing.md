# Timing in the Azure Dreams runtime

Azure Dreams (SLUS-00614, NTSC-U, `game.toml`) timing facts that were measured on this build, collected from the backlog tasks and docs that produced them. As of 2026-10-20. Every number names its source. Anything not measured here is listed under [Not measured](#not-measured) instead of being inferred.

The framework's design document, `psxrecomp/docs/internal/FAITHFUL_TIMING_PLAN.md`, is mostly written around Tomba 2 (SCUS-94454). Its Stage-2 cycle figures (native 46 then 56 cycles per iteration against Beetle's 91 at `0x80017FC4`) come from a Tomba 2 anchor that does not exist in this build, were never reproduced here, and must not be quoted as Azure Dreams numbers (TASK-016). Read that plan for the design (one shared per-instruction cost function, segmented charges, on-demand timers), and this file for what holds on this game.

## Method rules

- The oracle is psx-beetle (stock Beetle PSX, mednafen). Compare native against it on deltas over identical code regions, not on absolute cycle counts. Absolute counts through boot are offset by CD load-model and overlay-load differences, so they are not comparable (TASK-016). `psxrecomp/docs/CYC_WATCH_REGION.md` documents the two-anchor region mode (`tools/cycle_compare.py <A> --end <B>`, `max_cycles` bound) that makes this comparison.
- For long windows, anchor each side at its own first SIO0 event, then compare device-event drift over a common span. A cycle-0-aligned diff of the BIOS boot is not meaningful because the two BIOS runs take different-length boot paths (TASK-006, session 4).
- Native and Beetle disagree on the SCPH-1001 CD controller version (native 94/09/19/C0, Beetle hardcodes 97/01/10/C2). That divergence is recorded in `tools/devtrace_diff.py` as `KNOWN_DIVERGENCES`, because native is the more faithful side. Frame-period and seek-latency gaps were not added there, because native was the less faithful side (TASK-006, TASK-011, TASK-012).

## Time base

| Quantity | Value | Source |
| --- | --- | --- |
| CPU clock | 33,868,800 Hz | `psx_video_timing.h` |
| NTSC vertical rate | 59.826 Hz non-interlaced, 263 lines | psx-spx GPU Timings, via TASK-012 |
| Frame period | 566,122 cycles | TASK-012, `runtime/include/psx_video_timing.h` |
| HBlank period | 2152 cycles (remainder 146 cycles per frame, under one cycle per line) | TASK-012 |

The frame period was hardcoded to a round 60.000 Hz (564,480 cycles) until TASK-012. That made native 1,641 cycles (0.29 percent) fast on every frame, and the vblank gap against Beetle grew without bound: +7,484,337 cycles over about 4,565 frames, which the constant accounts for in full (1,641 x 4,565 = 7,491,165).

psx-spx's "3413 cycles per line" is rounded: 53.693175 MHz / (3413 x 263) gives 59.817 Hz, not 59.826 Hz, and 59.826 Hz implies 3412.5 (TASK-012). The rate is known to three decimals, so the derived period is good to about plus or minus 5 cycles. Beetle's own header comment gives about 16714.85 us per frame (566,121 cycles).

After TASK-012, against stock Beetle over 2,584,331,764 post-anchor cycles, vblank max drift is 21,029 cycles and bounded (+266 at frame 0, -15,951 at the last frame), down from +7,484,337. Timer 2 max drift fell from 75,670 to 48,494. The remaining mean gap is fractional, about 0.7 cycle per frame (native uses 566,122 whole, Beetle about 566,121.3). Native vblank gaps are 566,122 in 2,980 of 4,563 frames; the rest range from 565,163 to 569,030 and the cause was not examined.

`PAL` constants exist in the same header and are not relevant to this NTSC-U disc. They were not checked against an oracle and the task notes disagree on the PAL period (680,596 versus 680,629), so do not rely on them.

## CPU cycle cost

The cost components are mult/div latency, GTE per-command cost, instruction-fetch (I-cache) timing and memory wait-states. They are recorded in the framework plan's log as implemented and validated exact against Beetle on the cycle test ROM (`psxrecomp/tools/cycle_testrom`). That ROM comparison was not re-run for this project: the owner declined the Beetle relaunch, and TASK-016 closed on the existing evidence (TASK-016).

The in-game check that was done is a live region sweep (TASK-016, `psxrecomp/docs/CYC_WATCH_REGION.md`): twelve function-entry to next-block-leader regions in the Azure Dreams title/intro loop, native `PSX_BIOS_HLE=0` against stock Beetle, `max_cycles` 5000, 32 passes per port.

| A -> B | native | Beetle |
| --- | --- | --- |
| 80063828 -> 80063858 | 57 x32 | 57 x32 |
| 8006388C -> 800638A0 | 22 x32 | 22 x31, 15 x1 |
| 800566C4 -> 800566D8 | 16 x30, 24 x2 | 16 x30, 24 x2 |
| 80068544 -> 80068558 | 12 x32 | 12 x32 |
| 80056664 -> 80056694 | 19 x30, 42 x2 | 19 x30, 42 x2 |
| 8006A564 -> 8006A59C | 60 x32 | 60 x32 |
| 80068228 -> 80068244 | 27 x32 | 27 x32 |
| 800679A8 -> 800679C8 | 33 x32 | 33 x32 |
| 800613D0 -> 8006141C | 50 x14, 68 x8, 82 x10 | 82 x13, 50 x4 (17 passes) |
| 80061B74 -> 80061B80 | 3 x32 | 3 x17 (17 passes) |
| 80069878 -> 80069884 | 2 x32 | 9 x23, 2 x9 |
| 80069158 -> 80069168 | 4 x30, 11 x2 | 11 x18, 1 x14 |

Ten regions give identical value sets on both ports. The last two differ only because each port took different branch arms in its window, so they are inconclusive, not gaps. No native-versus-Beetle gap was found. Mult/div and GTE were not exercised in-game: the candidates `0x800477F4`, `0x8004C010` and `0x80068B84` (mult/div) and `0x8004C730` (GTE) had no hits in the windows tried or no second block leader. Those components rest on the test-ROM log. Exercising them needs combat or dungeon states, which depend on TASK-018 anchors and TASK-026.

## CD-ROM timing

Seek latency was distance-independent until TASK-011 (a flat 0x800 cycles within 16 sectors, otherwise a flat 1,806,336 cycles). It now follows head travel and drive state in `runtime/src/cdrom_seek.h` (Beetle `CalcSeekTime` without the random term):

- Travel is 1 s per 324,000 sectors with a 20,000-cycle floor.
- A stroke of 2,250 sectors or more adds 300 ms.
- Restarting from the paused state adds 1,237,952 cycles at 2x (twice that at 1x). A stopped drive adds 1 s of spin-up.
- SeekL is seek plus one sector period, SeekP is seek only, and the implicit seek of ReadN/ReadS is charged the same seek.
- The first INT1 after ReadN/ReadS arrives after seek plus three sector periods, because the two-slot sector pipe releases a sector only when the third arrives.
- Pause, ReadTOC and Init set a drive-paused flag; Seek, Read and Stop clear it; Init puts the head at 00:02:00.

The constants come from Beetle only; psx-spx has no seek-time numbers (TASK-011). Measured on this game (SCPH-1001, native `PSX_BIOS_HLE=0`, first SIO0 to first channel-2 DMA), the Beetle-minus-native offset went from 51,139,382 cycles to 2,711,466. The worst single case before the change was a SeekL across 87,255 sectors (LBA 413 to 87,535), charged 1,806,336 cycles natively against 19,507,488 on Beetle. All nine ReadN first-INT1 latencies now match Beetle within 19.5k cycles.

Residual 2.71M: a 318k step at the first INT3 group, a 1.15M step at a DMA event, a 248k step at a later INT3, about 112k for the omitted random term and the rest under 50k per step. The causes of the three large steps were not determined. Not modelled: the Pause `CurSector` rewind, per-command fixed latencies other than seek, and the CDDA Play seek (TASK-011). Savestates made before TASK-011 read the old far-seek flag as the paused flag.

The model also moved native's first-SIO0 anchor from 421,670,333 to 432,959,861 cycles (Beetle: 265,572,476), because BIOS-boot CD timing changed too (TASK-011). Before it landed, dma, sio0 and cdrom drift in the long window grew with every further far seek (TASK-006).

## Boot and scene frame timeline

These are boot-frame counts from headless cold boots on macOS (SCPH-1001, `scripts/anchors.py`, TASK-018 sessions 7 and 8). Headless runs about 350 frames per second, so waits must be counted in frames.

| Event | Boot frame |
| --- | --- |
| Konami logo ends (a CROSS before this does nothing) | about 1600 |
| Intro cutscene starts | about 1650 |
| First scripted CROSS (`TITLE_SKIP_FRAME`) | 2000 |
| Title logo | about 2360 |
| Menu fully drawn | about 2600 |
| Continue: slot picker, black until | about 130 frames after Continue |
| Continue: save list ("Please wait" card read) | about 120 frames after the slot confirm |
| Tower 2F up and placed | about 4170 |

New Game (relative to the first CROSS, `new_game_route()`): the menu is drawn about 600 frames later, NOW LOADING lasts about 470 frames, then the angel scene opens. Control returns in the opening house about 13,100 frames after the first CROSS (room `0x17`), and the route keeps pressing for a further 1,500 frames as margin. Source: `docs/development.md` (TASK-018 anchor sections).

Notes that matter when driving this timing:

- Use `input_route_*` with `at_frame` for any scripted input. `press()` holds for wall-clock seconds, so the guest frame it lands on varies. Frame-pinned routes are cold-boot deterministic; wall-clock ones are not (`docs/development.md`).
- Readiness polling is wall-clock, so the saved frame differs slightly between boots (the "The Monster Tower 2F" banner is at a different point in its animation). Compare state words, not screenshot bytes.
- Room-ready flags (`0x80082E6B` = `0x11`, `0x8008333C` nonzero) go ready before the hero is placed. `settle_guard` passes trivially on a stable all-zero position mirror, so also wait for a nonzero `0x80083218`. Savestate loads must wait on the `generation` counter from `savestate_status`, not `last_ok`.
- Under SCPH-1001 with `PSX_BIOS_HLE=0` (the `task run` default) the intro cinematic plays for minutes before the title, and one Start press (`buttons=0xFFF7`, `frames=10`) skips it (TASK-006). As of TASK-006 session 2 the runtime's own default was `bios_hle=on`, which skips the BIOS shell, so BIOS-boot timing is only comparable with `PSX_BIOS_HLE=0`.
- A Continue rewrites the memory card (bytes `0x2200`, `0x2204`, `0x2208`), so a second Continue from the same card lands in the opening house. Copy the fixture fresh for every boot.

## Interpreter fallback and timing

The interpreter and the static recompiled path are meant to be timing-equivalent, so the share of play that falls back to the interpreter bounds how much of the cycle comparison above covers real play. Figures recorded so far, none of them broken down by PC range or anchor yet (TASK-019 is the task that does that):

- Town play (new game, house and street, frame 272,599): `dispatch_interp_fallback` 218.5M against `static_hits` 61.7M, and `static_address_misses` 545M, mostly outside the four named AOT image ranges (TASK-010).
- Intro FMV: the OVMOVIE head (`0x80176800`, code region `0x0-0x19AC`, PsyQ libpress MDEC) runs 425,074,594 interpreted instructions across 4,772,636 dispatches, hottest at `0x80176F58` (function `0x80176F2C`). It has no entry in `aot/overlays.json` (TASK-007).

## Not measured

- Per-anchor interpreter share and fallback ranges (TASK-019). No numbers exist for tower 2F, street or the intro FMV beyond the two figures above.
- Anything past tower 2F: mid-tower, first boss, Gym-built town. The anchors do not exist yet (TASK-018, TASK-040).
- Mult/div and GTE cost in live play (see CPU cycle cost).
- Long-run frame pacing and drift over hours (TASK-026).
- The street anchor is staged by a warp, so story and party state, and therefore the timing of anything driven by them, may differ from natural play (TASK-018 AC#4 is open).
- The long-window comparison out to the title screen against the current build, since TASK-011 and TASK-012 landed. The numbers in this file come from the windows named above.
- The `overlay_toolchain/include` copies of `psx_video_timing.h` and `interrupts.h` still hold the old constants and need the project's release sync (TASK-012).
