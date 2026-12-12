"""Thin wrapper over the chrome-devtools-axi CLI: one subprocess per call, parsed into plain Python values."""

import json
import os
import re
import subprocess
from collections.abc import Callable
from pathlib import Path
from typing import NamedTuple

from decouple import AutoConfig

DEFAULT_SESSION = "azdr-harness"
DEFAULT_PORT = 9335
CALL_TIMEOUT = 60.0
HEADED_KEY = "CHROME_DEVTOOLS_AXI_HEADED"

# Reads the repo's .env too (shell variables win), so the setting survives an MCP server restart.
repo_config = AutoConfig(search_path=Path(__file__).resolve().parents[2])
MESSAGE_LINE = re.compile(r"^msgid=(\d+) \[(\w+)\] ?(.*)$")
ARGS_SUFFIX = re.compile(r"\s*\(\d+ args\)$")
NEXT_PAGE = re.compile(r"^Next page: (\d+)$")
# The CLI cuts a listing at about 2000 characters and says so on a line of its own.
TRUNCATION_NOTICE = re.compile(r"^\s*\.\.\. \(truncated, \d+ chars total\)$")
CONSOLE_PAGE_SIZE = 32


class AxiError(Exception):
    pass


class Message(NamedTuple):
    id: int
    kind: str
    text: str


def parse_eval(stdout: str) -> object:
    """Read the value of an `eval` call; the CLI prints it as a JSON string literal of the serialized value."""
    for line in stdout.splitlines():
        if line.startswith("error: "):
            raise AxiError(json.loads(line[len("error: ") :]))
        if line.startswith("result: "):
            text = json.loads(line[len("result: ") :])
            try:
                return json.loads(text)
            except (TypeError, ValueError):
                return text
    raise AxiError(f"eval printed no result line: {stdout.strip()[:200]!r}")


def console_truncated(stdout: str) -> bool:
    return any(TRUNCATION_NOTICE.match(line) for line in stdout.splitlines())


def parse_console(stdout: str) -> tuple[list[Message], int | None]:
    """Read one page of the console listing: its messages and the next page index, if any."""
    messages: list[Message] = []
    next_page = None
    for line in stdout.splitlines():
        if line.startswith("help["):
            break
        match = NEXT_PAGE.match(line)
        if match:
            next_page = int(match.group(1))
            continue
        if TRUNCATION_NOTICE.match(line):
            continue
        match = MESSAGE_LINE.match(line)
        if match:
            messages.append(
                Message(
                    int(match.group(1)),
                    match.group(2),
                    ARGS_SUFFIX.sub("", match.group(3)),
                )
            )
        elif messages and line.strip() and not ARGS_SUFFIX.fullmatch(line):
            last = messages[-1]
            messages[-1] = last._replace(text=f"{last.text}\n{line}")
    return messages, next_page


def run_cli(args: list[str], env: dict[str, str], timeout: float) -> str:
    result = subprocess.run(
        ["npx", "-y", "chrome-devtools-axi", *args],
        env=env,
        capture_output=True,
        text=True,
        timeout=timeout,
        check=False,
    )
    if result.returncode and not result.stdout.strip():
        raise AxiError(
            f"chrome-devtools-axi {args[0]} failed: {result.stderr.strip()[:300]}"
        )
    return result.stdout


class Axi:
    """One isolated axi session. There is deliberately no reload or navigate helper: a booted page is never reloaded."""

    def __init__(
        self,
        session: str = DEFAULT_SESSION,
        port: int = DEFAULT_PORT,
        runner: Callable[[list[str], dict[str, str], float], str] = run_cli,
        config: Callable[..., str] = repo_config,
    ):
        self.runner = runner
        self.env = {
            **os.environ,
            "CHROME_DEVTOOLS_AXI_SESSION": session,
            "CHROME_DEVTOOLS_AXI_PORT": str(port),
        }
        headed = config(HEADED_KEY, default="")
        if headed:
            self.env[HEADED_KEY] = headed

    def _run(self, *args: str) -> str:
        return self.runner(list(args), self.env, CALL_TIMEOUT)

    def open(self, url: str) -> None:
        self._run("open", url)

    def eval(self, js: str) -> object:
        return parse_eval(self._run("eval", js))

    def screenshot(self, path) -> None:
        self._run("screenshot", str(path))

    def console(self, limit: int, page: int) -> tuple[list[Message], int | None]:
        return parse_console(
            self._run("console", "--limit", str(limit), "--page", str(page))
        )

    def console_after(
        self, last_id: int, limit: int = CONSOLE_PAGE_SIZE
    ) -> list[Message]:
        """Every message with an id above `last_id`. The CLI cuts a page at about 2000 characters, so a cut page is read again in halves down to one message."""
        found: list[Message] = []
        while True:
            size = limit
            while True:
                stdout = self._run(
                    "console", "--limit", str(size), "--page", str(last_id // size)
                )
                truncated = console_truncated(stdout)
                if not truncated or size == 1:
                    break
                size //= 2
            messages, next_page = parse_console(stdout)
            fresh = [message for message in messages if message.id > last_id]
            found += fresh
            if not fresh or (next_page is None and not truncated):
                return found
            last_id = fresh[-1].id

    def stop(self) -> None:
        self._run("stop")
