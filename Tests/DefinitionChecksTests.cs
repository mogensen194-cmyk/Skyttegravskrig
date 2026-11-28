using DetNyeLand.Core;
using DetNyeLand.Definitions;

namespace DetNyeLand.Tests;

/// <summary>Hver test laver én fejl i det gyldige testspil og tjekker, at den bliver fundet.</summary>
public class DefinitionChecksTests
{
    private static IReadOnlyList<string> Problems(GameDefinition game) => DefinitionChecks.FindProblems(game);

    [Fact]
    public void ValidTestGameHasNoProblems()
        => Assert.Empty(Problems(TestGame.Create()));

    [Fact]
    public void EachRoleNeedsExactlyOneUnit()
    {
        var game = TestGame.Create() with { Units = TestGame.Units().Where(u => u.Role != UnitRole.Engineer).ToList() };
        Assert.Contains(Problems(game), p => p.Contains(nameof(UnitRole.Engineer)));
    }

    [Fact]
    public void EngineersMayNotMan()
    {
        var units = TestGame.Units();
        var engineer = units.Single(u => u.Role == UnitRole.Engineer);
        units[units.IndexOf(engineer)] = engineer with { Actions = new HashSet<ActionType>(engineer.Actions) { ActionType.Man } };
        Assert.Contains(Problems(TestGame.Create() with { Units = units }), p => p.Contains("Ingeniør"));
    }

    [Fact]
    public void TrenchesMustRequireManning()
    {
        var forts = TestGame.Fortifications();
        forts[0] = forts[0] with { RequiresManning = false };
        Assert.Contains(Problems(TestGame.Create() with { Fortifications = forts }), p => p.Contains("Hurtig skyttegrav"));
    }

    [Fact]
    public void EveryFortificationMustBeBuildableBySomeUnit()
    {
        var units = TestGame.Units();
        var engineer = units.Single(u => u.Role == UnitRole.Engineer);
        units[units.IndexOf(engineer)] = engineer with { Actions = engineer.Actions.Where(a => a != ActionType.LayTrap).ToHashSet() };
        Assert.Contains(Problems(TestGame.Create() with { Units = units }), p => p.Contains("Fælder"));
    }

    [Fact]
    public void OnlyTheFortifiedTrenchHasBarbedWire()
    {
        var forts = TestGame.Fortifications();
        forts[3] = forts[3] with { IncludesBarbedWire = true };
        Assert.Contains(Problems(TestGame.Create() with { Fortifications = forts }), p => p.Contains("Minefelt"));
    }

    [Fact]
    public void AnEvenNumberOfCapitalsIsAProblem()
    {
        var regions = TestGame.Regions();
        regions[1] = regions[1] with { IsCapital = true };
        Assert.Contains(Problems(TestGame.Create(regions: regions)), p => p.Contains("ulige"));
    }

    [Fact]
    public void RoadsMustPointToExistingRegions()
    {
        var roads = TestGame.Roads();
        roads.Add(new RoadDefinition("b2", "x", 1));
        Assert.Contains(Problems(TestGame.Create(roads: roads)), p => p.Contains("b2-x"));
    }

    [Fact]
    public void EveryRegionMustBeReachableByRoad()
    {
        var roads = TestGame.Roads().Where(r => r.RegionA != "a3").ToList();
        var problems = Problems(TestGame.Create(roads: roads));
        Assert.Contains(problems, p => p.Contains("B1"));
        Assert.Contains(problems, p => p.Contains("B2"));
    }

    [Fact]
    public void EachSideNeedsAStartRegion()
    {
        var starts = TestGame.StartRegions();
        starts.Remove(Side.Enemy);
        Assert.Contains(Problems(TestGame.Create(startRegions: starts)), p => p.Contains(nameof(Side.Enemy)));
    }

    [Fact]
    public void StartRegionMustBelongToTheSide()
    {
        var starts = TestGame.StartRegions();
        starts[Side.Player] = "b1";
        Assert.Contains(Problems(TestGame.Create(startRegions: starts)), p => p.Contains("B1"));
    }

    [Fact]
    public void EachSideMustOwnACountryAtStart()
    {
        var countries = TestGame.Countries();
        countries[1] = countries[1] with { StartOwner = Side.Player };
        Assert.Contains(Problems(TestGame.Create(countries: countries)), p => p.Contains("ingen lande"));
    }

    [Fact]
    public void RegionIdsMustBeUnique()
    {
        var regions = TestGame.Regions();
        regions[4] = regions[4] with { Id = "b1" };
        Assert.Contains(Problems(TestGame.Create(regions: regions)), p => p.Contains("'b1'"));
    }
}
