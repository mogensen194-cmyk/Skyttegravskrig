using System;
using DetNyeLand.Definitions;
using Godot;

namespace DetNyeLand.Data;

/// <summary>
/// En vej mellem to regioner. Den gælder begge veje, så hver vej skrives kun én gang
/// (i MapData) i stedet for i begge regioner.
/// </summary>
[GlobalClass]
public partial class RegionLink : Resource
{
    [Export] public RegionData? RegionA { get; private set; }
    [Export] public RegionData? RegionB { get; private set; }

    /// <summary>Afstand i dage. Bruges til bevægelse og til, hvornår hjælp kan nå frem.</summary>
    [Export(PropertyHint.Range, "1,30,1,or_greater,suffix:dage")]
    public int DistanceDays { get; private set; } = 1;

    public RoadDefinition ToDefinition()
        => new(RegionA?.Id ?? throw new InvalidOperationException($"Vejen til '{RegionB?.Id}' mangler sin anden region."),
               RegionB?.Id ?? throw new InvalidOperationException($"Vejen fra '{RegionA.Id}' mangler sin anden region."),
               DistanceDays);
}
