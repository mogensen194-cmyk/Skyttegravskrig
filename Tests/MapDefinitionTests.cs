namespace DetNyeLand.Tests;

public class MapDefinitionTests
{
    [Fact]
    public void RoadsWorkBothWays()
    {
        var map = TestGame.Create().Map;
        Assert.Contains(("a2", 1), map.Neighbours("a1"));
        Assert.Contains(("a1", 1), map.Neighbours("a2"));
        Assert.Contains(("a3", 2), map.Neighbours("a2"));
    }

    [Fact]
    public void UnknownRegionHasNoNeighbours()
        => Assert.Empty(TestGame.Create().Map.Neighbours("x"));

    [Fact]
    public void RegionKnowsItsCountry()
    {
        var map = TestGame.Create().Map;
        Assert.Equal("Land B", map.Country(map.Region("b2").CountryId).DisplayName);
    }
}
