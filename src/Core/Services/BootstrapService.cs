using System.IO;
using System.Text.Json;
using PalTweaks.Core.Models;

namespace PalTweaks.Core.Services;

public sealed class AppSettings
{
    public string ProcessName { get; set; } = "Palworld-Win64-Shipping";
    public string ModuleName { get; set; } = "Palworld-Win64-Shipping.exe";
    public int PollIntervalMs { get; set; } = 250;
    public MemorySettings Memory { get; set; } = new();
    public sealed class MemorySettings
    {
        public int PointerCacheTtlSeconds { get; set; } = 30;
        public int ReadBatchSize { get; set; } = 64;
    }
}

public sealed class BootstrapService
{
    public AppSettings LoadSettings(string path)
    {
        if (!File.Exists(path))
            return new AppSettings();

        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<AppSettings>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? new AppSettings();
    }

    public OffsetTable LoadOffsets(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException("offsets.json missing — dump fresh offsets for your Palworld build first.", path);

        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<OffsetTable>(json) ?? new OffsetTable();
    }
}