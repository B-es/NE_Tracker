# NE_Tracker — Python reference (архив)

> Архив Python-версии `0.1.0`. Она сохранена как рабочий reference и не развивается.
> Актуальная версия приложения — C#/WPF в корне репозитория.

Компактное Windows-приложение для учёта сессий и попыток прохождения Ending E в NieR: Automata.

## Стек

- Python 3.11+
- PySide6-Essentials
- SQLite
- Streamlit + Plotly для аналитики
- Nuitka standalone для поставки

## Установка для разработки

```powershell
python -m venv .venv
.\.venv\Scripts\Activate.ps1
python -m pip install -e ".[dev]"
```

Запуск:

```powershell
python -m ne_tracker
```

База данных по умолчанию: `%LOCALAPPDATA%\NE_Tracker\ne_tracker.db`.
Для тестов или восстановления путь можно переопределить:

```powershell
$env:NE_TRACKER_DB = "C:\temp\ne_tracker.db"
python -m ne_tracker --db "C:\temp\ne_tracker.db"
```

## Управление

| Клавиша | Игровой режим | Регистрация |
|---|---|---|
| NumPad 0 | Старт / стоп таймера | Игнорируется |
| NumPad 1–4 | — | Выбор этапа |
| NumPad 1–3 | — | Жизни / причины |
| Enter (любой) | Старт / стоп таймера | Подтвердить цепочку, затем сохранить |
| Backspace | — | Удалить последнюю причину |

Обе клавиши Enter работают одинаково: в игровом режиме запускают и останавливают таймер, в регистрации подтверждают цепочку и сохраняют попытку. Глобальное прослушивание можно отключить кнопкой «Клавиши».

Аналитика запускается кнопкой «Аналитика» в главном окне. Приложение поднимает Streamlit на свободном loopback-порту, ждёт `/_stcore/health` и открывает браузер. Сервер завершается вместе с приложением.

## Проверки

```powershell
pytest
```

## Nuitka standalone

Onefile не используется. Сборка создаёт папку с `NE_Tracker.exe` и зависимостями; запуск не требует распаковки во временный каталог.

```powershell
.\scripts\build_nuitka.ps1
```

Если Nuitka не находит MSVC, можно разрешить MinGW-сборку:

```powershell
.\scripts\build_nuitka.ps1 -UseMinGW
```

Готовая папка: `dist\NE_Tracker`; внутри находится `NE_Tracker.exe`. Onefile не используется. Streamlit, pandas, Plotly и данные Streamlit включаются в standalone, поэтому папка будет крупной — это осознанный выбор в пользу быстрого запуска и встроенной аналитики.

Если Nuitka останавливается на `FATAL: Failed to download ...depends22_x64.zip`, положите официальный архив Dependency Walker в `%LOCALAPPDATA%\Nuitka\Nuitka\Cache\downloads\depends\x86_64\depends22_x64.zip` и повторите сборку. Официальный сайт Dependency Walker периодически недоступен; архивная копия: `https://web.archive.org/web/2024id_/http://www.dependencywalker.com/depends22_x64.zip` (SHA-256 `35db68a613874a2e8c1422eb0ea7861f825fc71717d46dabf1f249ce9634b4f1`).

## Резервные копии

После завершения сессии автоматически создаётся копия в `%LOCALAPPDATA%\NE_Tracker\backups`. Ручной экспорт доступен из приложения. Удаление сессии не переписывает старые копии.

## Ограничения

- Приложение не читает состояние игры; все результаты вводятся вручную.
- Незавершённая попытка при аварийном закрытии не сохраняется. Гарантия сохранности относится к уже подтверждённым попыткам.
- Сеть не используется; Streamlit слушает только `127.0.0.1`.
