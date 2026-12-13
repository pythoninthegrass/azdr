"""Compare terrain traps in a built Web-Dev export, using only harness commands."""

import json
import sys
import time
from pathlib import Path

from azdr_harness.axi import Axi
from azdr_harness.session import HarnessError, Session

CRACK_CENTER = (21, 28)
UPHEAVAL_CENTER = (53, 56)


def patch(center):
    x, y = center
    return [(x + dx, y + dy) for dy in range(-2, 3) for dx in range(-2, 3)]


def wait_for(predicate, message, timeout=60):
    deadline = time.monotonic() + timeout
    while time.monotonic() < deadline:
        result = predicate()
        if result:
            return result
        time.sleep(0.2)
    raise AssertionError(message)


def run(session, output, fixed):
    call = session.call
    evidence = []

    def state():
        return call("state")["game"]

    def teleport(cell):
        call("teleport", {"cell": cell})

    def idle():
        def check():
            try:
                teleport(state()["cell"])
                return True
            except HarnessError as error:
                if "turn is resolving" not in str(error):
                    raise
                return False

        wait_for(check, "Koh's turn didn't resolve")

    def clear_enemies():
        try:
            call("kill", {"all": True})
        except HarnessError as error:
            if "no enemies on this floor" not in str(error):
                raise
            return
        time.sleep(0.8)
        idle()

    def probe(cells):
        # Batch read-only turn observations in one browser round trip. Teleport doesn't advance a turn.
        expression = """(() => {
                const call = (command, args) => JSON.parse(window.azdrHarness(JSON.stringify({command, ...args})));
                return CELLS.map(cell => {
                    const result = call("teleport", {cell});
                    return result.ok ? call("state", {}).result.game.position[1] : null;
                });
            })()""".replace("CELLS", json.dumps(cells))
        values = session.axi.eval(expression)
        if None in values:
            # Waiting out the hold can spawn a monster on an otherwise walkable probe cell.
            clear_enemies()
            values = session.axi.eval(expression)
        blocked = [cell for cell, value in zip(cells, values) if value is None]
        assert not blocked, f"Could not sample cells: {blocked}"
        return dict(zip(cells, values))

    def capture(label, cell, heights):
        teleport(cell)
        time.sleep(0.3)
        session.axi.screenshot(output / f"{label}.png")
        probes = [[x, y, height] for (x, y), height in heights.items()]
        evidence.append({"phase": label, "koh": state(), "surface_probes": probes})
        records = ",\n".join(json.dumps(record) for record in evidence)
        (output / "cells.json").write_text(f"[\n{records}\n]\n")

    def spring(trap, cell):
        approach = (cell[0] - 1, cell[1])
        teleport(approach)
        call("place_trap", {"trap": trap, "cell": cell})
        call("key", {"key": "RightArrow", "frames": 2})
        wait_for(
            lambda: tuple(state()["cell"]) == cell,
            f"Koh did not step onto {trap} at {cell}",
        )
        time.sleep(0.6)
        evidence.append({"sprung": trap, "koh_after_step": state()})
        idle()

    def restore(cell, original):
        teleport(cell)
        for _ in range(8):
            if state()["position"][1] == original:
                return
            call("key", {"key": "T", "ms": 1200})
            time.sleep(1.3)
            idle()
        raise AssertionError(f"Tile {cell} did not restore")

    call("new_game")
    wait_for(lambda: state() and state()["area"] == "Town", "Town didn't load")

    def enter_tower():
        try:
            return call("enter_tower", {"generated": True})
        except HarnessError as error:
            if "still up" not in str(error):
                raise
            return False

    wait_for(enter_tower, "Tower entry never became ready")
    wait_for(lambda: state() and state()["area"] == "Tower", "Tower didn't load")
    idle()
    call("seed", {"seed": 173})
    call("floor", {"floor": 4})
    call("invulnerable")
    call("coordinates", {"on": True})
    clear_enemies()
    crack, upheaval = CRACK_CENTER, UPHEAVAL_CENTER
    cells = patch(crack) + patch(upheaval)
    assert tuple(call("stairs")["cell"]) not in cells
    original = probe(cells)
    capture("crack-before", crack, original)

    spring("Crack", crack)
    lowered = probe(cells)
    capture("crack-active", crack, lowered)
    spring("Upheaval", upheaval)
    during = probe(cells)
    capture("upheaval-during-crack", upheaval, during)
    if fixed:
        assert during == lowered, "Upheaval changed terrain while Crack was active"
    else:
        assert during != lowered, "Baseline no longer reproduces the missing lockout"

    restore(crack, original[crack])
    restore(upheaval, original[upheaval])
    restored = probe(cells)
    capture("crack-restored", crack, restored)
    capture("upheaval-before", upheaval, restored)
    assert restored == original, "Restoration did not return the original heights"

    spring("Upheaval", upheaval)
    raised = probe(cells)
    capture("upheaval-active", upheaval, raised)
    restore(upheaval, original[upheaval])
    restored = probe(cells)
    capture("upheaval-restored", upheaval, restored)
    assert restored == original

    for center, active, sign in [(crack, lowered, -1), (upheaval, raised, 1)]:
        deltas = {
            cell: round((active[cell] - original[cell]) * sign, 4) for cell in cells
        }
        changed = {cell for cell, delta in deltas.items() if delta}
        if fixed:
            assert changed == set(patch(center))
            assert set(deltas.values()) == {0, 0.5, 1.0, 1.5}
        else:
            cross = {
                cell
                for cell in patch(center)
                if abs(cell[0] - center[0]) + abs(cell[1] - center[1]) <= 1
            }
            assert changed == cross
            assert set(deltas.values()) == {0, 0.5}

    # Leave an active patch behind, change floors, then return to the same seed and spring the other trap.
    spring("Crack", crack)
    call("floor", {"floor": 5})
    call("seed", {"seed": 173})
    call("floor", {"floor": 4})
    clear_enemies()
    rebuilt = probe(cells)
    assert rebuilt == original, "The rebuilt floor retained changed heights"
    spring("Upheaval", upheaval)
    rebuilt_active = probe(cells)
    assert rebuilt_active[upheaval] > rebuilt[upheaval], (
        "The old floor's patch blocked the new floor"
    )
    capture("upheaval-after-floor-rebuild", upheaval, rebuilt_active)


if __name__ == "__main__":
    tag = sys.argv[1]
    output = Path(__file__).resolve().parent / (
        "fixed" if tag == "054.02" else "baseline"
    )
    output.mkdir(exist_ok=True)
    browser = Axi(
        session="azdr-terrain-054-02", port=9342, config=lambda _, default: "0"
    )
    for mode in ("AUTO_CONNECT", "USER_DATA_DIR", "BROWSER_URL", "HEADED"):
        browser.env.pop(f"CHROME_DEVTOOLS_AXI_{mode}", None)
    session = Session(browser, evidence_dir=output)
    try:
        url = session.open_build(Path("Build") / f"WebGL-dev-{tag}")
        print(f"Opened {tag} in isolated Chrome at {url}", flush=True)
        run(session, output, fixed=tag == "054.02")
        print("Terrain checks passed", flush=True)
    finally:
        try:
            if session.is_open:
                lines = session.log_tail(
                    pattern=r"818x4|reason=null-cue|\[harness\]|Exception|\[error\]",
                    max_lines=100,
                )
                (output / "console.txt").write_text("\n".join(lines) + "\n")
        finally:
            session.close_build()
