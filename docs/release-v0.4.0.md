# NE_Tracker v0.4.0

## Русский

Трекер сессий и попыток на третьем чекпоинте Ending E в NieR: Automata.

### Что нового

- **NumPad 0 — основная клавиша.** Подтверждение цепочки причин переехало с Enter на NumPad 0.
- **Enter только запускает таймер.** Остановка — NumPad 0; в регистрации Enter больше не участвует.
- **Настройка клавиш.** Новое окно: любое действие можно переназначить, есть сброс к умолчаниям. Настройки хранятся в `%LOCALAPPDATA%\NE_Tracker\hotkeys.ini`.
- **Английский интерфейс.** Кнопка EN/RU в шапке переключает язык на лету; выбор сохраняется в `settings.ini`.
- **Скриншоты** главного окна, истории, аналитики и настройки клавиш добавлены в README.

### Скачать

- `NE_Tracker-v0.4.0-win64.zip` — папка без упаковщика (рекомендуется).
- `NE_Tracker-v0.4.0-win64-single.zip` — один exe.
- SHA-256 — в файлах `*.zip.sha256` рядом с архивами.

### Установка

Распакуйте архив и запустите `NE_Tracker.exe`. Нужен .NET Framework 4.8 (входит в Windows 10/11). SmartScreen может предупредить о неподписанном файле.

### Данные

`%LOCALAPPDATA%\NE_Tracker\` — база, бэкапы и логи. Рядом с exe можно положить пустой `portable.txt`, чтобы хранить данные в папке `data`.

---

## English

Portable session and attempt tracker for the third checkpoint of Ending E in NieR: Automata.

### What's new

- **NumPad 0 is the primary key.** Cause-chain confirmation moved from Enter to NumPad 0.
- **Enter only starts the timer.** Stopping uses NumPad 0; Enter no longer confirms anything.
- **Hotkey settings.** A new window lets you rebind every action and reset to defaults. Bindings live in `%LOCALAPPDATA%\NE_Tracker\hotkeys.ini`.
- **English UI.** The EN/RU button in the header switches the language live and remembers the choice in `settings.ini`.
- **Screenshots** of the main window, history, analytics and hotkey settings are in the README.

### Download

- `NE_Tracker-v0.4.0-win64.zip` — unpacked folder build (recommended).
- `NE_Tracker-v0.4.0-win64-single.zip` — single exe.
- SHA-256 is provided in the `*.zip.sha256` files next to the archives.

### Install

Unpack and run `NE_Tracker.exe`. Requires .NET Framework 4.8 (included in Windows 10/11). SmartScreen may warn about an unsigned file.

### Data

`%LOCALAPPDATA%\NE_Tracker\` stores the database, backups and logs. Put an empty `portable.txt` next to the exe to keep data in the local `data` folder.

### Hotkeys (defaults)

| Key | Action |
|---|---|
| `NumPad 0` | start / stop timer, confirm cause chain |
| `Enter` | start timer only |
| `NumPad 1–4` | stage Р / T / S / ST |
| `NumPad 1–3` | extra lives 0 / 1 / 2 |
| `NumPad 1–3` | causes М / О / Н |
| `Backspace` | remove last cause |
| `NumPad .` | disable global keys |
