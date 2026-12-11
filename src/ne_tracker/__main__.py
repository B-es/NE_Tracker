from __future__ import annotations

import argparse
import os
import sys


def build_parser() -> argparse.ArgumentParser:
    parser = argparse.ArgumentParser(prog="ne-tracker", description="NE_Tracker")
    parser.add_argument(
        "--analytics-server",
        action="store_true",
        help="Запустить локальный Streamlit-сервер вместо GUI",
    )
    parser.add_argument("--port", type=int, default=8501)
    parser.add_argument("--db", help="Путь к SQLite для тестов и восстановления")
    return parser


def main(argv: list[str] | None = None) -> int:
    parser = build_parser()
    args, _unknown = parser.parse_known_args(argv)
    if args.db:
        os.environ["NE_TRACKER_DB"] = args.db
    if args.analytics_server:
        from .analytics.server import run_server

        run_server(args.port)
        return 0
    from .app import run

    return run()


if __name__ == "__main__":
    raise SystemExit(main(sys.argv[1:]))
