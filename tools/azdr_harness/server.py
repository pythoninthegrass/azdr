"""MCP server over the in-game dev harness (see docs/development.md). stdout is the MCP protocol channel: nothing here may print to it."""

from pathlib import Path

import anyio
from mcp.server import MCPServer
from mcp.server.mcpserver import Image
from mcp.server.mcpserver.exceptions import ToolError

from . import oracle
from .axi import Axi
from .session import HarnessError, Session

ROOT = Path(__file__).resolve().parents[2]
EVIDENCE_DIR = ROOT / "Logs" / "harness" / "screenshots"

mcp = MCPServer("azdr-mcp")
_session: Session | None = None
_walkthrough: oracle.Walkthrough | None = None


def _get_session() -> Session:
    global _session
    if _session is None:
        _session = Session(Axi(), evidence_dir=EVIDENCE_DIR)
    return _session


def _get_walkthrough() -> oracle.Walkthrough:
    """Parse docs/walkthrough.md once per server process and refresh the gitignored cache."""
    global _walkthrough
    if _walkthrough is None:
        _walkthrough = oracle.load_walkthrough()
        oracle.write_cache(_walkthrough)
    return _walkthrough


async def _run(function, *args):
    """Run a blocking session call off the event loop and surface harness failures as tool errors."""
    try:
        return await anyio.to_thread.run_sync(function, *args)
    except HarnessError as error:
        raise ToolError(str(error)) from error


def _resolve_build(build: str) -> Path:
    path = Path(build)
    if not path.is_absolute():
        path = ROOT / (
            path if (ROOT / path).exists() else Path("Build") / f"WebGL-{build}"
        )
    return path


@mcp.tool()
async def open_build(build: str, prefs: dict[str, str] | None = None) -> dict:
    """Serve a Web-Dev export on a free loopback port, boot it once in headless Chrome and wait for the harness bridge. build is an export directory (relative to the repo or absolute) or a tag, meaning Build/WebGL-<tag>; make one with `task build:dev TAG=<tag>`. Refuses a release build and a build whose bridge never comes up. A booted page is never reloaded: call close_build before opening another build. Boot takes about a minute. prefs, such as {\"ad_language\": \"pt-BR\"}, are written to the page's PlayerPrefs before the first scene loads (ad_-prefixed keys only)."""
    url = await _run(_get_session().open_build, _resolve_build(build), prefs)
    return {"url": url}


@mcp.tool()
async def close_build() -> dict:
    """Stop the headless browser session and the static server for the open build."""
    await _run(_get_session().close_build)
    return {"closed": True}


@mcp.tool()
async def ping() -> dict:
    """Call the harness ping command; returns {pong: true} when the bridge answers."""
    return await _run(_get_session().call, "ping") or {}


@mcp.tool()
async def state() -> dict:
    """Call the harness state command: harness version, active scene and build info."""
    return await _run(_get_session().call, "state") or {}


@mcp.tool()
async def command(name: str, args: dict | None = None) -> dict:
    """Call any registered harness command by name with extra JSON arguments, for commands that have no dedicated tool. Synchronous: the reply is whatever the handler returns in that one call. An unknown command or a handler failure is a tool error."""
    return await _run(_get_session().call, name, args) or {}


@mcp.tool()
async def screenshot(label: str = "shot") -> list[Image | str]:
    """Capture the page as a PNG, returned inline and saved under the gitignored Logs/harness/screenshots directory with a timestamp and the label in the file name."""
    data, path = await _run(_get_session().screenshot, label)
    return [Image(data=data, format="png"), f"Saved screenshot to {path}"]


@mcp.tool()
async def log_tail(
    pattern: str | None = None, since_launch: bool = True, max_lines: int = 50
) -> list[str]:
    """Read the page's console as `[type] text` lines: filter to the current launch (default) or all launches this server has seen, to lines matching a regex, and to the last N lines."""
    return await _run(_get_session().log_tail, pattern, since_launch, max_lines)


@mcp.tool()
async def log_wait(
    pattern: str, timeout: float = 30.0, since_launch: bool = True
) -> str:
    """Block until a console line matches the regex, then return that line; a tool error on timeout. Use it instead of sleeping, for example after a scene change."""
    return await _run(_get_session().log_wait, pattern, timeout, since_launch)


@mcp.tool()
async def audio_log(
    kind: str | None = None,
    cue: str | None = None,
    event: str | None = None,
    since_marker: int | None = None,
    since_launch: bool = True,
    max_events: int = 200,
) -> dict:
    """Read the game's `[audio]` events as parsed fields (kind sfx|music|voice, event request|start|skip|stop|end, cue, clip, gain, len, peak, reason). Filter by kind, cue and event; `since_marker` takes the `marker` of an earlier call, so take a marker (any call), act in the game, then read only what the action caused. A start line proves the game began the clip, a skip names why it did not; neither proves it was audible (see docs/development.md, "Audio verification")."""
    return await _run(
        _get_session().audio_log,
        kind,
        cue,
        event,
        since_marker,
        since_launch,
        max_events,
    )


@mcp.tool()
async def audio_wait(
    kind: str | None = None,
    cue: str | None = None,
    event: str | None = None,
    timeout: float = 30.0,
    since_marker: int | None = None,
    since_launch: bool = True,
) -> dict:
    """Block until an `[audio]` event matches kind, cue and event (after `since_marker` when given), then return it parsed; a tool error on timeout. Wait for `start` of a cue, or for `skip` to learn why it stayed silent."""
    return await _run(
        _get_session().audio_wait,
        kind,
        cue,
        event,
        timeout,
        since_marker,
        since_launch,
    )


@mcp.tool()
async def oracle_item(name: str, category: str | None = None) -> dict:
    """Look up an item in the walkthrough's item tables (case-insensitive exact match, else a unique prefix). Returns every match with its table, source heading and line; pass a category such as Swords or Balls when a name appears in several tables. Provisional community data: a mismatch with the game means check the decomp (TASK-036), not a bug."""
    return oracle.oracle_item(_get_walkthrough(), name, category)


@mcp.tool()
async def oracle_monster(name: str) -> dict:
    """Look up a Monster Book entry in the walkthrough: starting stats, spell, habitat, fusion traits and ability, with the source page and line, plus any disagreement with the native unit catalog docs/Monsters-Familiars.md cites. Provisional community data."""
    return oracle.oracle_monster(_get_walkthrough(), name)


@mcp.tool()
async def oracle_floor(floor: int) -> dict:
    """Look up the walkthrough's most dangerous monsters for a tower floor, with the source heading and line. Provisional community data."""
    return oracle.oracle_floor(_get_walkthrough(), floor)


@mcp.tool()
async def oracle_trap(name: str) -> dict:
    """Look up a trap in the walkthrough's 3.C list (case-insensitive exact match, else a unique prefix) with its description, source heading and line. The walkthrough lists Monster Den, which the game does not have; the game has Go Down, which the walkthrough lacks (see check_trap). Provisional community data."""
    return oracle.oracle_trap(_get_walkthrough(), name)


@mcp.tool()
async def oracle_fusion_trait(species: str) -> dict:
    """Look up a species in the walkthrough's Fusion Trait Chart (5.C) with its trait, source line, the native unit catalog's traits for it and any disagreement, plus the notes in docs/Monsters-Familiars.md that qualify the chart. The walkthrough says Ashrua and Pickett where the game says Ashra and Picket (aliased). Provisional community data."""
    return oracle.oracle_fusion_trait(_get_walkthrough(), species)


@mcp.tool()
async def oracle_building(name: str) -> dict:
    """Look up a town building in the walkthrough's 2.B blocks (cost, suggested by, purpose, source heading and line) and the game's building id it maps to. Swimming Pool, Octopus Ball Stand and T-shirt Stand have no cost block and appear under the oracle's unparsed list instead. Provisional community data."""
    return oracle.oracle_building(_get_walkthrough(), name)


@mcp.tool()
async def check_trap(name: str | None = None) -> dict:
    """Diff a walkthrough trap against the game's TowerTrapEffect list from the harness trap_list (needs an open build): the name is compared, the description cannot be. With no name, compare the two name sets (walkthrough_only, live_only). Provisional: a mismatch means check the decomp (TASK-036)."""
    live = await _run(_get_session().call, "trap_list")
    return oracle.check_trap(_get_walkthrough(), name, live["traps"])


@mcp.tool()
async def check_fusion_trait(species: str, live_name: str | None = None) -> dict:
    """Diff a Fusion Trait Chart species against the traits the game lets that species pass on, from the harness fusion_trait_info (needs an open build). The walkthrough's trait text is mapped to the native talent name by an explicit table; an unmapped trait is reported rather than guessed. live_name is the game's name when it differs. Provisional: a mismatch means check the decomp (TASK-036)."""
    live = await _run(
        _get_session().call,
        "fusion_trait_info",
        {"species": live_name or oracle.live_species_name(species)},
    )
    return oracle.check_fusion_trait(_get_walkthrough(), species, live)


@mcp.tool()
async def check_building(name: str | None = None) -> dict:
    """Diff a walkthrough building cost against the game's price from the harness building_list (needs an open build); the walkthrough name is mapped to the game's building id by an explicit table. With no name, compare which buildings each side has. Provisional: a mismatch means check the decomp (TASK-036)."""
    live = await _run(_get_session().call, "building_list")
    return oracle.check_building(_get_walkthrough(), name, live["buildings"])


@mcp.tool()
async def check_item(
    name: str, category: str | None = None, live_name: str | None = None
) -> dict:
    """Diff a walkthrough item against the running game: power and sell price against the harness item_info values (needs an open build). live_name is the game's name when it differs from the walkthrough's. Provisional: a mismatch means check the decomp (TASK-036)."""
    live = await _run(_get_session().call, "item_info", {"item": live_name or name})
    return oracle.check_item(_get_walkthrough(), name, live, category)


@mcp.tool()
async def check_monster(name: str, live_name: str | None = None) -> dict:
    """Diff a walkthrough Monster Book entry's starting stats against the running game's level 1 stats from the harness monster_info (needs an open build). live_name is the game's name when it differs from the walkthrough's. Provisional: a mismatch means check the decomp (TASK-036)."""
    live = await _run(
        _get_session().call, "monster_info", {"species": live_name or name}
    )
    stats = {
        key: live[key] for key in ("hp", "mp", "atk", "def", "luck") if key in live
    }
    return oracle.check_monster(_get_walkthrough(), name, stats)


@mcp.tool()
async def check_floor(floor: int) -> dict:
    """Diff the walkthrough's dangerous monsters for a floor against the species the game rolls there, from the harness floor_info (needs an open build). Provisional: a mismatch means check the decomp (TASK-036)."""
    live = await _run(_get_session().call, "floor_info", {"floor": floor})
    return oracle.check_floor(_get_walkthrough(), floor, live["species"])


def main() -> None:
    mcp.run()
