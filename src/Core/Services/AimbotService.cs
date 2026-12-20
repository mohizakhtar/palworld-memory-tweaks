using System.Numerics;
using PalTweaks.Core.Models;

namespace PalTweaks.Core.Services;

public sealed class AimbotService
{
    private readonly MemoryReaderService _reader;
    private readonly OffsetTable _offsets;

    public AimbotService(MemoryReaderService reader, OffsetTable offsets)
    {
        _reader = reader;
        _offsets = offsets;
    }

    public EntitySnapshot? PickTarget(IReadOnlyList<EntitySnapshot> entities, Vector3 cameraPos, Vector3 cameraForward, int fovPx, int screenW)
    {
        EntitySnapshot? best = null;
        float bestAngle = float.MaxValue;
        float fovRad = (fovPx / (float)screenW) * MathF.PI;

        foreach (var e in entities)
        {
            if (!e.IsWildPal) continue;
            var toTarget = Vector3.Normalize(e.WorldPosition - cameraPos);
            var dot = Vector3.Dot(cameraForward, toTarget);
            var angle = MathF.Acos(Math.Clamp(dot, -1f, 1f));
            if (angle > fovRad) continue;
            if (angle < bestAngle)
            {
                bestAngle = angle;
                best = e;
            }
        }
        return best;
    }

    public void SnapTo(EntitySnapshot target, Vector3 cameraPos)
    {
        var delta = target.WorldPosition - cameraPos;
        var yaw = MathF.Atan2(delta.Y, delta.X);
        var pitch = MathF.Asin(delta.Z / delta.Length());
        _reader.WriteFloat(_offsets.RecoilYaw, yaw);
        _reader.WriteFloat(_offsets.RecoilPitch, pitch);
    }
}