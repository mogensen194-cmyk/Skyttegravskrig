using System.Collections.Generic;
using DetNyeLand.Core;

namespace DetNyeLand.Definitions;

/// <summary>En region som almindelig C# (laves fra RegionData). Terrænet slås op i GameDefinition.</summary>
public sealed record RegionDefinition(
    string Id,
    string DisplayName,
    string CountryId,
    TerrainType Terrain,
    bool IsCapital,
    int FortificationSlots);

/// <summary>Et land, id'erne på dets regioner og hvem der ejer det ved start (laves fra CountryData).</summary>
public sealed record CountryDefinition(string Id, string DisplayName, IReadOnlyList<string> RegionIds, Side StartOwner);

/// <summary>En vej mellem to regioner. Den gælder begge veje (laves fra RegionLink).</summary>
public sealed record RoadDefinition(string RegionA, string RegionB, int DistanceDays);

/// <summary>
/// Kampagnekortet som almindelig C#. Alt slås op med id'er, så spillets tilstand
/// og gemmefiler kan nøjes med at gemme id'er.
/// </summary>
public sealed class MapDefinition
{
    private readonly Dictionary<string, RegionDefinition> _regions = new();
    private readonly Dictionary<string, CountryDefinition> _countries = new();
    private readonly Dictionary<string, List<(string RegionId, int Days)>> _neighbours = new();

    public MapDefinition(
        IReadOnlyList<CountryDefinition> countries,
        IReadOnlyList<RegionDefinition> regions,
        IReadOnlyList<RoadDefinition> roads,
        IReadOnlyDictionary<Side, string> startRegions)
    {
        Countries = countries;
        Regions = regions;
        Roads = roads;
        StartRegions = startRegions;

        // Dubletter og ukendte id'er stopper ikke opslagene. DefinitionChecks melder dem.
        foreach (var country in countries)
            _countries.TryAdd(country.Id, country);
        foreach (var region in regions)
        {
            _regions.TryAdd(region.Id, region);
            _neighbours.TryAdd(region.Id, new());
        }
        foreach (var road in roads)
        {
            if (!HasRegion(road.RegionA) || !HasRegion(road.RegionB))
                continue;
            _neighbours[road.RegionA].Add((road.RegionB, road.DistanceDays));
            _neighbours[road.RegionB].Add((road.RegionA, road.DistanceDays));
        }
    }

    public IReadOnlyList<CountryDefinition> Countries { get; }
    public IReadOnlyList<RegionDefinition> Regions { get; }
    public IReadOnlyList<RoadDefinition> Roads { get; }

    /// <summary>Region-id for hver side: her starter sidens enheder.</summary>
    public IReadOnlyDictionary<Side, string> StartRegions { get; }

    public bool HasRegion(string id) => _regions.ContainsKey(id);
    public bool HasCountry(string id) => _countries.ContainsKey(id);
    public RegionDefinition Region(string id) => _regions[id];
    public CountryDefinition Country(string id) => _countries[id];

    /// <summary>Nabo-regionerne og afstanden til dem i dage.</summary>
    public IReadOnlyList<(string RegionId, int Days)> Neighbours(string regionId)
        => _neighbours.TryGetValue(regionId, out var neighbours) ? neighbours : [];
}
