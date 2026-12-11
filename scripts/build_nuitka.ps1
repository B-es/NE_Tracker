param(
    [switch]$UseMinGW
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
Set-Location $root

$python = Join-Path $root ".venv\Scripts\python.exe"
if (-not (Test-Path $python)) {
    $python = "python"
}

$arguments = @(
    "-m", "nuitka",
    "--mode=standalone",
    "--assume-yes-for-downloads",
    "--enable-plugin=pyside6",
    "--windows-console-mode=disable",
    "--include-package=ne_tracker",
    "--include-package-data=ne_tracker",
    "--include-package=streamlit",
    "--include-package-data=streamlit",
    "--nofollow-import-to=altair",
    "--nofollow-import-to=streamlit.testing",
    "--include-package-data=plotly",
    "--include-data-files=src/ne_tracker/analytics/app.py=analytics_app/app.py",
    "--include-data-dir=.streamlit=.streamlit",
    "--output-dir=dist",
    "--output-filename=NE_Tracker.exe",
    "--company-name=NE_Tracker",
    "--product-name=NE_Tracker",
    "--file-version=0.1.0",
    "--product-version=0.1.0"
)

if ($UseMinGW) {
    $arguments += "--mingw64"
}

$arguments += "run_ne_tracker.py"

& $python @arguments
if ($LASTEXITCODE -ne 0) {
    throw "Nuitka build failed with exit code $LASTEXITCODE"
}

$distRoot = Join-Path $root "dist"
$builtDist = Get-ChildItem $distRoot -Directory -Filter "*.dist" -ErrorAction SilentlyContinue |
    Sort-Object LastWriteTime -Descending |
    Select-Object -First 1

if ($builtDist) {
    $target = Join-Path $distRoot "NE_Tracker"
    if (Test-Path $target) {
        Remove-Item $target -Recurse -Force
    }
    Move-Item $builtDist.FullName $target
    Write-Host "Build complete: $target"
} else {
    Write-Host "Build complete: $distRoot"
}
