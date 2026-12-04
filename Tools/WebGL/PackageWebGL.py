"""Validate itch.io limits, package the Web player, or serve it on loopback."""
import argparse
import hashlib
import http.server
import json
from pathlib import Path
import zipfile

ROOT = Path(__file__).resolve().parents[2]
BUILD = ROOT / "Builds/WebGL-ItchIO"
ZIP = ROOT / "Builds/CyberDefenseCoop_WebGL.zip"


def package():
    if not (BUILD / "index.html").is_file():
        raise SystemExit("Missing Builds/WebGL-ItchIO/index.html; build the Web profile first.")
    files = sorted(p for p in BUILD.rglob("*") if p.is_file())
    total = sum(p.stat().st_size for p in files)
    errors = []
    if len(files) > 1000:
        errors.append("More than 1000 files")
    if total > 500_000_000:
        errors.append("More than 500 MB extracted")
    for path in files:
        if path.stat().st_size > 200_000_000:
            errors.append(f"More than 200 MB: {path.relative_to(BUILD)}")
        if len(path.relative_to(BUILD).as_posix()) > 240:
            errors.append(f"Path longer than 240 characters: {path}")
    if errors:
        raise SystemExit("\n".join(errors))
    with zipfile.ZipFile(ZIP, "w", zipfile.ZIP_DEFLATED, compresslevel=6) as archive:
        for path in files:
            archive.write(path, path.relative_to(BUILD).as_posix())
    with zipfile.ZipFile(ZIP) as archive:
        assert "index.html" in archive.namelist()
        assert archive.testzip() is None
    report = {
        "zip": str(ZIP.relative_to(ROOT)),
        "sha256": hashlib.file_digest(ZIP.open("rb"), "sha256").hexdigest(),
        "zipBytes": ZIP.stat().st_size,
        "extractedBytes": total,
        "fileCount": len(files),
        "largestFileBytes": max(p.stat().st_size for p in files),
        "limitsPassed": True,
        "files": [{"path": p.relative_to(BUILD).as_posix(), "bytes": p.stat().st_size} for p in files],
    }
    (ROOT / "Builds/WebGL-ItchIO-manifest.json").write_text(json.dumps(report, indent=2), encoding="utf-8")
    print(json.dumps({k: v for k, v in report.items() if k != "files"}, indent=2))


def serve(port):
    if not (BUILD / "index.html").is_file():
        raise SystemExit("Web build not found")
    class Handler(http.server.SimpleHTTPRequestHandler):
        extensions_map = {**http.server.SimpleHTTPRequestHandler.extensions_map, ".wasm": "application/wasm", ".unityweb": "application/octet-stream"}

        def __init__(self, *args, **kwargs):
            super().__init__(*args, directory=str(BUILD), **kwargs)

    with http.server.ThreadingHTTPServer(("127.0.0.1", port), Handler) as server:
        print(f"http://localhost:{port}/ (Ctrl+C to stop)", flush=True)
        server.serve_forever()


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("action", choices=["package", "serve"])
    parser.add_argument("--port", type=int, default=8765)
    args = parser.parse_args()
    package() if args.action == "package" else serve(args.port)
