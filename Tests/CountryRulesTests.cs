using DetNyeLand.Campaign;

namespace DetNyeLand.Tests;

/// <summary>
/// Eksemplerne fra DESIGN.md afsnit 19: Frankrig har 6 regioner, og hver ejet region
/// giver 1 mønt og 1 bemanding på 5 mand.
/// </summary>
public class CountryRulesTests
{
    private const int CoinsPerRegion = 1;
    private const int SlotsPerRegion = 1;
    private const int MenPerSlot = 5;

    [Fact]
    public void OwningAllSixRegionsGivesSixCoinsAndSixMannings()
    {
        Assert.Equal(6, CountryRules.Coins(6, CoinsPerRegion));
        Assert.Equal(6, CountryRules.ManningPool(6, SlotsPerRegion));
    }

    [Fact]
    public void LosingOneRegionLeavesFiveCoinsAndFiveMannings()
    {
        Assert.Equal(5, CountryRules.Coins(5, CoinsPerRegion));
        Assert.Equal(5, CountryRules.ManningPool(5, SlotsPerRegion));
    }

    [Fact]
    public void SixManningsAreThirtyMen()
        => Assert.Equal(30, CountryRules.MenInManning(6, MenPerSlot));

    [Fact]
    public void PlacedManningAbovePoolMustBeRemoved()
    {
        Assert.Equal(1, CountryRules.ExcessManning(placedSlots: 6, pool: 5));
        Assert.Equal(0, CountryRules.ExcessManning(placedSlots: 4, pool: 5));
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(2, false)]
    [InlineData(60, false)]
    [InlineData(61, true)]
    [InlineData(121, true)]
    public void CoinsArePaidAtStartAndThenEvery60Days(int day, bool isPayday)
        => Assert.Equal(isPayday, CountryRules.IsPayday(day, firstIncomeDay: 1, intervalDays: 60));

    [Fact]
    public void NegativeCountsCountAsZero()
    {
        Assert.Equal(0, CountryRules.Coins(-2, CoinsPerRegion));
        Assert.Equal(0, CountryRules.ManningPool(-1, SlotsPerRegion));
        Assert.Equal(0, CountryRules.MenInManning(-3, MenPerSlot));
    }
}
