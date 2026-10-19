#!/usr/bin/env -S uv run --script

# /// script
# requires-python = ">=3.13,<3.14"
# dependencies = ["python-decouple>=3.8"]
# [tool.uv]
# exclude-newer = "2026-10-15T00:00:00Z"
# ///

"""Test shared MCP settings without starting Ghidra."""

import ghidra_mcp_env
import os
import tempfile
import unittest
from decouple import AutoConfig
from ghidra_install_dir import default_install_dir
from pathlib import Path
from unittest.mock import patch


class GhidraMcpEnvTests(unittest.TestCase):
    def launch(self, contents: str, environment: dict[str, str]) -> dict[str, str]:
        with tempfile.TemporaryDirectory() as directory:
            Path(directory, ".env").write_text(contents)
            with (
                patch.dict(os.environ, environment, clear=True),
                patch.object(ghidra_mcp_env, "config", AutoConfig(search_path=directory)),
                patch.object(ghidra_mcp_env, "default_install_dir", return_value="/default"),
                patch("sys.argv", ["launcher", "uvx", "argument with spaces"]),
                patch("os.execvp") as execute,
            ):
                ghidra_mcp_env.main()
                execute.assert_called_once_with("uvx", ["uvx", "argument with spaces"])
                return dict(os.environ)

    def test_defaults(self) -> None:
        settings = self.launch("", {})
        self.assertEqual(settings["GHIDRA_INSTALL_DIR"], "/default")
        self.assertEqual(
            settings["GHIDRA_MCP_EXTENSION_JAR"],
            "ghidra/mcp-extension/GhidraMCP/lib/GhidraMCP.jar",
        )

    def test_dotenv(self) -> None:
        settings = self.launch('GHIDRA_INSTALL_DIR="/dotenv path"\nGHIDRA_MCP_EXTENSION_JAR=/dotenv.jar\n', {})
        self.assertEqual(settings["GHIDRA_INSTALL_DIR"], "/dotenv path")
        self.assertEqual(settings["GHIDRA_MCP_EXTENSION_JAR"], "/dotenv.jar")

    def test_environment_wins(self) -> None:
        settings = self.launch(
            "GHIDRA_INSTALL_DIR=/dotenv\nGHIDRA_MCP_EXTENSION_JAR=/dotenv.jar\n",
            {"GHIDRA_INSTALL_DIR": "/shell", "GHIDRA_MCP_EXTENSION_JAR": "/shell.jar"},
        )
        self.assertEqual(settings["GHIDRA_INSTALL_DIR"], "/shell")
        self.assertEqual(settings["GHIDRA_MCP_EXTENSION_JAR"], "/shell.jar")

    def test_platform_defaults(self) -> None:
        with patch("ghidra_install_dir.platform.system", return_value="Darwin"):
            self.assertEqual(default_install_dir("12.1.4"), "/opt/homebrew/opt/ghidra/libexec")
        with (
            patch("ghidra_install_dir.platform.system", return_value="Linux"),
            patch("ghidra_install_dir.Path.home", return_value=Path("/home/test")),
        ):
            self.assertEqual(
                default_install_dir("12.1.4"),
                "/home/test/.local/opt/ghidra/ghidra_12.1.4_PUBLIC",
            )

    def test_requires_command(self) -> None:
        with patch("sys.argv", ["launcher"]), self.assertRaisesRegex(SystemExit, "Usage:"):
            ghidra_mcp_env.main()


if __name__ == "__main__":
    unittest.main()
