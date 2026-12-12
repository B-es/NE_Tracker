param(
    [switch]$SkipPublish
)

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root "src\NE_Tracker\NE_Tracker.csproj"
$readmeTemplate = Join-Path $root "packaging\README.txt"
$publishDir = Join-Path $root "dist\NE_Tracker-CSharp"

[xml]$projectXml = Get-Content $project
$version = $projectXml.Project.PropertyGroup.Version |
    Where-Object { $_ } |
    Select-Object -First 1

if (-not $version) {
    throw "Не удалось прочитать Version из $project"
}

if (-not $SkipPublish) {
    dotnet publish $project -c Release -o $publishDir
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet publish завершился с ошибкой"
    }
}

$exe = Join-Path $publishDir "NE_Tracker.exe"

if (-not (Test-Path $exe)) {
    throw "Не найден $exe"
}

$strayDlls = Get-ChildItem $publishDir -File -Filter *.dll

if ($strayDlls) {
    throw "Сборка не одностраничная, рядом остались DLL: $($strayDlls.Name -join ', ')"
}

$releaseDir = Join-Path $root "dist\release"
$stage = Join-Path $releaseDir "NE_Tracker-v$version-win64"

if (Test-Path $stage) {
    Remove-Item $stage -Recurse -Force
}

New-Item -ItemType Directory -Path $stage -Force | Out-Null
Copy-Item $exe (Join-Path $stage "NE_Tracker.exe")

$readme = (Get-Content $readmeTemplate -Raw).Replace("{{VERSION}}", $version)
Set-Content -Path (Join-Path $stage "README.txt") -Value $readme -Encoding UTF8

$zip = Join-Path $releaseDir "NE_Tracker-v$version-win64.zip"

if (Test-Path $zip) {
    Remove-Item $zip -Force
}

Compress-Archive -Path (Join-Path $stage "*") -DestinationPath $zip -CompressionLevel Optimal

$hash = (Get-FileHash $zip -Algorithm SHA256).Hash
"$hash  NE_Tracker-v$version-win64.zip" |
    Set-Content -Path "$zip.sha256" -Encoding ASCII

Write-Host "Версия:  $version"
Write-Host "Архив:   $zip"
Write-Host "SHA-256: $hash"
