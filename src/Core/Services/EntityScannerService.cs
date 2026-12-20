using System.Numerics;
using PalTweaks.Core.Models;

namespace PalTweaks.Core.Services;

public sealed class EntityScannerService
{
    private readonly MemoryReaderService _reader;
    private readonly OffsetTable _offsets;
    private readonly PointerCache _cache;

    public EntityScannerService(MemoryReaderService reader, OffsetTable offsets, PointerCache cache)
    {
        _reader = reader;
        _offsets = offsets;
        _cache = cache;
    }

    public IReadOnlyList<EntitySnapshot> ScanEntities()
    {
        var results = new List<EntitySnapshot>(64);
        var basePtr = _cache.GetOrResolve(_offsets.EntityList, () => _reader.ReadPointer(_offsets.EntityList));
        if (basePtr == 0) return results;

        for (ulong i = 0; i < 512; i++)
        {
            var entity = _reader.ReadPointer(basePtr + i * 8);
            if (entity == 0) continue;

            var pos = _reader.ReadVector3(entity + 0x1A0);
            var hp = _reader.ReadFloat(entity + 0x3F4);
            var maxHp = _reader.ReadFloat(entity + 0x3F8);
            var name = _reader.ReadName(entity + 0x5C0);

            if (hp <= 0f || maxHp <= 0f) continue;

            results.Add(new EntitySnapshot(entity, pos, hp, maxHp, name, true, false));
        }
        return results;
    }
}