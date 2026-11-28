using System;
using System.Linq;
using DetNyeLand.Definitions;
using Godot;

namespace DetNyeLand.Data;

/// <summary>
/// Indgangen til alle data for ét spil: regler, enheder, befæstninger, terræn og kort.
/// Spillet kan nøjes med at indlæse denne ene fil.
/// </summary>
[GlobalClass]
public partial class GameData : Resource
{
    [Export] public GameRules? Rules { get; private set; }
    [Export] public Godot.Collections.Array<UnitData> Units { get; private set; } = new();
    [Export] public Godot.Collections.Array<FortificationData> Fortifications { get; private set; } = new();
    [Export] public Godot.Collections.Array<TerrainData> Terrains { get; private set; } = new();
    [Export] public MapData? Map { get; private set; }

    public GameDefinition ToDefinition()
        => new(Rules?.ToDefinition() ?? throw new InvalidOperationException("GameData mangler GameRules."),
               Units.Select(u => u.ToDefinition()).ToList(),
               Fortifications.Select(f => f.ToDefinition()).ToList(),
               Terrains.Select(t => t.ToDefinition()).ToList(),
               Map?.ToDefinition() ?? throw new InvalidOperationException("GameData mangler et kort."));
}
