import sys
import urllib.request
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from azdr_harness.serve import start


def fetch(url, headers=None):
    request = urllib.request.Request(url, headers=headers or {})
    return urllib.request.urlopen(request)


def test_serves_br_with_encoding_and_isolation_headers(tmp_path):
    (tmp_path / "Build").mkdir()
    (tmp_path / "Build" / "game.wasm.br").write_bytes(b"\x01\x02\x03")
    httpd, port = start(tmp_path)
    try:
        response = fetch(f"http://127.0.0.1:{port}/Build/game.wasm.br")

        assert response.status == 200
        assert response.headers["Content-Encoding"] == "br"
        assert response.headers["Content-Type"] == "application/wasm"
        assert response.headers["Cross-Origin-Opener-Policy"] == "same-origin"
        assert response.headers["Cross-Origin-Embedder-Policy"] == "require-corp"
    finally:
        httpd.shutdown()


def test_range_request_answers_206_with_the_slice(tmp_path):
    (tmp_path / "media.ogg").write_bytes(bytes(range(100)))
    httpd, port = start(tmp_path)
    try:
        response = fetch(f"http://127.0.0.1:{port}/media.ogg", {"Range": "bytes=10-19"})

        assert response.status == 206
        assert response.read() == bytes(range(10, 20))
        assert response.headers["Content-Range"] == "bytes 10-19/100"
        assert response.headers["Accept-Ranges"] == "bytes"
    finally:
        httpd.shutdown()


def test_binds_loopback_on_an_ephemeral_port(tmp_path):
    httpd, port = start(tmp_path)
    try:
        assert httpd.server_address[0] == "127.0.0.1"
        assert port > 0
    finally:
        httpd.shutdown()


def test_a_dropped_connection_is_not_reported(tmp_path, capsys):
    httpd, _ = start(tmp_path)
    try:
        try:
            raise BrokenPipeError
        except BrokenPipeError:
            httpd.handle_error(None, ("127.0.0.1", 1))
        assert capsys.readouterr().err == ""
    finally:
        httpd.shutdown()
