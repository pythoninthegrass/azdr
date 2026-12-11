# adsnd — original music rendered from the disc

The Azure Dreams (PS1) soundtrack does not exist as audio on the CD. Each song is a Konami **KDT** sequence (container `KCET → TSDB → KDT2 → "KDT "`), played in real time by the game's sound driver on the SPU, with the instruments of a Sony **VAB** bank. The disc tracks in `STR/` are only voices and jingles.

`adsnd.c` reimplements the driver from the decomp (`azure-dreams-decomp/src/engine/audio/sequence`) and an SPU (ADPCM with loop flags, hardware ADSR, pitch, volume/pan, reverb send).

## Facts worth remembering

- **Banks:** all the town songs use the VAB at `TOWN.BIN` sector 1245; the tower songs use the VAB at `DUNGEON.BIN` sector 3780 (found from the programs each sequence uses).
- **On disc, the VAB body (samples) starts in the sector after the header**, not right after it.
- **Tempo:** the sequencer advances 1 tick per root counter 2 interrupt (`SetRCnt(2, 0x1C00)`, 33.8688 MHz ÷ 8 ÷ 0x1C00 = **590.625 Hz**); modulation every 11 ticks. Confirmed against the OST (1.00×).
- **KDT format:** header `"KDT "`, size, division (480), track count; track sizes (u16) at 0x10; data from 0x50. Compact events (`audio_read_compact_sequence_event`); bit 7 of the second byte = "no delta follows". Loop: cc99=20 saves, cc99=30 jumps back (count via NRPN 20 + cc6; 127 = infinite).
- A container can hold **two** sequences (for example Entrance/Exit of Comedians); `render_all.py` scans everything.

## Usage (from the root of the `Projetos Pessoais/Azure` workspace)

```bash
gcc -O2 -o adsnd "Azure Dreams Reimagined/tools/adsnd/adsnd.c" -lm
python3 "Azure Dreams Reimagined/tools/adsnd/render_all.py" ./adsnd /tmp/render 2 8      # 57 sequences
python3 "Azure Dreams Reimagined/tools/adsnd/match_ost.py" /tmp/render <recordings...>        # optional: validates
python3 "Azure Dreams Reimagined/tools/adsnd/export_classic.py" /tmp/render                 # generates the Classic set
```

`export_classic.py` holds the cue → sequence mapping and writes `Media/Music/<cue>.ogg` (one exact cycle, with a 46 ms crossfade at the seam, −16 LUFS) and `Resources/Music/LevelUp.ogg`. All the renders, including variations the game does not use yet (town theme by level 1–5, Koh's house by renovation, Pub/Vivian, Temple 1/2), are kept in `.tools/extracted_assets/music_rendered/`.
