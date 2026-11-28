using System.Collections.Generic;
using System.Linq;
using DetNyeLand.Core;

namespace DetNyeLand.Definitions;

/// <summary>Alle data for ét spil som almindelig C# (laves fra GameData). Spillogikken bruger kun denne.</summary>
public sealed record GameDefinition(
    RulesDefinition Rules,
    IReadOnlyList<UnitDefinition> Units,
    IReadOnlyList<FortificationDefinition> Fortifications,
    IReadOnlyList<TerrainDefinition> Terrains,
    MapDefinition Map)
{
    public UnitDefinition Unit(UnitRole role) => Units.First(u => u.Role == role);
    public TerrainDefinition Terrain(TerrainType type) => Terrains.First(t => t.Type == type);
}
