using Godot;

namespace DetNyeLand.Data;

/// <summary>Hele kampagnekortet: landene (og dermed regionerne) og vejene mellem regionerne.</summary>
[GlobalClass]
public partial class MapData : Resource
{
    [Export] public Godot.Collections.Array<CountryData> Countries { get; private set; } = new();
    [Export] public Godot.Collections.Array<RegionLink> Links { get; private set; } = new();
}
