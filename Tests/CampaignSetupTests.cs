using DetNyeLand.Campaign;
using DetNyeLand.Core;

namespace DetNyeLand.Tests;

public class CampaignSetupTests
{
    private static CampaignState Start() => CampaignSetup.CreateStart(TestGame.Create());

    [Fact]
    public void StartsOnDayOne() => Assert.Equal(1, Start().Day);

    [Fact]
    public void EachCountryStartsWithItsOwner()
    {
        var state = Start();
        Assert.Equal(new[] { "a1", "a2", "a3" }, state.RegionsOwnedBy(Side.Player).Order());
        Assert.Equal(new[] { "b1", "b2" }, state.RegionsOwnedBy(Side.Enemy).Order());
    }

    [Fact]
    public void EveryRegionStartsWithOneManningGroup()
        => Assert.All(Start().Regions.Values, region => Assert.Equal(1, region.Manning));

    [Fact]
    public void TheWholeManningPoolIsPlacedAtStart()
    {
        var game = TestGame.Create();
        var state = CampaignSetup.CreateStart(game);
        Assert.Equal(3, ManningPools.Pool(state, game.Map, game.Rules, Side.Player, "a"));
        Assert.Equal(3, ManningPools.Placed(state, game.Map, Side.Player, "a"));
        Assert.Equal(0, ManningPools.Pool(state, game.Map, game.Rules, Side.Player, "b"));
    }

    [Fact]
    public void FirstPayoutHappensAtStart()
    {
        var state = Start();
        Assert.Equal(3, state.Sides[Side.Player].Coins);
        Assert.Equal(2, state.Sides[Side.Enemy].Coins);
    }

    [Fact]
    public void AllThreeUnitsStartInTheStartRegionAtFullStrength()
    {
        var state = Start();
        foreach (var (side, startRegion) in new[] { (Side.Player, "a1"), (Side.Enemy, "b1") })
        {
            var units = state.Sides[side].Units;
            Assert.Equal(new[] { UnitRole.Soldier, UnitRole.Engineer, UnitRole.AdvancedEngineer }, units.Select(u => u.Role));
            Assert.All(units, unit => Assert.Equal(startRegion, unit.RegionId));
            Assert.All(units, unit => Assert.Equal(100, unit.Men));
        }
    }
}
