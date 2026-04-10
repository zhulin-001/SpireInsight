from __future__ import annotations

import argparse
from pathlib import Path


def parse_args() -> argparse.Namespace:
    parser = argparse.ArgumentParser(description="Scrape build metadata into the local data directory.")
    parser.add_argument("--output", type=Path, default=Path("data/builds"), help="Output directory")
    return parser.parse_args()


def main() -> int:
    args = parse_args()
    args.output.mkdir(parents=True, exist_ok=True)
    print(f"Build scraper placeholder. Output directory: {args.output}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
