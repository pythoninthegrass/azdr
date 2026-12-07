import sys
from pathlib import Path

import pytest

pytest.importorskip("mcp")
sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from azdr_harness import server  # noqa: E402

EXPECTED_TOOLS = {
    "open_build",
    "close_build",
    "ping",
    "state",
    "command",
    "screenshot",
    "log_tail",
    "log_wait",
}


def test_server_registers_the_documented_tools():
    import anyio

    tools = anyio.run(server.mcp.list_tools)

    assert EXPECTED_TOOLS <= {tool.name for tool in tools}
