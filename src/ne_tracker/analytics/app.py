from __future__ import annotations

from pathlib import Path

import streamlit as st

from ne_tracker.analytics import charts
from ne_tracker.analytics.data import (
    cause_stats,
    extra_lives_stats,
    filter_frames,
    load_frames,
    overview,
    sequence_stats,
    session_comparison,
    stage_stats,
)
from ne_tracker.config import database_path
from ne_tracker.models import Stage
from ne_tracker.timeutil import format_duration

st.set_page_config(
    page_title="NE_Tracker — аналитика",
    layout="wide",
    initial_sidebar_state="expanded",
)

st.markdown(
    """
    <style>
    .block-container { padding-top: 2rem; padding-bottom: 3rem; }
    div[data-testid="stMetric"] {
        background: #1D2025;
        border: 1px solid #343941;
        border-radius: 10px;
        padding: 12px 14px;
    }
    div[data-testid="stMetricLabel"] { color: #A0A6AF; }
    </style>
    """,
    unsafe_allow_html=True,
)

st.title("NE_Tracker — аналитика")
st.caption("Локальные данные SQLite. Страница только читает базу и не изменяет её.")

path = database_path()
if not Path(path).is_file():
    st.info(
        "База данных ещё не создана. Запустите NE_Tracker и начните первую сессию, "
        "после чего обновите эту страницу."
    )
    st.stop()

frames = load_frames(path)
if frames.sessions.empty:
    st.info("В базе пока нет сессий.")
    st.stop()

sessions = frames.sessions.copy()
sessions["date"] = sessions["started_local"].dt.date
min_date = sessions["date"].min()
max_date = sessions["date"].max()

with st.sidebar:
    st.header("Фильтры")
    if st.button("Обновить данные", width="stretch"):
        st.rerun()

    label_by_id = dict(zip(sessions["session_id"], sessions["session_label"]))
    selected_ids = st.multiselect(
        "Сессии",
        options=list(label_by_id),
        default=list(label_by_id),
        format_func=lambda session_id: label_by_id[session_id],
    )
    date_value = st.date_input(
        "Диапазон дат",
        value=(min_date, max_date),
        min_value=min_date,
        max_value=max_date,
    )
    if isinstance(date_value, (tuple, list)):
        if len(date_value) == 2:
            date_range = (date_value[0], date_value[1])
        elif len(date_value) == 1:
            date_range = (date_value[0], date_value[0])
        else:
            date_range = (min_date, max_date)
    else:
        date_range = (date_value, date_value)

filtered = filter_frames(frames, selected_ids, date_range)
sessions = filtered.sessions
attempts = filtered.attempts

if sessions.empty:
    st.warning("По выбранным фильтрам нет данных.")
    st.stop()

metrics = overview(sessions, attempts)
best_stage = metrics["best_stage"]
best_label = best_stage.label if isinstance(best_stage, Stage) else "—"

columns = st.columns(5)
columns[0].metric("Сессии", metrics["sessions"])
columns[1].metric("Попытки", metrics["attempts"])
columns[2].metric("Суммарное время", format_duration(metrics["total_time_s"]))
columns[3].metric("Средняя сессия", format_duration(metrics["average_session_s"]))
columns[4].metric("Лучший этап", best_label)

if attempts.empty:
    st.info("В выбранных сессиях пока нет сохранённых попыток.")
    with st.expander("Заметки о состоянии"):
        st.dataframe(
            sessions[["session_label", "pre_state", "post_note"]],
            hide_index=True,
            width="stretch",
        )
    st.stop()

stage_data = stage_stats(attempts)
lives_data = extra_lives_stats(attempts)
causes_data = cause_stats(attempts)
sequences = sequence_stats(attempts)
comparison = session_comparison(sessions, attempts)

left, right = st.columns(2)
with left:
    st.plotly_chart(charts.progression_figure(attempts), width="stretch")
with right:
    st.plotly_chart(charts.duration_figure(attempts), width="stretch")

left, right = st.columns(2)
with left:
    st.plotly_chart(charts.stage_figure(stage_data), width="stretch")
    st.dataframe(
        stage_data[["stage_label", "exact", "exact_share", "reached", "reached_share"]].rename(
            columns={
                "stage_label": "Этап",
                "exact": "Завершил",
                "exact_share": "Доля завершений",
                "reached": "Достиг или позже",
                "reached_share": "Доля достижений",
            }
        ).style.format({"Доля завершений": "{:.1%}", "Доля достижений": "{:.1%}"}),
        hide_index=True,
        width="stretch",
    )
with right:
    st.plotly_chart(charts.lives_figure(lives_data), width="stretch")
    st.dataframe(
        lives_data.rename(
            columns={"extra_lives": "Доп. жизни", "count": "Попыток", "share": "Доля"}
        ).style.format({"Доля": "{:.1%}"}),
        hide_index=True,
        width="stretch",
    )

left, right = st.columns(2)
with left:
    st.plotly_chart(charts.causes_figure(causes_data), width="stretch")
    st.dataframe(
        causes_data.rename(
            columns={"label": "Причина", "count": "Количество", "share": "Доля"}
        )[["Причина", "Количество", "Доля"]].style.format({"Доля": "{:.1%}"}),
        hide_index=True,
        width="stretch",
    )
with right:
    st.subheader("Последовательности причин")
    st.dataframe(
        sequences.rename(columns={"sequence": "Последовательность", "count": "Попыток"}),
        hide_index=True,
        width="stretch",
    )
    st.caption("Последовательности показаны ровно в порядке ввода; «—» означает пустую цепочку.")

st.subheader("Сравнение сессий")
comparison_display = comparison.rename(
    columns={
        "session": "Сессия",
        "attempts": "Попыток",
        "late_share": "Доля S/ST",
        "average_lives": "Средние доп. жизни",
        "average_duration_s": "Средняя длительность, с",
        "pre_state": "Состояние до игры",
        "post_note": "Итоговая заметка",
    }
)[
    [
        "Сессия",
        "Попыток",
        "Доля S/ST",
        "Средние доп. жизни",
        "Средняя длительность, с",
        "Состояние до игры",
        "Итоговая заметка",
    ]
]
st.dataframe(
    comparison_display.style.format({"Доля S/ST": "{:.1%}"}),
    hide_index=True,
    width="stretch",
)

st.subheader("Длительность по этапам")
st.plotly_chart(charts.duration_by_stage_figure(attempts), width="stretch")

with st.expander("Все попытки"):
    st.dataframe(
        attempts[
            [
                "session_label",
                "attempt_number",
                "stage_label",
                "extra_lives",
                "cause_sequence",
                "duration_s",
            ]
        ].rename(
            columns={
                "session_label": "Сессия",
                "attempt_number": "№",
                "stage_label": "Этап",
                "extra_lives": "Доп. жизни",
                "cause_sequence": "Причины",
                "duration_s": "Длительность, с",
            }
        ),
        hide_index=True,
        width="stretch",
    )
