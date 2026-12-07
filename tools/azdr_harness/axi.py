"""Thin wrapper over the chrome-devtools-axi CLI: one subprocess per call, parsed into plain Python values."""

import json
import os
import re
import subprocess
from collections.abc import Callable
from typing import NamedTuple

DEFAULT_SESSION = "azdr-harness"
DEFAULT_PORT = 9335
CALL_TIMEOUT = 60.0
MESSAGE_LINE = re.compile(r"^msgid=(\d+) \[(\w+)\] ?(.*)$")
ARGS_SUFFIX = re.compile(r"\s*\(\d+ args\)$")
NEXT_PAGE = re.compile(r"^Next page: (\d+)$")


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
    ):
        self.runner = runner
        self.env = {
            **os.environ,
            "CHROME_DEVTOOLS_AXI_SESSION": session,
            "CHROME_DEVTOOLS_AXI_PORT": str(port),
        }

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

    def stop(self) -> None:
        self._run("stop")
