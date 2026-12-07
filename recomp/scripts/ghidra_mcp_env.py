#!/usr/bin/env -S uv run --script

# /// script
# requires-python = ">=3.13,<3.14"
# dependencies = ["python-decouple>=3.8"]
# [tool.uv]
# exclude-newer = "2026-10-15T00:00:00Z"
# ///

"""Load shared Ghidra MCP settings before exec; see docs/mcp.md."""

import os
import sys
from ghidra_install_dir import config, default_install_dir


def main() -> None:
    if len(sys.argv) < 2:
        raise SystemExit("Usage: ghidra_mcp_env.py <command> [args ...]")
    os.environ["GHIDRA_INSTALL_DIR"] = config("GHIDRA_INSTALL_DIR", default=default_install_dir("12.1.4"))
    os.environ["GHIDRA_MCP_EXTENSION_JAR"] = config(
        "GHIDRA_MCP_EXTENSION_JAR",
        default="ghidra/mcp-extension/GhidraMCP/lib/GhidraMCP.jar",
    )
    os.execvp(sys.argv[1], sys.argv[1:])


if __name__ == "__main__":
    main()
