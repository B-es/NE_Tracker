from __future__ import annotations

from PySide6.QtGui import QFont
from PySide6.QtWidgets import QApplication

COLORS = {
    "base": "#15171A",
    "surface": "#1D2025",
    "raised": "#24282E",
    "text": "#F2F3F5",
    "muted": "#A0A6AF",
    "accent": "#D8434B",
    "accent_hover": "#E65A62",
    "border": "#343941",
    "success": "#75A982",
    "warning": "#C59B5B",
}

QSS = """
* {
    font-family: "Segoe UI", "Segoe UI Variable", sans-serif;
    color: #F2F3F5;
    font-size: 13px;
}
QMainWindow, QDialog, QWidget {
    background: #15171A;
}
QFrame#panel {
    background: #1D2025;
    border: 1px solid #343941;
    border-radius: 12px;
}
QFrame#subtlePanel {
    background: #1D2025;
    border: 1px solid #2B3037;
    border-radius: 10px;
}
QFrame#subtlePanel[current="true"] {
    background: #24282E;
    border: 1px solid #D8434B;
}
QLabel {
    background: transparent;
}
QLabel#eyebrow {
    color: #A0A6AF;
    font-size: 11px;
    font-weight: 600;
    letter-spacing: 1px;
}
QLabel#title {
    font-size: 16px;
    font-weight: 650;
}
QLabel#session {
    color: #A0A6AF;
    font-size: 12px;
}
QLabel#timer {
    font-family: "Cascadia Mono", "Consolas", monospace;
    font-size: 40px;
    font-weight: 700;
    letter-spacing: 1px;
}
QLabel#timerRunning {
    color: #E65A62;
}
QLabel#timerStopped {
    color: #F2F3F5;
}
QLabel#state {
    color: #A0A6AF;
    font-size: 12px;
    font-weight: 600;
}
QLabel#stateActive {
    color: #E65A62;
    font-size: 12px;
    font-weight: 700;
}
QLabel#hint {
    color: #858D97;
    font-size: 11px;
}
QLabel#error {
    color: #E28A8F;
    font-size: 12px;
}
QLabel#success {
    color: #75A982;
    font-size: 12px;
}
QLabel#chain {
    font-family: "Cascadia Mono", "Consolas", monospace;
    font-size: 22px;
    font-weight: 650;
    color: #F2F3F5;
}
QLabel#chainPending {
    color: #C59B5B;
}
QLabel#chainConfirmed {
    color: #75A982;
}
QPushButton {
    background: #24282E;
    border: 1px solid #3A4048;
    border-radius: 7px;
    padding: 7px 11px;
    min-height: 18px;
}
QPushButton:hover {
    background: #2D323A;
    border-color: #4A515A;
}
QPushButton:pressed {
    background: #1F2329;
}
QPushButton:disabled {
    color: #6F7680;
    background: #1D2025;
    border-color: #2C3138;
}
QPushButton#primary {
    background: #D8434B;
    border-color: #D8434B;
    color: #FFFFFF;
    font-weight: 650;
}
QPushButton#primary:hover {
    background: #E65A62;
    border-color: #E65A62;
}
QPushButton#primary:disabled {
    background: #542B2F;
    border-color: #542B2F;
    color: #A78A8C;
}
QPushButton#quiet {
    background: transparent;
    border-color: transparent;
    color: #A0A6AF;
    padding: 4px 6px;
}
QPushButton#quiet:hover {
    color: #F2F3F5;
    background: #24282E;
}
QPushButton#choice {
    min-width: 46px;
    min-height: 30px;
    font-weight: 650;
}
QPushButton#choice:checked {
    background: #D8434B;
    border-color: #E65A62;
    color: #FFFFFF;
}
QPushButton#listener:checked {
    background: #24362A;
    border-color: #75A982;
    color: #9DD0A9;
}
QPushButton#analytics[serverState="running"] {
    background: #24362A;
    border-color: #75A982;
    color: #9DD0A9;
}
QPushButton#analytics[serverState="error"] {
    background: #3A2426;
    border-color: #B95158;
    color: #E7A0A4;
}
QLineEdit, QTextEdit, QDateTimeEdit, QComboBox {
    background: #1D2025;
    border: 1px solid #3A4048;
    border-radius: 7px;
    padding: 6px;
    selection-background-color: #D8434B;
}
QLineEdit:focus, QTextEdit:focus, QDateTimeEdit:focus, QComboBox:focus {
    border-color: #D8434B;
}
QTableWidget {
    background: #1D2025;
    alternate-background-color: #20242A;
    border: 1px solid #343941;
    border-radius: 8px;
    gridline-color: #343941;
    selection-background-color: #3A2A2D;
}
QHeaderView::section {
    background: #24282E;
    color: #A0A6AF;
    border: 0;
    border-bottom: 1px solid #343941;
    padding: 6px;
    font-weight: 600;
}
QScrollBar:vertical {
    background: #15171A;
    width: 10px;
    margin: 2px;
}
QScrollBar::handle:vertical {
    background: #3A4048;
    min-height: 24px;
    border-radius: 4px;
}
QScrollBar::add-line:vertical, QScrollBar::sub-line:vertical {
    height: 0;
}
QToolTip {
    background: #24282E;
    color: #F2F3F5;
    border: 1px solid #4A515A;
    padding: 5px;
}
"""


def apply_theme(app: QApplication) -> None:
    app.setStyle("Fusion")
    app.setFont(QFont("Segoe UI", 9))
    app.setStyleSheet(QSS)
