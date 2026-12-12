# /// script
# requires-python = ">=3.13"
# dependencies = ["mcp>=2.3,<3", "python-decouple>=3.8"]
# ///
"""Launcher for the azdr dev-harness MCP server: uv run --script tools/azdr_mcp.py"""

import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))

from azdr_harness.server import main

if __name__ == "__main__":
    main()
