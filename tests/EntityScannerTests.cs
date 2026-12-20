using System.Numerics;
using PalTweaks.Core.Models;
using PalTweaks.Core.Services;
using Xunit;

namespace PalTweaks.Tests;

public class EntityScannerTests
{
    [Fact]
    public void WorldToScreen_Center_ReturnsScreenCenter()
    {
        var fakeReader = new FakeReader();
        var offsets = new OffsetTable();
        var esp = new EspRendererService(fakeReader, offsets);

        var viewProj = Matrix4x4.Identity;
        var screen = esp.WorldToScreen(new Vector3(0, 0, 1), viewProj, 1920, 1080);

        Assert.InRange(screen.X, 959f, 961f);
        Assert.InRange(screen.Y, 539f, 541f);
    }

    [Fact]
    public void Aimbot_PickTarget_RespectsFov()
    {
        var fakeReader = new FakeReader();
        var aimbot = new AimbotService(fakeReader, new OffsetTable());
        var entities = new List<EntitySnapshot>
        {
            new(0x1000, new Vector3(100, 0, 0), 100, 100, "Lamball", true, false),
            new(0x2000, new Vector3(-100, 0, 0), 100, 100, "Cattiva", true, false),
        };

        var target = aimbot.PickTarget(entities, Vector3.Zero, Vector3.UnitX, 100, 1920);

        Assert.True(target.HasValue);
        Assert.Equal("Lamball", target.Value.Name);
    }

    private sealed class FakeReader : MemoryReaderService
    {
        public FakeReader() : base(IntPtr.Zero, 64) { }
    }
}