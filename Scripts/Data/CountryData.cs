using System.Linq;
using DetNyeLand.Definitions;
using Godot;

namespace DetNyeLand.Data;

/// <summary>
/// Et land er en gruppe regioner. Landets størrelse er antallet af regioner
/// (Luxembourg 2, Frankrig 6). Kilden til hvilke regioner der hører til et land.
/// </summary>
[GlobalClass]
public partial class CountryData : Resource
{
    [Export] public string Id { get; private set; } = "";
    [Export] public string DisplayName { get; private set; } = "";
    [Export] public Color MapColor { get; private set; } = Colors.White;
    [Export] public Godot.Collections.Array<RegionData> Regions { get; private set; } = new();

    public int RegionCount => Regions.Count;

    public CountryDefinition ToDefinition() => new(Id, DisplayName, Regions.Select(r => r.Id).ToList());
}
