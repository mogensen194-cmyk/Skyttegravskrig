using DetNyeLand.Campaign;
using DetNyeLand.Core;

namespace DetNyeLand.Tests;

/// <summary>Udbetaling: 1 mønt pr. ejet region, første gang dag 1 og derefter hver 60. dag.</summary>
public class EconomyTests
{
    private static (CampaignState State, Definitions.RulesDefinition Rules) Start()
    {
        var game = TestGame.Create();
        return (CampaignSetup.CreateStart(game), game.Rules);
    }

    [Fact]
    public void NoCoinsBetweenPaydays()
    {
        var (state, rules) = Start();
        state.Day = 60;
        Economy.PayIncomeIfPayday(state, rules);
        Assert.Equal(3, state.Sides[Side.Player].Coins);
    }

    [Fact]
    public void Day61PaysAgain()
    {
        var (state, rules) = Start();
        state.Day = 61;
        Economy.PayIncomeIfPayday(state, rules);
        Assert.Equal(6, state.Sides[Side.Player].Coins);
        Assert.Equal(4, state.Sides[Side.Enemy].Coins);
    }

    [Fact]
    public void LostRegionsPayTheNewOwnerAndNoMansLandPaysNobody()
    {
        var (state, rules) = Start();
        state.Regions["a3"].Owner = Side.Enemy;
        state.Regions["b2"].Owner = null;
        state.Regions["b2"].Status = RegionStatus.NoMansLand;
        state.Day = 61;
        Economy.PayIncomeIfPayday(state, rules);
        Assert.Equal(3 + 2, state.Sides[Side.Player].Coins);
        Assert.Equal(2 + 2, state.Sides[Side.Enemy].Coins);
    }
}
