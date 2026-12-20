using System.Numerics;

namespace PalTweaks.Core.Models;

public readonly record struct EntitySnapshot(
    ulong Address,
    Vector3 WorldPosition,
    float Health,
    float MaxHealth,
    string Name,
    bool IsWildPal,
    bool IsPlayer);