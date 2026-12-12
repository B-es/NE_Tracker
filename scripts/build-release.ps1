param(
    [switch]$SkipBuild
)

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root "src\NE_Tracker\NE_Tracker.csproj"
$readmeTemplate = Join-Path $root "packaging\README.txt"
$releaseDir = Join-Path $root "dist\release"
$singlePublishDir = Join-Path $root "dist\NE_Tracker-CSharp"
$binDir = Join-Path $root "src\NE_Tracker\bin\Release\net48\win-x64"

[xml]$projectXml = Get-Content $project
$version = $projectXml.Project.PropertyGroup.Version |
    Where-Object { $_ } |
    Select-Object -First 1

if (-not $version) {
    throw "Не удалось прочитать Version из $project"
}

if (-not $SkipBuild) {
    # Single-file build: Costura embeds managed assemblies and native SQLite.
    dotnet publish $project -c Release -o $singlePublishDir

    if ($LASTEXITCODE -ne 0) {
        throw "dotnet publish завершился с ошибкой"
    }

    # Folder build without the packer: fewer antivirus false positives.
    # Rebuild is required: plain build may reuse the Costura-weaved exe from publish.
    dotnet build $project -c Release -p:DisableFody=true -t:Rebuild

    if ($LASTEXITCODE -ne 0) {
        throw "dotnet build (folder) завершился с ошибкой"
    }
}

$singleExe = Join-Path $singlePublishDir "NE_Tracker.exe"
$folderExe = Join-Path $binDir "NE_Tracker.exe"

if (-not (Test-Path $singleExe)) {
    throw "Не найден $singleExe"
}

if (-not (Test-Path $folderExe)) {
    throw "Не найден $folderExe"
}

$singleDlls = Get-ChildItem $singlePublishDir -File -Filter *.dll

if ($singleDlls) {
    throw "Single-file сборка содержит лишние DLL: $($singleDlls.Name -join ', ')"
}

$readme = (Get-Content $readmeTemplate -Raw).Replace("{{VERSION}}", $version)
New-Item -ItemType Directory -Path $releaseDir -Force | Out-Null

# Уникальные staging-папки в TEMP, чтобы не удалять чужие каталоги.
$singleStage = Join-Path $env:TEMP ("ne_tracker_single_" + [guid]::NewGuid().ToString("N"))
$folderStage = Join-Path $env:TEMP ("ne_tracker_folder_" + [guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $singleStage -Force | Out-Null
New-Item -ItemType Directory -Path $folderStage -Force | Out-Null

Copy-Item $singleExe (Join-Path $singleStage "NE_Tracker.exe")
Set-Content -Path (Join-Path $singleStage "README.txt") -Value $readme -Encoding UTF8

Get-ChildItem $binDir -File -Filter *.dll |
    Where-Object { $_.Name -ne "Costura.dll" } |
    Copy-Item -Destination $folderStage

Copy-Item $folderExe (Join-Path $folderStage "NE_Tracker.exe")

$config = Join-Path $binDir "NE_Tracker.exe.config"

if (Test-Path $config) {
    Copy-Item $config (Join-Path $folderStage "NE_Tracker.exe.config")
}

Set-Content -Path (Join-Path $folderStage "README.txt") -Value $readme -Encoding UTF8

foreach ($item in @(
    @{ Stage = $singleStage; Name = "NE_Tracker-v$version-win64-single.zip" },
    @{ Stage = $folderStage; Name = "NE_Tracker-v$version-win64.zip" }
)) {
    $zip = Join-Path $releaseDir $item.Name

    Compress-Archive -Path (Join-Path $item.Stage "*") `
        -DestinationPath $zip `
        -CompressionLevel Optimal `
        -Force

    $hash = (Get-FileHash $zip -Algorithm SHA256).Hash
    "$hash  $($item.Name)" | Set-Content -Path "$zip.sha256" -Encoding ASCII

    Write-Host "Архив:   $zip"
    Write-Host "SHA-256: $hash"
}

Write-Host "Версия:  $version"
