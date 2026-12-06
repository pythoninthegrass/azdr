---
id: TASK-023
title: Extract the disc containers from the verified BIN on macOS
status: To Do
assignee: []
created_date: '2026-12-06 20:40'
updated_date: '2026-12-06 20:40'
labels:
  - tooling
  - extraction
dependencies: []
references:
  - docs/DecompilationReference.md
  - docs/development.md
priority: high
ordinal: 30100
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Tier 1. Produce ~/git/SLUS_006.14 (file), ~/git/TOWN/TOWN.BIN, ~/git/DUNGEON/DUNGEON.BIN, ~/git/MAIN/ and OVMOVIE.BIN - the layout tools/*.py resolve with W = ~/git. Path: the decomp repo's tools/disc.py extract (stdlib Python) drives toolchain/bin/dumpsxiso and lays the disc into work/disc/extract/ (SLUS_006.14, MAIN/MAIN.BIN, TOWN/TOWN.BIN, DUNGEON/DUNGEON.BIN, OVMOVIE.BIN) plus flat containers and baserom/. Full setup.sh is Linux-only (static 32-bit x86 GCC drops + mipsel-linux-gnu-as), so build only mkpsxiso/dumpsxiso on macOS: clone mkpsxiso at the commit pinned in the decomp's tools/toolchain.lock.json (key mkpsxiso), apply tools/patches/mkpsxiso-abstract-bibliographic.patch, cmake+ninja build (homebrew, both installed) into the decomp's toolchain/bin/. Point disc.py at the image via bin/ with the locked filenames or --disc / AZURE_CLEAN_DISC. Verify every container SHA-1 against toolchain.lock.json (SLUS_006.14 e6bfbb95ff6676899e077481221d73ddd4d3bf52, MAIN_MAIN.BIN 69f63236b7ab2260e2e9aa2048ce7aa540bdbe6d, TOWN_TOWN.BIN b946a57aa5fc8cec29db3ecabad6e6b76df418b7, DUNGEON_DUNGEON.BIN 27f9fcc384a570a991e349b920881e7070c0e13c, OVMOVIE.BIN 4f6f2cb2b4a74a601137b7dc0ed5168493b2c7bb) and the tools' SHA-256 asserts for the EXE (ae19d8d4bdd2db9a933b1e44d70dd61be670781e441d7cb37da85250a7aed31f) and TOWN.BIN (907725012d8d9e1deab18c28b62f4d304057e86a6415df605b9ffb87cfb2fe18). All build/extraction output stays in the decomp repo's gitignored toolchain/ and work/ dirs; nothing disc-derived is committed to either repo.
<!-- SECTION:DESCRIPTION:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 EditMode test run failures are exactly the 13-item main baseline and no new compiler warnings appear
- [ ] #2 Gameplay is never driven in Editor Play mode on the owner machine because it writes the PlayerPrefs saves
- [ ] #3 Visual checks run against a CLI-built WebGL export on a throwaway port or in an owner confirmation session
- [ ] #4 Evidence such as screenshots logs and captures is saved under Validation for the task
- [ ] #5 Changes are committed with conventional commits and no attribution trailer
<!-- DOD:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 dumpsxiso builds on macOS from the pinned mkpsxiso commit with the repo's patch applied
- [ ] #2 All five extracted containers match their toolchain.lock.json SHA-1 values
- [ ] #3 ~/git/SLUS_006.14 and ~/git/TOWN/TOWN.BIN match the SHA-256 values the extraction tools assert
- [ ] #4 No disc-derived bytes are committed to either repo
- [ ] #5 docs/DecompilationReference.md records the macOS dumpsxiso-only extraction path and where its outputs land
<!-- AC:END -->
