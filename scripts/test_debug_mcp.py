#!/usr/bin/env -S uv run --script

# /// script
# requires-python = ">=3.13,<3.14"
# dependencies = [
#     "mcp>=2.3.0,<3",
#     "python-decouple>=3.8",
#     "sh>=2.2.2",
#     "pytest>=8.3.0",
# ]
# [tool.uv]
# exclude-newer = "2026-10-15T00:00:00Z"
# ///

# pyright: reportMissingImports=false

"""Tests scripts/debug_mcp.py against a fake in-process TCP server: connection
lifecycle, param formatting, error-dict handling, reconnect-after-drop, launch."""

import json
import socket
import sys
import threading
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))

import debug_mcp
import pytest


class FakeDebugServer:
    """Minimal JSON-over-newline server mimicking psxrecomp's debug servers.

    `responses[cmd]` is merged into the ack; `drop_once` closes the socket
    with no reply the first time that cmd arrives (simulating ConnectionDropped,
    see scripts/debug_tcp.py), then answers normally on the retry.
    """

    def __init__(self):
        self._sock = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
        self._sock.bind(("127.0.0.1", 0))
        self._sock.listen(1)
        self.host, self.port = self._sock.getsockname()
        self.responses: dict[str, dict] = {}
        self.drop_once: set[str] = set()
        self.calls: list[dict] = []
        self._lock = threading.Lock()
        self._thread = threading.Thread(target=self._serve, daemon=True)
        self._thread.start()

    def _serve(self) -> None:
        while True:
            try:
                conn, _ = self._sock.accept()
            except OSError:
                return
            threading.Thread(target=self._handle, args=(conn,), daemon=True).start()

    def _handle(self, conn: socket.socket) -> None:
        buf = b""
        with conn:
            while True:
                chunk = conn.recv(65536)
                if not chunk:
                    return
                buf += chunk
                while b"\n" in buf:
                    line, buf = buf.split(b"\n", 1)
                    if not line:
                        continue
                    req = json.loads(line)
                    cmd = req["cmd"]
                    with self._lock:
                        self.calls.append(req)
                        drop = cmd in self.drop_once
                        if drop:
                            self.drop_once.discard(cmd)
                    if drop:
                        conn.close()
                        return
                    if cmd == "screenshot_file":
                        Path(req["path"]).write_bytes(b"\x89PNG\r\n\x1a\nfakepngbytes")
                    resp = {"id": req["id"], "ok": True, **self.responses.get(cmd, {})}
                    conn.sendall((json.dumps(resp) + "\n").encode())

    def close(self) -> None:
        self._sock.close()


@pytest.fixture
def fake_native():
    server = FakeDebugServer()
    debug_mcp._clients.clear()
    debug_mcp.NATIVE_HOST, debug_mcp.NATIVE_PORT = server.host, server.port
    yield server
    server.close()
    debug_mcp._clients.clear()


@pytest.fixture
def fake_beetle():
    server = FakeDebugServer()
    debug_mcp._clients.clear()
    debug_mcp.BEETLE_HOST, debug_mcp.BEETLE_PORT = server.host, server.port
    yield server
    server.close()
    debug_mcp._clients.clear()


def test_parse_addr_accepts_int():
    assert debug_mcp.parse_addr(0x80010000) == 0x80010000


def test_parse_addr_accepts_hex_string_with_prefix():
    assert debug_mcp.parse_addr("0x80010000") == 0x80010000


def test_parse_addr_accepts_bare_hex_string():
    assert debug_mcp.parse_addr("80010000") == 0x80010000


def test_get_client_is_lazy_no_socket_until_first_call(fake_native):
    client = debug_mcp.get_client("native")
    assert client._sock is None


def test_get_client_persists_across_calls(fake_native):
    assert debug_mcp.get_client("native") is debug_mcp.get_client("native")


def test_get_client_native_and_beetle_are_distinct(fake_native, fake_beetle):
    assert debug_mcp.get_client("native") is not debug_mcp.get_client("beetle")


def test_get_client_rejects_unknown_target():
    with pytest.raises(ValueError):
        debug_mcp.get_client("duckstation")


def test_ping_round_trip(fake_native):
    fake_native.responses["ping"] = {"frame": 10, "guest_cycles": 123}
    resp = json.loads(debug_mcp.ping(target="native"))
    assert resp["frame"] == 10
    assert resp["guest_cycles"] == 123


def test_read_ram_formats_addr_as_hex_and_decodes_reply(fake_native):
    fake_native.responses["read_ram"] = {"hex": "0a0b"}
    resp = json.loads(debug_mcp.read_ram(addr=0x80010000, length=2, target="native"))
    assert resp["hex"] == "0a0b"
    assert fake_native.calls[-1]["addr"] == "0x80010000"
    assert fake_native.calls[-1]["len"] == 2


def test_write_ram_formats_addr_as_hex(fake_native):
    debug_mcp.write_ram(addr="0x80010004", val=7, target="native")
    req = fake_native.calls[-1]
    assert req["cmd"] == "write_ram"
    assert req["addr"] == "0x80010004"
    assert req["val"] == 7


def test_press_sends_buttons_frames_port(fake_native):
    debug_mcp.press(buttons=0xFFBF, frames=15, port=2, target="native")
    req = fake_native.calls[-1]
    assert req == {**req, "cmd": "press", "buttons": 0xFFBF, "frames": 15, "port": 2}


def test_set_input_omits_unset_axes(fake_native):
    debug_mcp.set_input(buttons=0x1234, lx=200, target="native")
    req = fake_native.calls[-1]
    assert req["lx"] == 200
    assert "ly" not in req
    assert "rx" not in req
    assert "ry" not in req


def test_input_route_append_sends_buttons_and_frames(fake_native):
    debug_mcp.input_route_append(buttons=0xFFEF, frames=20, target="native")
    req = fake_native.calls[-1]
    assert req["cmd"] == "input_route_append"
    assert req["buttons"] == 0xFFEF
    assert req["frames"] == 20


def test_clear_input_sends_port_when_given(fake_native):
    debug_mcp.clear_input(port=2, target="native")
    assert fake_native.calls[-1] == {**fake_native.calls[-1], "cmd": "clear_input", "port": 2}


def test_clear_input_omits_port_when_none(fake_native):
    debug_mcp.clear_input(target="native")
    assert "port" not in fake_native.calls[-1]


def test_input_route_clear_sends_cmd(fake_native):
    debug_mcp.input_route_clear(target="native")
    assert fake_native.calls[-1]["cmd"] == "input_route_clear"


def test_input_route_start_sends_at_frame(fake_native):
    debug_mcp.input_route_start(at_frame=120, target="native")
    assert fake_native.calls[-1] == {**fake_native.calls[-1], "cmd": "input_route_start", "at_frame": 120}


def test_savestate_save_and_load_send_slot(fake_native):
    debug_mcp.savestate_save(slot=3, target="native")
    assert fake_native.calls[-1] == {**fake_native.calls[-1], "cmd": "savestate", "op": "save", "slot": 3}
    debug_mcp.savestate_load(slot=3, target="native")
    assert fake_native.calls[-1] == {**fake_native.calls[-1], "cmd": "savestate", "op": "load", "slot": 3}


def test_savestate_status_sends_cmd(fake_native):
    debug_mcp.savestate_status(target="native")
    assert fake_native.calls[-1]["cmd"] == "savestate_status"


def test_wtrace_clear_sends_cmd(fake_native):
    debug_mcp.wtrace_clear(target="native")
    assert fake_native.calls[-1]["cmd"] == "wtrace_clear"


def test_overlay_loader_status_sends_cmd(fake_native):
    debug_mcp.overlay_loader_status(target="native")
    assert fake_native.calls[-1]["cmd"] == "overlay_loader_status"


def test_wtrace_range_formats_lo_hi_as_hex(fake_native):
    debug_mcp.wtrace_range(lo=0x80080000, hi="0x80090000", target="native")
    req = fake_native.calls[-1]
    assert req["lo"] == "0x80080000"
    assert req["hi"] == "0x80090000"


def test_wtrace_dump_omits_unset_optional_params(fake_native):
    debug_mcp.wtrace_dump(count=50, target="native")
    req = fake_native.calls[-1]
    assert req["count"] == 50
    assert "addr_lo" not in req
    assert "addr_hi" not in req
    assert "newest" not in req


def test_overlay_static_entries_formats_both_addrs_hex(fake_native):
    debug_mcp.overlay_static_entries(addr_lo=0x80080000, addr_hi=0x80090000, target="native")
    req = fake_native.calls[-1]
    assert req["addr_lo"] == "0x80080000"
    assert req["addr_hi"] == "0x80090000"


def test_screenshot_returns_image_content_and_cleans_up_temp_file(fake_native):
    img = debug_mcp.screenshot(target="native")
    assert img.data == b"\x89PNG\r\n\x1a\nfakepngbytes"
    assert img._mime_type == "image/png"

    req = fake_native.calls[-1]
    assert req["cmd"] == "screenshot_file"
    assert not Path(req["path"]).exists()


def test_call_passthrough_sends_arbitrary_cmd_and_params(fake_native):
    fake_native.responses["gpu_frame_dump"] = {"frames": 1}
    resp = json.loads(debug_mcp.call(cmd="gpu_frame_dump", params={"frame": 14528, "count": 65536}, target="native"))
    assert resp["frames"] == 1
    req = fake_native.calls[-1]
    assert req["cmd"] == "gpu_frame_dump"
    assert req["frame"] == 14528
    assert req["count"] == 65536


def test_error_returns_structured_error_dict_instead_of_raising(fake_native):
    fake_native.responses["ping"] = {"ok": False, "error": "boom"}
    resp = json.loads(debug_mcp.ping(target="native"))
    assert resp == {"ok": False, "error": "ping: boom", "error_type": "DebugServerError"}


def test_unknown_target_returns_structured_error_dict():
    resp = json.loads(debug_mcp.ping(target="duckstation"))
    assert resp["ok"] is False
    assert resp["error_type"] == "ValueError"
    assert "duckstation" in resp["error"]


def test_reconnect_after_drop_retries_once(fake_native):
    fake_native.drop_once.add("ping")
    fake_native.responses["ping"] = {"frame": 99}
    resp = json.loads(debug_mcp.ping(target="native"))
    assert resp["frame"] == 99
    assert len([c for c in fake_native.calls if c["cmd"] == "ping"]) == 2


class FakeProc:
    pid = 4242


class FakeCommand:
    """Stand-in for sh.Command: records invocation args, spawns nothing."""

    def __init__(self, path):
        self.path = path
        self.calls = []

    def __call__(self, *args, **kwargs):
        self.calls.append((args, kwargs))
        return FakeProc()


def test_launch_rejects_beetle_target():
    resp = json.loads(debug_mcp.launch(target="beetle"))
    assert resp == {
        "ok": False,
        "error": "launch is not implemented for target='beetle' (beetle runs under RetroArch)",
        "error_type": "NotImplementedError",
    }


def test_launch_native_waits_for_debug_server_and_returns_pid_and_log(fake_native, monkeypatch, tmp_path):
    fake_command = FakeCommand(debug_mcp.PSX_BINARY)
    monkeypatch.setattr(debug_mcp.sh, "Command", lambda path: fake_command)
    monkeypatch.setattr(debug_mcp, "REPO_ROOT", tmp_path)
    fake_native.responses["ping"] = {"frame": 7}

    resp = json.loads(debug_mcp.launch(target="native", timeout_s=5, poll_s=0.05))

    assert resp["ok"] is True
    assert resp["pid"] == 4242
    assert resp["port"] == fake_native.port
    assert resp["frame"] == 7
    assert resp["log"] == str(tmp_path / "native_debug.log")
    args, kwargs = fake_command.calls[-1]
    assert "--debug-port" in args
    assert kwargs["_bg"] is True
    assert kwargs["_out"] == str(tmp_path / "native_debug.log")


def test_launch_native_times_out_if_server_never_answers(monkeypatch, tmp_path):
    debug_mcp._clients.clear()
    debug_mcp.NATIVE_HOST, debug_mcp.NATIVE_PORT = "127.0.0.1", 1
    monkeypatch.setattr(debug_mcp.sh, "Command", lambda path: FakeCommand(path))
    monkeypatch.setattr(debug_mcp, "REPO_ROOT", tmp_path)

    resp = json.loads(debug_mcp.launch(target="native", timeout_s=0.2, poll_s=0.05))

    assert resp["ok"] is False
    assert resp["error_type"] == "RuntimeError"
    debug_mcp._clients.clear()


def test_parse_command_index_reads_generated_table():
    text = """
## Command inventory

| `fake_prose_cmd` | foo |

## Complete command index (generated)

**2 commands registered**

| Command | Native | Beetle | Described above |
|---|:--:|:--:|:--:|
| `fake_prose_cmd` | ✓ | ✓ | ✓ |
| `fake_index_only_cmd` | ✓ |  |  |
"""
    rows = debug_mcp.parse_command_index(text)
    assert rows == [
        {"name": "fake_prose_cmd", "native": True, "beetle": True, "documented": True},
        {"name": "fake_index_only_cmd", "native": True, "beetle": False, "documented": False},
    ]


def test_list_commands_filters_by_name_substring(tmp_path, monkeypatch):
    fixture = tmp_path / "TCP_COMMANDS.md"
    fixture.write_text(
        "## Complete command index (generated)\n\n"
        "| Command | Native | Beetle | Described above |\n"
        "|---|:--:|:--:|:--:|\n"
        "| `wtrace_range` | ✓ |  | ✓ |\n"
        "| `ping` | ✓ | ✓ | ✓ |\n"
    )
    monkeypatch.setattr(debug_mcp, "TCP_COMMANDS_MD", fixture)
    resp = json.loads(debug_mcp.list_commands(name="wtrace"))
    assert resp["cols"] == ["name", "native", "beetle", "documented"]
    assert resp["rows"] == [["wtrace_range", True, False, True]]


def test_tabularize_rewrites_uniform_dict_list_to_cols_rows():
    obj = [{"a": 1, "b": 2}, {"a": 3, "b": 4}]
    assert debug_mcp.tabularize(obj) == {"cols": ["a", "b"], "rows": [[1, 2], [3, 4]]}


def test_tabularize_leaves_non_uniform_dict_list_alone():
    obj = [{"a": 1, "b": 2}, {"a": 3}]
    assert debug_mcp.tabularize(obj) == obj


def test_tabularize_leaves_empty_list_alone():
    assert debug_mcp.tabularize([]) == []


def test_tabularize_recurses_into_dict_values():
    obj = {"entries": [{"a": 1, "b": 2}, {"a": 3, "b": 4}], "ok": True}
    assert debug_mcp.tabularize(obj) == {
        "entries": {"cols": ["a", "b"], "rows": [[1, 2], [3, 4]]},
        "ok": True,
    }


def test_tabularize_leaves_scalars_and_plain_lists_alone():
    assert debug_mcp.tabularize(42) == 42
    assert debug_mcp.tabularize([1, 2, 3]) == [1, 2, 3]


def test_encode_result_produces_compact_json_with_tabular_lists():
    obj = {"entries": [{"a": 1, "b": 2}, {"a": 3, "b": 4}]}
    assert debug_mcp.encode_result(obj) == '{"entries":{"cols":["a","b"],"rows":[[1,2],[3,4]]}}'


def test_wtrace_dump_projects_requested_fields(fake_native):
    fake_native.responses["wtrace_dump"] = {
        "entries": [
            {"seq": 1, "addr": "0x80010000", "new": "0x00000001", "ra": "0x80020000", "frame": 5},
            {"seq": 2, "addr": "0x80010004", "new": "0x00000002", "ra": "0x80020004", "frame": 6},
        ]
    }
    resp = json.loads(debug_mcp.wtrace_dump(fields=["addr", "new", "ra", "frame"], target="native"))
    assert resp["entries"] == {
        "cols": ["addr", "new", "ra", "frame"],
        "rows": [
            ["0x80010000", "0x00000001", "0x80020000", 5],
            ["0x80010004", "0x00000002", "0x80020004", 6],
        ],
    }


def test_wtrace_dump_passes_pc_and_frame_filters(fake_native):
    debug_mcp.wtrace_dump(pc_lo=0x80010000, pc_hi=0x80020000, frame_lo=5, frame_hi=10, target="native")
    req = fake_native.calls[-1]
    assert req["pc_lo"] == "0x80010000"
    assert req["pc_hi"] == "0x80020000"
    assert req["frame_lo"] == 5
    assert req["frame_hi"] == 10


if __name__ == "__main__":
    raise SystemExit(pytest.main([__file__, "-v"]))
