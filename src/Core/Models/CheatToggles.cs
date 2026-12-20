namespace PalTweaks.Core.Models;

public sealed class CheatToggles
{
    public bool EspEnabled { get; init; }
    public bool ShowBoxes { get; init; }
    public bool ShowHealth { get; init; }
    public bool AimbotEnabled { get; init; }
    public int AimbotFov { get; init; } = 180;
    public bool SpeedHack { get; init; }
    public bool NoRecoil { get; init; }
}