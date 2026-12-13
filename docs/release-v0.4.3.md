# NE_Tracker v0.4.3

## Русский

Горячие клавиши работают в игре, запуск с правами администратора — по кнопке, подсказки стали читаемыми.

### Что нового

- **Перехват клавиш переведён на Raw Input.** Раньше использовался `RegisterHotKey`, и полноэкранная игра часто забирала нажатия себе. Теперь трекер получает клавиши независимо от того, какое окно в фокусе; автоповтор удержания по-прежнему гасится.
- **Кнопка «Перезапустить от администратора».** Если игра запущена от администратора (например, из-под Steam с повышенными правами), Windows не передаёт нажатия приложению с меньшими правами. В таком случае в окне появляется подсказка с кнопкой: трекер стартует без UAC, а права поднимаются по нажатию. Когда права уже есть, подсказка скрыта.
- **Подсказки при наведении стали видимыми:** тёмно-серый фон `#222329` из палитры, белый текст `#EAE8E6`, рамка и перенос длинных строк. Раньше тултип рисовался системной темой и сливался с окном.
- **Скрипт `scripts/reset-sessions.py`** — удаляет сессии и попытки и обнуляет `sqlite_sequence`, чтобы нумерация снова начиналась с `#1` (делает резервную копию базы).

### Проверка

- `dotnet build` — без ошибок и предупреждений;
- UI-smoke: подпись кнопки языка (в дереве и по пикселям), календарь на языке интерфейса, зазор хоткей-кнопок, подписи графиков, цвета тултипа, видимость подсказки про администратора;
- запуск собранного exe проверен: слушатель Raw Input стартует и останавливается.

### Скачать

- `NE_Tracker-v0.4.3-win64.zip` — папка без упаковщика (рекомендуется);
- `NE_Tracker-v0.4.3-win64-single.zip` — один exe;
- SHA-256 — в `*.zip.sha256` рядом с архивами.

Данные хранятся в `%LOCALAPPDATA%\NE_Tracker`; `portable.txt` рядом с exe включает портативный режим.

---

## English

Hotkeys work while the game is focused, administrator rights are raised on demand, and hover hints are readable.

### What's new

- **Key capture moved to Raw Input.** The app used `RegisterHotKey`, and a fullscreen game often took the keystrokes for itself. The tracker now receives keys no matter which window has focus, and key auto-repeat is still suppressed.
- **"Restart as administrator" button.** When a game runs elevated (for example from an elevated Steam), Windows does not pass keystrokes to a lower-privilege process. The window then shows a hint with a button: the tracker starts without UAC and raises its rights on click. The hint is hidden when the app already has the rights.
- **Hover hints are visible now:** the dark grey `#222329` surface from the palette, white `#EAE8E6` text, a border and word wrapping. Previously the tooltip used the system theme and blended into the window.
- **`scripts/reset-sessions.py`** removes sessions and attempts and resets `sqlite_sequence`, so numbering starts at `#1` again (it keeps a database backup first).

### Verification

- `dotnet build` — no errors or warnings;
- UI smoke: the language toggle caption (visual tree and pixels), the localized calendar, the hotkey button gap, chart labels, tooltip colors and the visibility of the administrator hint;
- the published exe was launched and the Raw Input listener started and stopped.

### Download

- `NE_Tracker-v0.4.3-win64.zip` — folder build without a packer (recommended);
- `NE_Tracker-v0.4.3-win64-single.zip` — one exe;
- SHA-256 in `*.zip.sha256` next to the archives.

Data lives in `%LOCALAPPDATA%\NE_Tracker`; an empty `portable.txt` next to the exe enables portable mode.
