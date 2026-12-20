using PalTweaks.Core.Models;

namespace PalTweaks.Core.Services;

public sealed class CheatSession : IDisposable
{
    private readonly AppSettings _settings;
    private readonly MemoryReaderService _reader;
    private readonly PointerCache _cache;
    private readonly EntityScannerService _scanner;
    private readonly EspRendererService _esp;
    private readonly AimbotService _aimbot;

    private CancellationTokenSource? _cts;
    private Task? _loop;
    private CheatToggles _toggles = new();

    public CheatSession(AppSettings settings, MemoryReaderService reader, PointerCache cache)
    {
        _settings = settings;
        _reader = reader;
        _cache = cache;
        var offsets = new BootstrapService().LoadOffsets("offsets.json");
        _scanner = new EntityScannerService(reader, offsets, cache);
        _esp = new EspRendererService(reader, offsets);
        _aimbot = new AimbotService(reader, offsets);
    }

    public void Apply(CheatToggles toggles) => _toggles = toggles;

    public void Start()
    {
        _cts = new CancellationTokenSource();
        _loop = Task.Run(() => RunAsync(_cts.Token));
    }

    private async Task RunAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                if (_toggles.EspEnabled || _toggles.AimbotEnabled)
                {
                    var entities = _scanner.ScanEntities();
                    if (_toggles.AimbotEnabled && entities.Count > 0)
                    {
                        var forward = System.Numerics.Vector3.UnitX;
                        var cam = System.Numerics.Vector3.Zero;
                        var target = _aimbot.PickTarget(entities, cam, forward, _toggles.AimbotFov, 1920);
                        if (target.HasValue) _aimbot.SnapTo(target.Value, cam);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[session] {ex.Message}");
            }
            await Task.Delay(_settings.PollIntervalMs, ct);
        }
    }

    public void PanicRestore()
    {
        _toggles = new CheatToggles();
        _reader.WriteFloat(0, 0f);
        Stop();
    }

    public void Stop()
    {
        _cts?.Cancel();
        _loop?.Wait(1000);
    }

    public void Dispose() => Stop();
}