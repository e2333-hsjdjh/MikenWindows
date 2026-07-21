$ErrorActionPreference = "Stop"
$projectRoot = Split-Path -Parent $PSScriptRoot
$output = Join-Path $projectRoot "outputs\win-x64"

dotnet publish (Join-Path $projectRoot "MikanWindows.csproj") `
  --configuration Release `
  --runtime win-x64 `
  --self-contained true `
  -p:PublishSingleFile=true `
  -p:IncludeNativeLibrariesForSelfExtract=true `
  --output $output

Write-Host "Windows application: $output\MikanWindows.exe"
