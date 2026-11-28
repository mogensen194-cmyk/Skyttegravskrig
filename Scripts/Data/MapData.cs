using System.Collections.Generic;
using System.Linq;
using DetNyeLand.Core;
using DetNyeLand.Definitions;
using Godot;

namespace DetNyeLand.Data;

/// <summary>Hele kampagnekortet: landene (og dermed regionerne), vejene mellem regionerne og hvor siderne starter.</summary>
[GlobalClass]
public partial class MapData : Resource
{
    [Export] public Godot.Collections.Array<CountryData> Countries { get; private set; } = new();
    [Export] public Godot.Collections.Array<RegionLink> Links { get; private set; } = new();

    /// <summary>Id på regionen, hvor dine enheder starter.</summary>
    [ExportGroup("Start")]
    [Export] public string PlayerStartRegionId { get; private set; } = "";

    /// <summary>Id på regionen, hvor fjendens enheder starter.</summary>
    [Export] public string EnemyStartRegionId { get; private set; } = "";

    public MapDefinition ToDefinition()
        => new(Countries.Select(c => c.ToDefinition()).ToList(),
               Countries.SelectMany(c => c.Regions.Select(r => r.ToDefinition(c.Id))).ToList(),
               Links.Select(l => l.ToDefinition()).ToList(),
               new Dictionary<Side, string> { [Side.Player] = PlayerStartRegionId, [Side.Enemy] = EnemyStartRegionId });
}
