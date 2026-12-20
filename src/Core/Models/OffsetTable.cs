namespace PalTweaks.Core.Models;

public sealed class OffsetTable
{
    public ulong UWorld { get; init; }
    public ulong PersistentLevel { get; init; }
    public ulong GameState { get; init; }
    public ulong PlayerController { get; init; }
    public ulong EntityList { get; init; }
    public ulong EntityCount { get; init; }
    public ulong LocalPlayer { get; init; }
    public ulong CameraManager { get; init; }
    public ulong SpeedScale { get; init; }
    public ulong RecoilPitch { get; init; }
    public ulong RecoilYaw { get; init; }
}