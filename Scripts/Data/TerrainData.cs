using DetNyeLand.Core;
using DetNyeLand.Definitions;
using Godot;

namespace DetNyeLand.Data;

/// <summary>Et terræns egenskaber (se DESIGN.md afsnit 5). Tallene er pladsholdere.</summary>
[GlobalClass]
public partial class TerrainData : Resource
{
    [Export] public TerrainType Type { get; private set; } = TerrainType.Grass;
    [Export] public string DisplayName { get; private set; } = "";

    /// <summary>Gangefaktor på gravehastighed: 1 = normal, over 1 = hurtigere.</summary>
    [Export(PropertyHint.Range, "0.1,3,0.05")]
    public float DigSpeed { get; private set; } = 1f;

    /// <summary>Skjul: 0 = alt kan ses, 1 = fuldt skjult.</summary>
    [Export(PropertyHint.Range, "0,1,0.05")]
    public float Concealment { get; private set; } = 0.5f;

    public TerrainDefinition ToDefinition() => new(Type, DisplayName, DigSpeed, Concealment);
}
