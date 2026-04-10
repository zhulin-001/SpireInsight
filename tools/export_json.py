from __future__ import annotations

import argparse
import json
from pathlib import Path


def parse_args() -> argparse.Namespace:
    parser = argparse.ArgumentParser(description="Export a simple JSON payload for testing.")
    parser.add_argument("--output", type=Path, default=Path("data/export.json"), help="Destination JSON file")
    return parser.parse_args()


def main() -> int:
    args = parse_args()
    args.output.parent.mkdir(parents=True, exist_ok=True)
    payload = {
        "project": "SpireInsight",
        "status": "scaffold",
    }
    args.output.write_text(json.dumps(payload, indent=2), encoding="utf-8")
    print(f"Exported placeholder JSON to {args.output}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
