using DetNyeLand.Campaign;
using DetNyeLand.Core;

namespace DetNyeLand.Tests;

public class SaveGameTests
{
    [Fact]
    public void StateIsTheSameAfterSavingAndLoading()
    {
        var state = CampaignSetup.CreateStart(TestGame.Create());
        state.Regions["b2"].Owner = null;
        state.Regions["b2"].Status = RegionStatus.NoMansLand;

        var json = SaveGame.ToJson(state);
        var loaded = SaveGame.FromJson(json);

        Assert.Equal(json, SaveGame.ToJson(loaded));
        Assert.Equal(3, loaded.Sides[Side.Player].Coins);
        Assert.Equal("a1", loaded.Sides[Side.Player].Units[0].RegionId);
        Assert.Null(loaded.Regions["b2"].Owner);
    }

    [Fact]
    public void SaveFileIsReadableText()
    {
        var json = SaveGame.ToJson(CampaignSetup.CreateStart(TestGame.Create()));
        Assert.Contains("\"Player\"", json);
        Assert.Contains("\"AdvancedEngineer\"", json);
    }
}
