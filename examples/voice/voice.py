"""Offline dialogue sheet validator and 25 ms mouth envelope generator (Python 3.11+)."""
import argparse
import json
import math
from pathlib import Path
import re
import struct
import wave

RATE = 24_000
WINDOW = RATE // 40


def sheet(path):
    rows = json.loads(path.read_text(encoding="utf-8"))
    if not isinstance(rows, list) or not rows:
        raise ValueError("expected a nonempty list")
    seen = set()
    for i, row in enumerate(rows):
        if not isinstance(row, dict):
            raise ValueError(f"invalid row {i}")
        for field in ("role", "line", "subtitle", "reading", "file"):
            if not isinstance(row.get(field), str) or not row[field].strip():
                raise ValueError(f"missing {field} at row {i}")
        key = (row["role"], row["line"])
        if key in seen or not all(re.fullmatch(r"[a-z][a-z0-9_.-]*", k) for k in key):
            raise ValueError(f"duplicate or invalid key {key}")
        seen.add(key)
        if row.get("mode") not in ("spatial", "center"):
            raise ValueError(f"unknown playback mode {key}")
        if type(row.get("take")) is not int or row["take"] < 1:
            raise ValueError(f"invalid take {key}")
        name = Path(row["file"])
        if name.is_absolute() or ".." in name.parts or name.suffix.lower() != ".wav":
            raise ValueError(f"expected a relative WAV file for {key}")
    return rows


def inspect_audio(path):
    with wave.open(str(path), "rb") as src:
        if (src.getframerate(), src.getnchannels(), src.getsampwidth()) != (RATE, 1, 2):
            raise ValueError("expected mono 24 kHz PCM16")
        n = src.getnframes()
        if not 0 < n <= 30 * RATE:
            raise ValueError("expected a nonempty line of at most 30 seconds")
        data = src.readframes(n)
    if len(data) != n * 2:
        raise ValueError("truncated recording")
    samples = struct.unpack(f"<{n}h", data)
    peak = max(map(abs, samples)) / 32768
    if peak >= .997 or peak < .012:
        raise ValueError("near clipping or too quiet")
    mouth = []
    for start in range(0, n, WINDOW):
        block = samples[start:start + WINDOW]
        rms = math.sqrt(sum(x*x for x in block) / len(block)) / 32768
        mouth.append(round(255 * min(1, max(0, (rms - .012) * 5.7))))
    return {"samples": n, "peak": round(peak, 5), "mouth": mouth + [0]}


def build(rows, root):
    root = root.resolve(strict=True)
    result = []
    for row in rows:
        if row.get("reviewed") is not True:
            raise ValueError(f"unreviewed take for {row['line']}")
        path = (root / row["file"]).resolve(strict=True)
        if not path.is_relative_to(root):
            raise ValueError("audio path escapes the input directory")
        record = {k: row[k] for k in ("role", "line", "subtitle", "mode", "file")}
        result.append(record | inspect_audio(path))
    return result


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("manifest", type=Path)
    parser.add_argument("--audio", type=Path, help="root containing approved WAVs")
    parser.add_argument("--out", type=Path, help="new JSON file outside the source tree")
    args = parser.parse_args()
    if bool(args.audio) != bool(args.out):
        parser.error("supply --audio and --out together")
    try:
        rows = sheet(args.manifest)
        if args.audio:
            result = build(rows, args.audio)
            with args.out.open("x", encoding="utf-8") as out:
                json.dump(result, out, ensure_ascii=False, indent=2)
            print("VOICE_INDEX_OK", len(result))
        else:
            print("VOICE_SHEET_OK", len(rows))
    except (OSError, ValueError, wave.Error, EOFError) as exc:
        parser.error(str(exc))


if __name__ == "__main__":
    main()
