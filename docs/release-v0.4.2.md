# NE_Tracker v0.4.2

## Русский

Одна кнопка языка, локализованный календарь и английские коды этапов.

### Что нового

- **Одна кнопка переключения языка.** Подпись — текущий язык: `RU` при русском интерфейсе, `EN` при английском. Клик сразу переключает и интерфейс, и подпись. Кнопка привязана к состоянию языка, поэтому локализация больше не может вернуть старое значение.
- **Аналитика перерисовывается при смене языка.** Подписи графиков (этапы, причины, легенда) больше не остаются на прежнем языке после переключения на открытом окне.
- **Английский первый этап — `H`.** В английском интерфейсе этапы отображаются как `H/T/S/ST`, причины — `M/O/N`; в русском остаются `Р/T/S/ST` и `М/О/Н`. В базе по-прежнему хранятся коды `P/T/S/ST` и `M/O/N`.
- **Календарь на языке интерфейса.** Месяцы и дни недели переводятся вместе с интерфейсом, формат даты — `15/11/2026` в английском и `15.11.2026` в русском.
- **Отступ между «Клавиши выкл» и «Настройка клавиш»** — кнопки больше не слипаются.
- **Версия в заголовке окна** — «NE_Tracker 0.4.2», сразу видно, какая сборка запущена.

### Проверка

- `dotnet build` — без ошибок и предупреждений;
- UI-smoke проверяет подпись кнопки и в визуальном дереве, и по пикселям (`RU → EN → RU`), календарь (`November 2026` / `Ноябрь 2026`), зазор кнопок 8 px и подписи графиков (`H/T/S/ST` и `M/O/N` в английском).

### Скачать

- `NE_Tracker-v0.4.2-win64.zip` — папка без упаковщика (рекомендуется);
- `NE_Tracker-v0.4.2-win64-single.zip` — один exe;
- SHA-256 — в `*.zip.sha256` рядом с архивами.

Данные хранятся в `%LOCALAPPDATA%\NE_Tracker`; `portable.txt` рядом с exe включает портативный режим.

---

## English

One language toggle, a localized calendar and English stage codes.

### What's new

- **A single language toggle.** Its caption is the active language: `RU` in Russian, `EN` in English. One click switches both the interface and the caption. The button is bound to the language state, so the localization pass can no longer overwrite it.
- **Analytics repaints on a language switch.** Chart labels (stages, causes, legend) no longer stay in the previous language when the window is already open.
- **The English first stage is `H`.** The English UI shows stages as `H/T/S/ST` and causes as `M/O/N`; Russian keeps `Р/T/S/ST` and `М/О/Н`. The database still stores `P/T/S/ST` and `M/O/N`.
- **The calendar follows the interface language.** Month names and weekdays are translated together with the UI, and the date format is `15/11/2026` in English and `15.11.2026` in Russian.
- **A gap between "Keys off" and "Configure keys"** so the buttons no longer stick together.
- **The version is shown in the window title** — "NE_Tracker 0.4.2" tells you which build is running.

### Verification

- `dotnet build` — no errors or warnings;
- UI smoke checks the toggle caption in the visual tree and by pixels (`RU → EN → RU`), the calendar (`November 2026` / `Ноябрь 2026`), the 8 px gap between the hotkey buttons and the chart labels (`H/T/S/ST` and `M/O/N` in English).

### Download

- `NE_Tracker-v0.4.2-win64.zip` — folder build without a packer (recommended);
- `NE_Tracker-v0.4.2-win64-single.zip` — one exe;
- SHA-256 in `*.zip.sha256` next to the archives.

Data lives in `%LOCALAPPDATA%\NE_Tracker`; an empty `portable.txt` next to the exe enables portable mode.
