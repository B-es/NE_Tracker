# NE_Tracker v0.4.4

## Русский

Полная выгрузка в CSV и корректное кольцо таймера.

### Что нового

- **CSV выгружает все данные.** В экспорт добавлены колонки `Состояние до` (что было перед сессией), `Примечание` (итог сессии) и `Сохранено` (когда записана попытка). Теперь в файле все поля сессии и попытки, которые хранятся в базе.
- **Кольцо таймера больше не «сходит с ума» после половины шкалы.** Раньше дуга всегда рисовалась как малая, поэтому после 150 секунд из 300 она уходила внутрь круга. Теперь при прогрессе больше 180° рисуется большая дуга, и кольцо идёт по окружности до полного круга.

### Проверка

- `dotnet build` — без ошибок и предупреждений;
- UI-smoke: экспорт CSV проверяет 13 колонок и значения в новых полях; кольцо рендерится в растр и проверяется по пикселям — при 270° подсветка доходит до левой точки окружности и не закрашивает верхний левый квадрант, при 90° горит только правая точка.

### Скачать

- `NE_Tracker-v0.4.4-win64.zip` — папка без упаковщика (рекомендуется);
- `NE_Tracker-v0.4.4-win64-single.zip` — один exe;
- SHA-256 — в `*.zip.sha256` рядом с архивами.

Данные хранятся в `%LOCALAPPDATA%\NE_Tracker`; `portable.txt` рядом с exe включает портативный режим.

---

## English

Full CSV export and a timer ring that stays on its circle.

### What's new

- **The CSV export contains every field.** New columns: `Состояние до` (the state entered before the session), `Примечание` (the session result) and `Сохранено` (when the attempt was saved). The file now carries every session and attempt value stored in the database.
- **The timer ring no longer breaks after half of the scale.** The arc was always drawn as the small one, so past 150 of 300 seconds it cut inside the circle. With progress beyond 180° the large arc is used now and the ring follows the circumference up to a full circle.

### Verification

- `dotnet build` — no errors or warnings;
- UI smoke: the CSV export is checked for 13 columns and the new values; the ring is rendered to a bitmap and checked by pixels — at 270° the accent reaches the left point of the circle and does not paint the upper-left quadrant, at 90° only the right point is lit.

### Download

- `NE_Tracker-v0.4.4-win64.zip` — folder build without a packer (recommended);
- `NE_Tracker-v0.4.4-win64-single.zip` — one exe;
- SHA-256 in `*.zip.sha256` next to the archives.

Data lives in `%LOCALAPPDATA%\NE_Tracker`; an empty `portable.txt` next to the exe enables portable mode.
