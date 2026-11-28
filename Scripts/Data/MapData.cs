using System.Linq;
using DetNyeLand.Definitions;
using Godot;

namespace DetNyeLand.Data;

/// <summary>Hele kampagnekortet: landene (og dermed regionerne) og vejene mellem regionerne.</summary>
[GlobalClass]
public partial class MapData : Resource
{
    [Export] public Godot.Collections.Array<CountryData> Countries { get; private set; } = new();
    [Export] public Godot.Collections.Array<RegionLink> Links { get; private set; } = new();

    public MapDefinition ToDefinition()
        => new(Countries.Select(c => c.ToDefinition()).ToList(),
               Countries.SelectMany(c => c.Regions.Select(r => r.ToDefinition(c.Id))).ToList(),
               Links.Select(l => l.ToDefinition()).ToList());
}
