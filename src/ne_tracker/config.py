from __future__ import annotations

import os
import sys
from pathlib import Path

APP_NAME = "NE_Tracker"


def is_compiled() -> bool:
    """Return True inside a Nuitka or PyInstaller build."""
    main_module = sys.modules.get("__main__")
    return bool(
        getattr(sys, "frozen", False)
        or getattr(sys, "compiled", False)
        or "__compiled__" in globals()
        or (main_module is not None and "__compiled__" in vars(main_module))
    )


def data_dir() -> Path:
    override = os.environ.get("NE_TRACKER_DATA_DIR")
    if override:
        return Path(override).expanduser().resolve()
    local_app_data = os.environ.get("LOCALAPPDATA")
    base = Path(local_app_data) if local_app_data else Path.home() / "AppData" / "Local"
    return base / APP_NAME


def database_path() -> Path:
    override = os.environ.get("NE_TRACKER_DB")
    if override:
        return Path(override).expanduser().resolve()
    return data_dir() / "ne_tracker.db"


def logs_dir() -> Path:
    return data_dir() / "logs"


def backups_dir() -> Path:
    return data_dir() / "backups"


def analytics_app_path() -> Path:
    """Locate the physical Streamlit script both in source and Nuitka layouts."""
    if is_compiled():
        beside_exe = Path(sys.executable).resolve().parent / "analytics_app" / "app.py"
        if beside_exe.is_file():
            return beside_exe
    return Path(__file__).resolve().parent / "analytics" / "app.py"
