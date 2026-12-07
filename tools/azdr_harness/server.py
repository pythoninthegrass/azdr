"""MCP server over the in-game dev harness (see docs/development.md). stdout is the MCP protocol channel: nothing here may print to it."""

from pathlib import Path

import anyio
from mcp.server import MCPServer
from mcp.server.mcpserver import Image
from mcp.server.mcpserver.exceptions import ToolError

from .axi import Axi
from .session import HarnessError, Session

ROOT = Path(__file__).resolve().parents[2]
EVIDENCE_DIR = ROOT / "Logs" / "harness" / "screenshots"

mcp = MCPServer("azdr-harness")
_session: Session | None = None


def _get_session() -> Session:
    global _session
    if _session is None:
        _session = Session(Axi(), evidence_dir=EVIDENCE_DIR)
    return _session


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
async def open_build(build: str) -> dict:
    """Serve a Web-Dev export on a free loopback port, boot it once in headless Chrome and wait for the harness bridge. build is an export directory (relative to the repo or absolute) or a tag, meaning Build/WebGL-<tag>; make one with `task build:dev TAG=<tag>`. Refuses a release build and a build whose bridge never comes up. A booted page is never reloaded: call close_build before opening another build. Boot takes about a minute."""
    url = await _run(_get_session().open_build, _resolve_build(build))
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


def main() -> None:
    mcp.run()
