using System;
using DetNyeLand.Definitions;
using Godot;

namespace DetNyeLand.Data;

/// <summary>
/// Fast definition af en region. Hvilket land regionen hører til, står i CountryData,
/// og vejene til nabo-regionerne står i MapData. Ejer, bemanding og befæstninger
/// er tilstand, som gemmes separat.
/// </summary>
[GlobalClass]
public partial class RegionData : Resource
{
    [Export] public string Id { get; private set; } = "";
    [Export] public string DisplayName { get; private set; } = "";
    [Export] public TerrainData? Terrain { get; private set; }

    /// <summary>Hovedstæder tæller for sejr.</summary>
    [Export] public bool IsCapital { get; private set; }

    /// <summary>Plads til stillinger (grave, kanoner osv.) i regionen.</summary>
    [ExportGroup("Stillinger")]
    [Export(PropertyHint.Range, "0,10,1,or_greater")]
    public int FortificationSlots { get; private set; } = 3;

    [ExportGroup("Kort")]
    [Export] public Vector2 MapPosition { get; private set; }

    public RegionDefinition ToDefinition(string countryId)
        => new(Id, DisplayName, countryId,
               Terrain?.Type ?? throw new InvalidOperationException($"Regionen '{Id}' mangler terræn."),
               IsCapital, FortificationSlots);
}
