using System.Linq;
using DetNyeLand.Definitions;

namespace DetNyeLand.Campaign;

/// <summary>Udbetaling af mønter (DESIGN.md afsnit 14 og 19).</summary>
public static class Economy
{
    /// <summary>
    /// Giver hver side mønter for sine ejede regioner, hvis det er udbetalingsdag:
    /// første gang dag 1, derefter hver 60. dag. Kaldes én gang, når en dag begynder.
    /// </summary>
    public static void PayIncomeIfPayday(CampaignState state, RulesDefinition rules)
    {
        if (!CountryRules.IsPayday(state.Day, rules.FirstIncomeDay, rules.IncomeIntervalDays))
            return;
        foreach (var (side, sideState) in state.Sides)
            sideState.Coins += CountryRules.Coins(state.RegionsOwnedBy(side).Count(), rules.CoinsPerRegion);
    }
}
