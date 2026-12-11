# TASK-047 evidence

Screenshots were taken through the azdr-harness MCP against CLI-built Web-Dev exports. The command sequence for each screen is in docs/development.md under "Reaching shop and menu screens".

- monster-shop-1..4, general-store, weedy-book, inventory-item-description, heroine-gift, restaurant: build `dev-task047b` (monster shop after `town_progress {"day": 1, "highest_floor": 12}`).
- home-goods-table-examine: build `dev-task047c`.
- editmode-full.xml: EditMode run of commit 34a18cd9, 539 tests, 13 failures with the same names as docs/validation/TASK-040.02/editmode-full-final.xml.
- Compiler warnings: the `Logs/webgl-dev-task047`, `task047b` and `task047c` build logs contain no `warning CS` or `error CS` lines.
- release-build-harness-scan.txt and .js: release export `task build TAG=task047rel` (Web profile) against dev export `dev-task047c` as a positive control. The dev data and framework files contain the harness strings; none of the four release payload files (data, framework, loader, wasm) contain any of them. The release build log has no `warning CS` or `error CS` lines.
