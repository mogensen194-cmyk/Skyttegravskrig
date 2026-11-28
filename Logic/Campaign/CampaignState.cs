using System.Collections.Generic;
using System.Linq;
using DetNyeLand.Core;

namespace DetNyeLand.Campaign;

/// <summary>
/// Hele kampagnens tilstand på én dag. Almindelige C#-klasser, der kun gemmer id'er og tal,
/// så tilstanden kan gemmes som en fil (se SaveGame).
/// </summary>
public sealed class CampaignState
{
    public int Day { get; set; } = 1;

    /// <summary>Hver regions tilstand, slået op med region-id.</summary>
    public Dictionary<string, RegionState> Regions { get; set; } = new();

    /// <summary>Hver sides tilstand: pung og enheder.</summary>
    public Dictionary<Side, SideState> Sides { get; set; } = new();

    public IEnumerable<string> RegionsOwnedBy(Side side)
        => Regions.Where(r => r.Value.Owner == side).Select(r => r.Key);
}

/// <summary>En regions tilstand.</summary>
public sealed class RegionState
{
    /// <summary>Hvem der ejer regionen. Ingen ejer i ingenmandsland.</summary>
    public Side? Owner { get; set; }

    public RegionStatus Status { get; set; } = RegionStatus.Owned;

    /// <summary>Placerede bemandinger (grupper på 5 mand) fra landets pulje.</summary>
    public int Manning { get; set; }
}

/// <summary>En sides tilstand.</summary>
public sealed class SideState
{
    /// <summary>Mønter i den fælles pung.</summary>
    public int Coins { get; set; }

    /// <summary>Sidens tre enheder.</summary>
    public List<UnitState> Units { get; set; } = new();
}

/// <summary>En enheds tilstand.</summary>
public sealed class UnitState
{
    public UnitRole Role { get; set; }
    public string RegionId { get; set; } = "";

    /// <summary>Mand (soldater) eller arbejdere (ingeniører). Tab trækker direkte fra.</summary>
    public int Men { get; set; }
}
