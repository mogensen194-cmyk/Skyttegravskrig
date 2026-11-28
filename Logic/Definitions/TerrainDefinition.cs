using DetNyeLand.Core;

namespace DetNyeLand.Definitions;

/// <summary>Et terræn som almindelig C# (laves fra TerrainData).</summary>
public sealed record TerrainDefinition(TerrainType Type, string DisplayName, float DigSpeed, float Concealment);
