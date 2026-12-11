"""Validate the release metadata contract for the linked RiseOn pack family.

The check deliberately reads package.json as JSON and compares version values semantically;
it does not grep a package file for a version-shaped string.  It also checks the byte contract
for the C# files changed by the current revision, which catches a final newline that
``git diff --check`` does not report.
"""
from __future__ import annotations

import argparse
import json
import subprocess
from pathlib import Path
from urllib.parse import urlparse


PACKS = (
    ("Utils", "Core/package.json"),
    ("Utils", "Pause/package.json"),
    ("Bootstrapper", "package.json"),
    ("Debug", "package.json"),
    ("Achievement", "Cloud/package.json"),
)


def git(root: Path, *args: str) -> list[str]:
    result = subprocess.run(
        ["git", "-C", str(root), *args],
        check=True,
        capture_output=True,
        text=True,
        timeout=30,
    )
    return [line for line in result.stdout.splitlines() if line]


def changed_csharp(root: Path, revision: str | None) -> list[Path]:
    if revision:
        names = git(root, "diff", "--name-only", f"{revision}^", revision, "--", "*.cs")
    else:
        names = git(root, "diff", "--name-only", "--", "*.cs")
    return [root / name for name in names]


def check(root: Path, revision: str | None) -> list[str]:
    errors: list[str] = []
    for repo, relative in PACKS:
        package = root / repo / relative
        if not package.is_file():
            errors.append(f"missing package metadata: {package}")
            continue
        try:
            data = json.loads(package.read_text(encoding="utf-8-sig"))
            version = data["version"]
            url = data["documentationUrl"]
        except (OSError, KeyError, TypeError, json.JSONDecodeError) as error:
            errors.append(f"invalid package metadata {package}: {error}")
            continue
        expected_tag = f"v{version}" if repo in {"Bootstrapper", "Debug"} else version
        path_segments = [segment for segment in urlparse(url).path.split("/") if segment]
        if expected_tag not in path_segments:
            errors.append(f"documentationUrl does not identify {version}: {package}")

    for repo in {repo for repo, _ in PACKS}:
        repo_root = root / repo
        for path in changed_csharp(repo_root, revision):
            if not path.is_file():
                continue
            data = path.read_bytes()
            if not data.startswith(b"\xef\xbb\xbf"):
                errors.append(f"C# file is missing UTF-8 BOM: {path}")
            body = data[3:] if data.startswith(b"\xef\xbb\xbf") else data
            if b"\r\n" not in body or b"\n" in body.replace(b"\r\n", b""):
                errors.append(f"C# file is not CRLF: {path}")
            if body.endswith(b"\r\n") or body.endswith(b"\n"):
                errors.append(f"C# file has a final newline: {path}")
    return errors


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--projects-root", type=Path, required=True)
    parser.add_argument("--revision", help="commit whose changed C# files should be checked")
    args = parser.parse_args()
    errors = check(args.projects_root.resolve(), args.revision)
    if errors:
        print("\n".join(errors))
        return 1
    print("PASS: linked-pack metadata and changed C# byte contracts")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
