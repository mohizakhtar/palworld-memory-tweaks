using System.Numerics;
using PalTweaks.Core.Models;

namespace PalTweaks.Core.Services;

public sealed class EspRendererService
{
    private readonly MemoryReaderService _reader;
    private readonly OffsetTable _offsets;

    public EspRendererService(MemoryReaderService reader, OffsetTable offsets)
    {
        _reader = reader;
        _offsets = offsets;
    }

    public Vector2 WorldToScreen(Vector3 world, Matrix4x4 viewProj, int width, int height)
    {
        var clip = Vector4.Transform(new Vector4(world, 1f), viewProj);
        if (clip.W < 0.1f) return new Vector2(-1, -1);
        var ndcX = clip.X / clip.W;
        var ndcY = clip.Y / clip.W;
        return new Vector2((ndcX + 1f) * 0.5f * width, (1f - ndcY) * 0.5f * height);
    }

    public IEnumerable<EspBox> BuildBoxes(IReadOnlyList<EntitySnapshot> entities, Vector3 cameraLoc, Matrix4x4 viewProj, int w, int h, float maxDist)
    {
        foreach (var e in entities)
        {
            var dist = Vector3.Distance(cameraLoc, e.WorldPosition);
            if (dist > maxDist) continue;
            var head = WorldToScreen(e.WorldPosition + new Vector3(0, 0, 90), viewProj, w, h);
            var feet = WorldToScreen(e.WorldPosition, viewProj, w, h);
            if (head.X < 0 || feet.X < 0) continue;
            yield return new EspBox(head, feet, e.Health, e.MaxHealth, e.Name, dist);
        }
    }
}

public readonly record struct EspBox(Vector2 Head, Vector2 Feet, float Health, float MaxHealth, string Name, float Distance);