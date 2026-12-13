# NE_Tracker v0.4.1

## Русский

Полностью переведённый интерфейс, отдельные кнопки RU/EN и экспорт CSV прямо из истории.

### Что нового

- **Кнопки RU и EN разделены.** Активный язык подсвечен, подпись больше не может «застрять»: одна кнопка — один язык.
- **Английская локализация доведена до конца:** главное окно, история, аналитика, таблицы, KPI, виджеты, календарь, окно настройки клавиш и сообщения.
- **Этапы и причины на латинице в EN:** `P/T/S/ST` и `M/O/N`; в русском остаются `Р/T/S/ST` и `М/О/Н`.
- **Экспорт CSV в истории:** отдельная кнопка рядом с «Экспорт» и «Закрыть».
- Сообщения об экспорте и ошибках локализованы.
- Обновлены скриншоты в README (отдельные наборы для RU и EN) и оба README.

### Проверка

- `dotnet build` — без ошибок;
- UI-smoke проверяет переключение RU→EN→RU, отсутствие кириллицы в истории и аналитике на английском, наличие кнопки `Export CSV`, горячие клавиши и графики.

### Скачать

- `NE_Tracker-v0.4.1-win64.zip` — папка без упаковщика (рекомендуется);
- `NE_Tracker-v0.4.1-win64-single.zip` — один exe;
- SHA-256 — в `*.zip.sha256` рядом с архивами.

Данные хранятся в `%LOCALAPPDATA%\NE_Tracker`; `portable.txt` рядом с exe включает портативный режим.

---

## English

Fully translated interface, separate RU/EN buttons and CSV export right from the history window.

### What's new

- **RU and EN are separate buttons.** The active language is highlighted, so the label can no longer get stuck: one button, one language.
- **English localization is complete:** main window, history, analytics, tables, KPI, widgets, calendar, hotkey settings and messages.
- **Latin stage and cause codes in EN:** `P/T/S/ST` and `M/O/N`; Russian keeps `Р/T/S/ST` and `М/О/Н`.
- **CSV export in History:** a dedicated button next to Export and Close.
- Export success and error messages are localized.
- README screenshots refreshed (separate RU and EN sets) and both READMEs updated.

### Verification

- `dotnet build` — no errors;
- UI smoke checks RU→EN→RU switching, absence of Cyrillic in English history and analytics, the `Export CSV` button, hotkeys and charts.

### Download

- `NE_Tracker-v0.4.1-win64.zip` — unpacked folder build (recommended);
- `NE_Tracker-v0.4.1-win64-single.zip` — single exe;
- SHA-256 is provided in `*.zip.sha256` files next to the archives.

Data lives in `%LOCALAPPDATA%\NE_Tracker`; an empty `portable.txt` next to the exe enables portable mode.
