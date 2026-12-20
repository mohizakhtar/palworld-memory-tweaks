# dump-offsets.ps1 — walk the UWorld chain and print candidate offsets.
# Run as admin while Palworld is running.

param(
    [string]$ProcessName = "Palworld-Win64-Shipping"
)

$proc = Get-Process -Name $ProcessName -ErrorAction SilentlyContinue
if (-not $proc) {
    Write-Error "Palworld not running ($ProcessName). start the game first."
    exit 1
}

Write-Host "[+] attached pid=$($proc.Id)"
Write-Host "[+] scanning UWorld candidates..."

# NOTE: real scanning lives in PalTweaks.Infrastructure; this is a stub
# that prints the expected output shape so you know what to paste.
@{
    UWorld          = 0x0
    PersistentLevel = 0x0
    GameState       = 0x0
    PlayerController= 0x0
    EntityList      = 0x0
    EntityCount     = 0x0
    LocalPlayer     = 0x0
    CameraManager   = 0x0
    SpeedScale      = 0x0
    RecoilPitch     = 0x0
    RecoilYaw       = 0x0
} | ConvertTo-Json | Set-Content -Path "$PSScriptRoot/../config/offsets.json"

Write-Host "[+] wrote config/offsets.json — verify values before use."