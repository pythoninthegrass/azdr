#!/usr/bin/env -S uv run --script

# /// script
# requires-python = ">=3.13,<3.14"
# dependencies = [
#     "python-decouple>=3.8",
# ]
# [tool.uv]
# exclude-newer = "2026-10-15T00:00:00Z"
# ///

"""Prints GHIDRA_INSTALL_DIR (python-decouple: .env or environment overrides this), defaulting to the Homebrew cellar path on macOS or $HOME/.local/opt/ghidra/ghidra_<version>_PUBLIC on Linux; see taskfiles/re.yml for usage. Usage: ghidra_install_dir.py <ghidra-version>"""

import platform
import sys
from pathlib import Path

from decouple import config


def default_install_dir(version: str) -> str:
    if platform.system() == "Darwin":
        return "/opt/homebrew/opt/ghidra/libexec"
    return str(Path.home() / ".local" / "opt" / "ghidra" / f"ghidra_{version}_PUBLIC")


def main() -> None:
    version = sys.argv[1] if len(sys.argv) > 1 else "12.1.4"
    print(config("GHIDRA_INSTALL_DIR", default=default_install_dir(version)))


if __name__ == "__main__":
    main()
