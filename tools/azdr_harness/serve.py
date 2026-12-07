"""Static server for a WebGL export: brotli encoding, COOP/COEP for SharedArrayBuffer, and range requests (see docs/development.md)."""

import http.server
import re
import threading
from pathlib import Path

RANGE = re.compile(r"^bytes=(\d*)-(\d*)$")
BR_TYPES = {
    ".wasm.br": "application/wasm",
    ".js.br": "application/javascript",
    ".data.br": "application/octet-stream",
}


def make_handler(root: Path):
    class Handler(http.server.SimpleHTTPRequestHandler):
        def __init__(self, *args, **kwargs):
            super().__init__(*args, directory=str(root), **kwargs)

        # stdout is the MCP protocol channel and stderr is noise; log nothing.
        def log_message(self, format, *args):
            pass

        def guess_type(self, path):
            for suffix, content_type in BR_TYPES.items():
                if str(path).endswith(suffix):
                    return content_type
            return super().guess_type(path)

        def send_head(self):
            path = Path(self.translate_path(self.path))
            if not path.is_file():
                return super().send_head()
            size = path.stat().st_size
            start, end, status = 0, size - 1, 200
            requested = RANGE.match(self.headers.get("Range", ""))
            if requested and (requested.group(1) or requested.group(2)):
                if requested.group(1):
                    start = int(requested.group(1))
                    end = (
                        min(int(requested.group(2)), size - 1)
                        if requested.group(2)
                        else size - 1
                    )
                else:
                    start = max(size - int(requested.group(2)), 0)
                if start > end:
                    self.send_error(416, "Requested Range Not Satisfiable")
                    return None
                status = 206
            self.send_response(status)
            self.send_header("Content-Type", self.guess_type(str(path)))
            if path.name.endswith(".br"):
                self.send_header("Content-Encoding", "br")
            self.send_header("Accept-Ranges", "bytes")
            self.send_header("Content-Length", str(end - start + 1))
            if status == 206:
                self.send_header("Content-Range", f"bytes {start}-{end}/{size}")
            self.send_header("Cross-Origin-Opener-Policy", "same-origin")
            self.send_header("Cross-Origin-Embedder-Policy", "require-corp")
            self.end_headers()
            handle = path.open("rb")
            handle.seek(start)
            return _Slice(handle, end - start + 1)

    return Handler


class _Slice:
    """File-like view over the first `length` bytes from the handle's current position, for copyfile."""

    def __init__(self, handle, length):
        self.handle, self.remaining = handle, length

    def read(self, size=-1):
        size = self.remaining if size is None or size < 0 else min(size, self.remaining)
        data = self.handle.read(size)
        self.remaining -= len(data)
        return data

    def close(self):
        self.handle.close()


class QuietServer(http.server.ThreadingHTTPServer):
    # Browsers abort media and range requests routinely; a dropped connection is not worth a traceback.
    def handle_error(self, request, client_address):
        pass


def start(root: Path):
    """Serve root on a free loopback port in a background thread; returns (server, port)."""
    httpd = QuietServer(("127.0.0.1", 0), make_handler(Path(root)))
    threading.Thread(target=httpd.serve_forever, daemon=True).start()
    return httpd, httpd.server_address[1]
