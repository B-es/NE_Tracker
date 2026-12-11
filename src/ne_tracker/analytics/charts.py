from __future__ import annotations

import pandas as pd
import plotly.graph_objects as go

from ..theme import COLORS

STAGE_TICKS = {"P": "Р", "T": "T", "S": "S", "ST": "ST"}


def _layout(title: str, *, height: int = 340) -> dict:
    return {
        "title": {"text": title, "font": {"size": 15, "color": COLORS["text"]}},
        "height": height,
        "paper_bgcolor": COLORS["base"],
        "plot_bgcolor": COLORS["base"],
        "font": {"color": COLORS["muted"], "family": "Segoe UI"},
        "xaxis": {"gridcolor": COLORS["border"], "zerolinecolor": COLORS["border"]},
        "yaxis": {"gridcolor": COLORS["border"], "zerolinecolor": COLORS["border"]},
        "margin": {"l": 46, "r": 18, "t": 52, "b": 42},
        "hoverlabel": {"bgcolor": COLORS["raised"], "font_color": COLORS["text"]},
    }


def progression_figure(attempts: pd.DataFrame) -> go.Figure:
    figure = go.Figure()
    if not attempts.empty:
        for session_id, group in attempts.groupby("session_id", sort=True):
            label = str(group["session_label"].iloc[0])
            figure.add_trace(
                go.Scatter(
                    x=group["attempt_number"],
                    y=group["stage_rank"],
                    mode="lines+markers",
                    name=label,
                    line={"width": 2},
                    marker={"size": 7},
                    hovertemplate="Попытка %{x}<br>Этап: %{customdata}<extra></extra>",
                    customdata=group["stage_label"],
                )
            )
    figure.update_layout(**_layout("Динамика этапов по попыткам"))
    figure.update_yaxes(
        tickmode="array",
        tickvals=[1, 2, 3, 4],
        ticktext=["Р", "T", "S", "ST"],
        range=[0.5, 4.5],
    )
    figure.update_xaxes(title="Номер попытки")
    return figure


def stage_figure(stats: pd.DataFrame) -> go.Figure:
    figure = go.Figure(
        [
            go.Bar(
                name="Завершил на этапе",
                x=stats["stage_label"],
                y=stats["exact"],
                marker_color=COLORS["accent"],
            ),
            go.Bar(
                name="Достиг этапа или позже",
                x=stats["stage_label"],
                y=stats["reached"],
                marker_color=COLORS["muted"],
            ),
        ]
    )
    figure.update_layout(**_layout("Достижение этапов"), barmode="group")
    figure.update_xaxes(title="Этап")
    figure.update_yaxes(title="Попыток", rangemode="tozero")
    return figure


def lives_figure(stats: pd.DataFrame) -> go.Figure:
    figure = go.Figure(
        go.Bar(
            x=stats["extra_lives"].astype(str),
            y=stats["count"],
            marker_color=COLORS["accent"],
            text=stats["count"],
            textposition="outside",
        )
    )
    figure.update_layout(**_layout("Дополнительные жизни при входе", height=300))
    figure.update_xaxes(title="Дополнительные жизни")
    figure.update_yaxes(title="Попыток", rangemode="tozero")
    return figure


def causes_figure(stats: pd.DataFrame) -> go.Figure:
    figure = go.Figure(
        go.Bar(
            x=stats["label"],
            y=stats["count"],
            marker_color=COLORS["accent"],
            text=stats["count"],
            textposition="outside",
        )
    )
    figure.update_layout(**_layout("Причины потери жизней", height=300))
    figure.update_xaxes(title="Причина")
    figure.update_yaxes(title="Количество", rangemode="tozero")
    return figure


def duration_figure(attempts: pd.DataFrame) -> go.Figure:
    figure = go.Figure()
    if not attempts.empty:
        for session_id, group in attempts.groupby("session_id", sort=True):
            figure.add_trace(
                go.Scatter(
                    x=group["attempt_number"],
                    y=group["duration_s"] / 60,
                    mode="lines+markers",
                    name=str(group["session_label"].iloc[0]),
                    line={"width": 2},
                    marker={"size": 6},
                    hovertemplate="Попытка %{x}<br>%{y:.2f} мин<extra></extra>",
                )
            )
    figure.update_layout(**_layout("Продолжительность попыток"))
    figure.update_xaxes(title="Номер попытки")
    figure.update_yaxes(title="Минуты", rangemode="tozero")
    return figure


def duration_by_stage_figure(attempts: pd.DataFrame) -> go.Figure:
    figure = go.Figure()
    if not attempts.empty:
        for stage in ["P", "T", "S", "ST"]:
            group = attempts[attempts["stage"] == stage]
            if group.empty:
                continue
            figure.add_trace(
                go.Box(
                    y=group["duration_s"] / 60,
                    name=STAGE_TICKS[stage],
                    marker_color=COLORS["accent"],
                    boxpoints="all",
                    jitter=0.35,
                    pointpos=0,
                )
            )
    figure.update_layout(**_layout("Длительность по достигнутому этапу"))
    figure.update_yaxes(title="Минуты", rangemode="tozero")
    return figure
