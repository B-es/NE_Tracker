$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
dotnet restore (Join-Path $root "src\NE_Tracker\NE_Tracker.csproj")
dotnet publish (Join-Path $root "src\NE_Tracker\NE_Tracker.csproj") `
    -c Release `
    --no-restore `
    -o (Join-Path $root "dist\NE_Tracker-CSharp")
Write-Host "Published to dist\NE_Tracker-CSharp"
