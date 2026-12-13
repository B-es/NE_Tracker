# NE_Tracker

Компактный Windows-трекер сессий и попыток на третьем чекпоинте Ending E в NieR: Automata.

**Русский** · [English](README.en.md)

Актуальная версия — **C#/WPF (.NET Framework 4.8)**. Python-версия сохранена только как reference в `archive/python-v0.1.0` и не развивается.

## Скриншоты

| Главное окно | История сессий |
|---|---|
| ![Главное окно](docs/screenshots/main.png) | ![История](docs/screenshots/history.png) |

| Аналитика | Настройка клавиш |
|---|---|
| ![Аналитика](docs/screenshots/analytics.png) | ![Клавиши](docs/screenshots/hotkeys.png) |

## Возможности

- запуск и остановка таймера по `NumPad 0`; `Enter` только запускает таймер;
- `NumPad .` выключает глобальное прослушивание клавиш;
- все горячие клавиши переназначаются в окне «Настройка клавиш»;
- русский и английский интерфейс: одна кнопка-переключатель, её подпись — текущий язык; календарь и формат дат следуют языку;
- регистрация этапа, дополнительных жизней и цепочки причин с NumPad;
- локальная SQLite-база с WAL и транзакциями;
- история сессий и попыток, удаление неактивных сессий;
- автоматическая резервная копия после сессии и ручной экспорт;
- экспорт всех сессий и попыток в CSV для Excel — из главного окна и из истории;
- нативная аналитика на WPF: длительности, этапы, жизни, причины и сравнение сессий;
- тёмная тема, иконки приложения и окон.

## Запуск

Готовые сборки:

- `dist\release\NE_Tracker-v<версия>-win64.zip` — папка с exe и DLL, без упаковщика (рекомендуется, меньше ложных срабатываний антивирусов);
- `dist\release\NE_Tracker-v<версия>-win64-single.zip` — один exe, все зависимости внутри (Costura.Fody).

Нужен **.NET Framework 4.8** — он входит в актуальные Windows 10/11. Python, Streamlit и Node.js не нужны.

Если игра запущена от администратора (например, из-под Steam с повышенными правами), Windows не передаёт нажатия трекеру с обычными правами. На этот случай в окне есть подсказка с кнопкой **«Перезапустить от администратора»**: приложение стартует без UAC, а права поднимаются по кнопке перед игрой.

Данные хранятся в `%LOCALAPPDATA%\NE_Tracker`. Если рядом с `NE_Tracker.exe` лежит файл `portable.txt`, база и бэкапы пишутся в папку `data` рядом с программой.

Нумерация сессий идёт от `id` в SQLite, поэтому после удаления истории счётчик продолжается (пустая история, а следующая сессия — `#7`). Сбросить нумерацию: `python scripts/reset-sessions.py` — скрипт сделает резервную копию базы, удалит сессии и попытки и начнёт счёт с `#1`.

## Сборка

Обычная публикация:

```powershell
.\scripts\build-wpf.ps1
```

Релизные архивы для GitHub Releases (папка и один exe, README и SHA-256):

```powershell
.\scripts\build-release.ps1
```

Архивы и хеши появляются в `dist\release`. Workflow `.github/workflows/release.yml` собирает их по тегу `v*`.

Или вручную:

```powershell
dotnet restore .\src\NE_Tracker\NE_Tracker.csproj
dotnet publish .\src\NE_Tracker\NE_Tracker.csproj -c Release -o .\dist\NE_Tracker-CSharp
```

## Иконка

Исходное изображение положить в `assets/icon-source.png`, затем:

```powershell
python .\scripts\make_icon.py
```

Скрипт создаёт `assets/NE_Tracker.ico` и копирует иконки в `src/NE_Tracker/Assets`.

## Python reference

Архив Python-версии: `archive/python-v0.1.0`. Там сохранены исходники, тесты, Nuitka-скрипт и старое README.

## Тесты

```powershell
dotnet run --project .\tests\NE_Tracker.Smoke\NE_Tracker.Smoke.csproj -c Release
```
