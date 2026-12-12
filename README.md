# NE_Tracker

Компактный Windows-трекер сессий и попыток на третьем чекпоинте Ending E в NieR: Automata.

Актуальная версия — **C#/WPF (.NET Framework 4.8)**. Python-версия сохранена только как reference в `archive/python-v0.1.0` и не развивается.

## Возможности

- запуск и остановка таймера по `NumPad 0` или `Enter`;
- `NumPad .` выключает глобальное прослушивание клавиш;
- регистрация этапа, дополнительных жизней и цепочки причин с NumPad;
- локальная SQLite-база с WAL и транзакциями;
- история сессий и попыток, удаление неактивных сессий;
- автоматическая резервная копия после сессии и ручной экспорт;
- нативная аналитика на WPF: длительности, этапы, жизни, причины и сравнение сессий;
- тёмная тема, иконки приложения и окон.

## Запуск

Готовая сборка: `dist\NE_Tracker-CSharp\NE_Tracker.exe`.

Нужен **.NET Framework 4.8** — он входит в актуальные Windows 10/11. Python, Streamlit и Node.js не нужны.

## Сборка

```powershell
.\scripts\build-wpf.ps1
```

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
