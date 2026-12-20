param(
    [string]$Configuration = "Release"
)

$root = Split-Path -Parent $PSScriptRoot
Push-Location $root
try {
    dotnet restore palworld-memory-tweaks.sln
    dotnet build palworld-memory-tweaks.sln -c $Configuration --no-restore
    dotnet publish src/App/PalTweaks.App.csproj -c $Configuration -r win-x64 --self-contained false -o installer/out
    Write-Host "[+] publish complete -> installer/out"
} finally {
    Pop-Location
}