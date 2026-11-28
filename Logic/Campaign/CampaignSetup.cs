using System;
using System.Linq;
using DetNyeLand.Core;
using DetNyeLand.Definitions;

namespace DetNyeLand.Campaign;

/// <summary>Opstiller kampagnen på dag 1.</summary>
public static class CampaignSetup
{
    /// <summary>
    /// Hvert land ejes af sin startejer, og hver region har sin bemanding (landets pulje er fordelt jævnt).
    /// Begge siders tre enheder står i deres startregion med fuld styrke, og dag 1's udbetaling er sket.
    /// Forudsætter data uden problemer (se DefinitionChecks).
    /// </summary>
    public static CampaignState CreateStart(GameDefinition game)
    {
        var rules = game.Rules;
        var state = new CampaignState { Day = 1 };

        foreach (var region in game.Map.Regions)
            state.Regions[region.Id] = new RegionState
            {
                Owner = game.Map.Country(region.CountryId).StartOwner,
                Status = RegionStatus.Owned,
                Manning = rules.ManningSlotsPerRegion,
            };

        foreach (var side in Enum.GetValues<Side>())
            state.Sides[side] = new SideState
            {
                Units = game.Units.Select(unit => new UnitState
                {
                    Role = unit.Role,
                    RegionId = game.Map.StartRegions[side],
                    Men = unit.Role == UnitRole.Soldier ? rules.SoldierUnitSize : rules.EngineerUnitSize,
                }).ToList(),
            };

        Economy.PayIncomeIfPayday(state, rules);
        return state;
    }
}
