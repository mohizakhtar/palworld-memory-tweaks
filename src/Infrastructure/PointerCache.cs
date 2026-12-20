using System.Collections.Concurrent;
using PalTweaks.Core.Services;

namespace PalTweaks.Infrastructure;

public sealed class PointerCache
{
    private readonly ConcurrentDictionary<ulong, (ulong value, DateTime expires)> _cache = new();
    private readonly TimeSpan _ttl = TimeSpan.FromSeconds(30);

    public ulong GetOrResolve(ulong address, Func<ulong> resolver)
    {
        if (_cache.TryGetValue(address, out var entry) && entry.expires > DateTime.UtcNow)
            return entry.value;

        var value = resolver();
        _cache[address] = (value, DateTime.UtcNow + _ttl);
        return value;
    }

    public void Invalidate() => _cache.Clear();
}