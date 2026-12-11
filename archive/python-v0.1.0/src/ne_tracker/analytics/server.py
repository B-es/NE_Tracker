from __future__ import annotations

import sys

from ..config import analytics_app_path


def run_server(port: int) -> None:
    app_path = analytics_app_path()
    if not app_path.is_file():
        raise FileNotFoundError(f"Streamlit-приложение не найдено: {app_path}")

    from streamlit.web import cli as streamlit_cli

    sys.argv = [
        "streamlit",
        "run",
        str(app_path),
        "--server.address=127.0.0.1",
        f"--server.port={int(port)}",
        "--server.headless=true",
        "--server.fileWatcherType=none",
        "--browser.gatherUsageStats=false",
        "--global.developmentMode=false",
        "--theme.base=dark",
        "--theme.primaryColor=#D8434B",
        "--theme.backgroundColor=#15171A",
        "--theme.secondaryBackgroundColor=#1D2025",
        "--theme.textColor=#F2F3F5",
    ]
    raise SystemExit(streamlit_cli.main())
