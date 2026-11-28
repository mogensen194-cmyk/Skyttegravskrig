using System.Collections.Generic;
using System.Linq;
using DetNyeLand.Core;
using DetNyeLand.Definitions;

namespace DetNyeLand.Campaign;

/// <summary>Landenes bemandingspuljer (DESIGN.md afsnit 14 og 19): 1 bemanding pr. ejet region i landet.</summary>
public static class ManningPools
{
    /// <summary>Bemandinger, siden har i landet.</summary>
    public static int Pool(CampaignState state, MapDefinition map, RulesDefinition rules, Side side, string countryId)
        => CountryRules.ManningPool(OwnedRegionsIn(state, map, side, countryId).Count(), rules.ManningSlotsPerRegion);

    /// <summary>Bemandinger, siden har placeret i landets regioner.</summary>
    public static int Placed(CampaignState state, MapDefinition map, Side side, string countryId)
        => OwnedRegionsIn(state, map, side, countryId).Sum(id => state.Regions[id].Manning);

    private static IEnumerable<string> OwnedRegionsIn(CampaignState state, MapDefinition map, Side side, string countryId)
        => map.Country(countryId).RegionIds.Where(id => state.Regions[id].Owner == side);
}
