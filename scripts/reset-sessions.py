"""Сбрасывает нумерацию сессий в базе NE_Tracker.

SQLite хранит последний выданный AUTOINCREMENT в таблице sqlite_sequence,
поэтому после удаления сессий нумерация продолжается (#7 при пустой истории).
Скрипт удаляет сессии и попытки, обнуляет счётчики и оставляет резервную
копию базы рядом с файлом.

Запуск:
    python scripts/reset-sessions.py
    python scripts/reset-sessions.py --db "D:\\data\\ne_tracker.db" --yes
"""

import argparse
import datetime
import os
import shutil
import sqlite3
import sys


def default_db_path() -> str:
    base = os.environ.get("LOCALAPPDATA") or os.path.expanduser("~")
    return os.path.join(base, "NE_Tracker", "ne_tracker.db")


def main() -> int:
    parser = argparse.ArgumentParser(description="Обнулить нумерацию сессий NE_Tracker")
    parser.add_argument("--db", default=None, help="путь к ne_tracker.db")
    parser.add_argument("--yes", action="store_true", help="без подтверждения")
    args = parser.parse_args()

    path = args.db or default_db_path()

    if not os.path.exists(path):
        print(f"Файл базы не найден: {path}")
        return 1

    if os.path.exists(path + "-wal") and os.path.getsize(path + "-wal") > 0:
        print("База ещё используется приложением. Закрой NE_Tracker и повтори.")
        return 1

    if not args.yes:
        answer = input(f"Удалить все сессии и попытки из {path}? [y/N] ")
        if answer.strip().lower() not in {"y", "yes", "да", "д"}:
            print("Отменено.")
            return 0

    backup = f"{path}.backup-{datetime.datetime.now():%Y%m%d-%H%M%S}"
    shutil.copy2(path, backup)

    try:
        connection = sqlite3.connect(path)
        with connection:
            connection.execute("DELETE FROM attempts")
            connection.execute("DELETE FROM sessions")
            connection.execute(
                "DELETE FROM sqlite_sequence WHERE name IN ('sessions', 'attempts')"
            )
        connection.close()
    except sqlite3.Error as error:
        print(f"Не удалось обновить базу: {error}")
        return 1

    print(f"Готово: сессии и попытки удалены, нумерация начнётся с #1.")
    print(f"Резервная копия: {backup}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
