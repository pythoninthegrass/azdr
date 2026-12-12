"""One driven Web-Dev build: serve it, boot it once in a browser, call the harness bridge, read the console."""

import json
import re
import threading
import time
from collections.abc import Callable
from pathlib import Path
from urllib.parse import urlencode

from . import serve
from .audio import select_audio_events
from .axi import Axi, AxiError

READY_EXPR = "window.azdrHarnessReady === true"
CONSOLE_PAGE_SIZE = 100
READY_POLL_SECONDS = 1.0
LOG_POLL_SECONDS = 0.5
DEV_PROFILE = "Web-Dev.asset"


class HarnessError(Exception):
    pass


def check_bridge_build(build_dir: Path) -> None:
    """Refuse a build that was not made with the Web-Dev profile, since only that profile ships the bridge."""
    provenance = Path(build_dir) / "unity-build.provenance.json"
    try:
        profile = json.loads(provenance.read_text()).get("build", {}).get("profile", "")
    except (OSError, ValueError) as error:
        raise HarnessError(
            f"no readable unity-build.provenance.json in {build_dir}: {error}"
        ) from error
    if not str(profile).endswith(DEV_PROFILE):
        raise HarnessError(
            f"{build_dir} was built with {profile!r}, not the Web-Dev profile; run `task build:dev` (the release build has no harness bridge)"
        )


def compile_pattern(tool: str, pattern: str) -> re.Pattern[str]:
    try:
        return re.compile(pattern)
    except re.error as error:
        raise HarnessError(f"{tool}: invalid pattern {pattern!r}: {error}") from error


def filter_lines(
    lines: list[str],
    launch_index: int,
    since_launch: bool,
    regex: re.Pattern[str] | None,
) -> list[str]:
    selected = lines[launch_index:] if since_launch else list(lines)
    return [line for line in selected if regex.search(line)] if regex else selected


class Session:
    def __init__(
        self,
        axi: Axi,
        evidence_dir: Path,
        start_server: Callable = serve.start,
        ready_timeout: float = 180.0,
        sleep: Callable[[float], None] = time.sleep,
        clock: Callable[[], float] = time.monotonic,
    ):
        self.axi = axi
        self.evidence_dir = Path(evidence_dir)
        self.start_server = start_server
        self.ready_timeout = ready_timeout
        self.sleep = sleep
        self.clock = clock
        self.httpd = None
        self.is_open = False
        self.lines: list[str] = []
        self.launch_index = 0
        self.last_message_id = 0
        self._log_lock = threading.Lock()

    def open_build(self, build_dir: Path, prefs: dict[str, str] | None = None) -> str:
        if self.is_open or self.httpd is not None:
            raise HarnessError(
                "a build is already open; call close_build first (a booted page is never reloaded)"
            )
        check_bridge_build(build_dir)
        self.httpd, port = self.start_server(Path(build_dir))
        url = f"http://127.0.0.1:{port}/index.html"
        if prefs:
            # The Web-Dev build stores each pref=<key>=<value> param in PlayerPrefs before the first scene loads.
            url += "?" + urlencode(
                [("pref", f"{key}={value}") for key, value in prefs.items()]
            )
        try:
            self.axi.open(url)
            self.is_open = True
            self.launch_index = len(self.lines)
            self.last_message_id = 0
            self._wait_until_ready()
        except (AxiError, HarnessError):
            self.close_build()
            raise
        return url

    def _wait_until_ready(self) -> None:
        deadline = self.clock() + self.ready_timeout
        while True:
            try:
                ready = self.axi.eval(READY_EXPR)
            except AxiError:
                ready = False
            if ready is True:
                return
            if self.clock() >= deadline:
                raise HarnessError(
                    f"window.azdrHarnessReady never became true within {self.ready_timeout}s: the build has no harness bridge or did not boot"
                )
            self.sleep(READY_POLL_SECONDS)

    def close_build(self) -> None:
        if self.is_open:
            try:
                self.axi.stop()
            except AxiError:
                pass
        if self.httpd is not None:
            self.httpd.shutdown()
            self.httpd.server_close()
        self.httpd = None
        self.is_open = False

    def _require_open(self) -> None:
        if not self.is_open:
            raise HarnessError("no build is open; call open_build first")

    def call(self, command: str, args: dict | None = None) -> dict:
        self._require_open()
        payload = {**(args or {}), "command": command}
        try:
            reply = self.axi.eval(
                f"JSON.parse(window.azdrHarness({json.dumps(json.dumps(payload))}))"
            )
        except AxiError as error:
            raise HarnessError(f"{command}: {error}") from error
        if not isinstance(reply, dict) or reply.get("ok") is not True:
            error = reply.get("error") if isinstance(reply, dict) else reply
            raise HarnessError(f"{command}: {error}")
        return reply.get("result")

    def screenshot(self, label: str = "shot") -> tuple[bytes, Path]:
        self._require_open()
        self.evidence_dir.mkdir(parents=True, exist_ok=True)
        safe = re.sub(r"[^A-Za-z0-9_-]", "_", label) or "shot"
        path = self.evidence_dir / f"{time.strftime('%Y%m%dT%H%M%S')}-{safe}.png"
        try:
            self.axi.screenshot(path)
        except AxiError as error:
            raise HarnessError(f"screenshot: {error}") from error
        return path.read_bytes(), path

    def refresh_log(self) -> None:
        with self._log_lock:
            self._refresh_log()

    def _refresh_log(self) -> None:
        if not self.is_open:
            return
        page = self.last_message_id // CONSOLE_PAGE_SIZE
        while page is not None:
            try:
                messages, page = self.axi.console(CONSOLE_PAGE_SIZE, page)
            except AxiError as error:
                raise HarnessError(f"console: {error}") from error
            for message in messages:
                if message.id > self.last_message_id:
                    self.lines.append(f"[{message.kind}] {message.text}")
                    self.last_message_id = message.id

    def log_tail(
        self, pattern: str | None = None, since_launch: bool = True, max_lines: int = 50
    ) -> list[str]:
        regex = compile_pattern("log_tail", pattern) if pattern is not None else None
        self.refresh_log()
        return filter_lines(self.lines, self.launch_index, since_launch, regex)[
            -max_lines:
        ]

    def log_wait(
        self, pattern: str, timeout: float = 30.0, since_launch: bool = True
    ) -> str:
        regex = compile_pattern("log_wait", pattern)
        deadline = self.clock() + timeout
        while True:
            self.refresh_log()
            matches = filter_lines(self.lines, self.launch_index, since_launch, regex)
            if matches:
                return matches[0]
            if self.clock() >= deadline:
                raise HarnessError(
                    f"log_wait: timeout after {timeout}s waiting for {pattern!r}"
                )
            self.sleep(LOG_POLL_SECONDS)

    def _audio_events(
        self,
        kind: str | None,
        cue: str | None,
        event: str | None,
        since_marker: int | None,
        since_launch: bool,
    ) -> list[dict]:
        self.refresh_log()
        start = max(since_marker or 0, self.launch_index if since_launch else 0)
        return select_audio_events(self.lines, kind, cue, event, start)

    def audio_log(
        self,
        kind: str | None = None,
        cue: str | None = None,
        event: str | None = None,
        since_marker: int | None = None,
        since_launch: bool = True,
        max_events: int = 200,
    ) -> dict:
        events = self._audio_events(kind, cue, event, since_marker, since_launch)
        return {"marker": len(self.lines), "events": events[-max_events:]}

    def audio_wait(
        self,
        kind: str | None = None,
        cue: str | None = None,
        event: str | None = None,
        timeout: float = 30.0,
        since_marker: int | None = None,
        since_launch: bool = True,
    ) -> dict:
        deadline = self.clock() + timeout
        while True:
            matches = self._audio_events(kind, cue, event, since_marker, since_launch)
            if matches:
                return matches[0]
            if self.clock() >= deadline:
                wanted = " ".join(
                    f"{name}={value!r}"
                    for name, value in (("kind", kind), ("cue", cue), ("event", event))
                    if value is not None
                )
                raise HarnessError(
                    f"audio_wait: timeout after {timeout}s waiting for {wanted or 'any [audio] line'}"
                )
            self.sleep(LOG_POLL_SECONDS)
