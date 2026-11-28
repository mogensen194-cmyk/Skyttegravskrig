using DetNyeLand.Core;
using DetNyeLand.Definitions;

namespace DetNyeLand.Tests;

/// <summary>
/// Et lille, gyldigt testspil i almindelig C#: land A (A1 er hovedstad, A2, A3) og land B (B1, B2)
/// på én lang vej A1-A2-A3-B1-B2. Du ejer land A og starter i A1; fjenden ejer land B og starter i B1.
/// Tallene er de samme som standardværdierne i GameRules.
/// </summary>
public static class TestGame
{
    public static RulesDefinition Rules() => new()
    {
        ActionsPerDay = 3,
        BattleMinutesPerDay = 1f,
        SoldierUnitSize = 100,
        EngineerUnitSize = 100,
        CoinsPerRegion = 1,
        IncomeIntervalDays = 60,
        FirstIncomeDay = 1,
        ManningSlotsPerRegion = 1,
        MenPerManningSlot = 5,
        MineStrengthLoss = 0.1f,
        MaxReinforcementDistanceDays = 15,
        FortificationVisibilityRegions = 3,
        BattleTimeLimitDays = 30,
        RetreatCooldownDays = 7,
        RetreatLevelLoss = 1,
        ScoreCheckIntervalDays = 60,
        CapitalLeadRequired = 1,
        DoomsdayClockDays = 60,
        AttackerPriorityDays = 7,
        NoMansLandRecoveryDays = 14,
        NoMansLandCleanupActions = 3,
        CaptureHoldDays = 3,
        CapturedFortificationCoverFactor = 0.5f,
    };

    public static List<UnitDefinition> Units() =>
    [
        new(UnitRole.Soldier, "Soldater", new HashSet<ActionType> { ActionType.Move, ActionType.Capture, ActionType.Man }),
        new(UnitRole.Engineer, "Ingeniør", new HashSet<ActionType>
            { ActionType.Move, ActionType.Dig, ActionType.LayMine, ActionType.LayTrap, ActionType.Fortify, ActionType.ClearNoMansLand }),
        new(UnitRole.AdvancedEngineer, "Avanceret ingeniør", new HashSet<ActionType>
            { ActionType.Move, ActionType.ClearMines, ActionType.Dig, ActionType.SetupCannon, ActionType.Scout, ActionType.ClearNoMansLand }),
    ];

    public static List<FortificationDefinition> Fortifications() =>
    [
        new(FortificationKind.Trench, 1, "Hurtig skyttegrav", true, false, ActionType.Dig, 1, 1, 0, 0.3f),
        new(FortificationKind.Trench, 2, "Skyttegrav", true, false, ActionType.Dig, 1, 3, 1, 0.5f),
        new(FortificationKind.Trench, 3, "Befæstet skyttegrav", true, true, ActionType.Dig, 1, 6, 2, 0.7f),
        new(FortificationKind.Mine, 1, "Minefelt", false, false, ActionType.LayMine, 1, 1, 1, 0f),
        new(FortificationKind.Trap, 1, "Fælder", false, false, ActionType.LayTrap, 1, 1, 1, 0f),
        new(FortificationKind.FortifiedBuilding, 1, "Befæstet hus", true, false, ActionType.Fortify, 1, 3, 2, 0.6f),
        new(FortificationKind.Cannon, 1, "Kanonstilling", true, false, ActionType.SetupCannon, 2, 2, 3, 0.2f),
    ];

    public static List<TerrainDefinition> Terrains() =>
    [
        new(TerrainType.Grass, "Græs", 1.5f, 0.2f),
        new(TerrainType.Forest, "Skov", 0.5f, 0.8f),
        new(TerrainType.Urban, "By", 1f, 0.5f),
    ];

    public static List<CountryDefinition> Countries() =>
    [
        new("a", "Land A", ["a1", "a2", "a3"], Side.Player),
        new("b", "Land B", ["b1", "b2"], Side.Enemy),
    ];

    public static List<RegionDefinition> Regions() =>
    [
        new("a1", "A1", "a", TerrainType.Urban, IsCapital: true, FortificationSlots: 5),
        new("a2", "A2", "a", TerrainType.Grass, IsCapital: false, FortificationSlots: 3),
        new("a3", "A3", "a", TerrainType.Forest, IsCapital: false, FortificationSlots: 3),
        new("b1", "B1", "b", TerrainType.Grass, IsCapital: false, FortificationSlots: 3),
        new("b2", "B2", "b", TerrainType.Forest, IsCapital: false, FortificationSlots: 3),
    ];

    public static List<RoadDefinition> Roads() =>
    [
        new("a1", "a2", 1),
        new("a2", "a3", 2),
        new("a3", "b1", 1),
        new("b1", "b2", 1),
    ];

    public static Dictionary<Side, string> StartRegions() => new() { [Side.Player] = "a1", [Side.Enemy] = "b1" };

    public static GameDefinition Create(
        List<CountryDefinition>? countries = null,
        List<RegionDefinition>? regions = null,
        List<RoadDefinition>? roads = null,
        Dictionary<Side, string>? startRegions = null)
        => new(Rules(), Units(), Fortifications(), Terrains(),
               new MapDefinition(countries ?? Countries(), regions ?? Regions(), roads ?? Roads(), startRegions ?? StartRegions()));
}
