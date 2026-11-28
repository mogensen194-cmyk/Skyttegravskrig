namespace DetNyeLand.Definitions;

/// <summary>
/// Alle globale tal som almindelig C#. Laves fra GameRules.tres, hvor forklaringerne står.
/// Alle felter er required, så compileren fanger det, hvis oversættelsen glemmer et.
/// </summary>
public sealed record RulesDefinition
{
    // Tid
    public required int ActionsPerDay { get; init; }
    public required float BattleMinutesPerDay { get; init; }

    // Enheder
    public required int SoldierUnitSize { get; init; }
    public required int EngineerUnitSize { get; init; }

    // Økonomi og bemanding
    public required int CoinsPerRegion { get; init; }
    public required int IncomeIntervalDays { get; init; }
    public required int FirstIncomeDay { get; init; }
    public required int ManningSlotsPerRegion { get; init; }
    public required int MenPerManningSlot { get; init; }

    // Miner
    public required float MineStrengthLoss { get; init; }

    // Hjælp og forstærkning
    public required int MaxReinforcementDistanceDays { get; init; }

    // Synlighed
    public required int FortificationVisibilityRegions { get; init; }

    // Slag
    public required int BattleTimeLimitDays { get; init; }

    // Tilbagetrækning
    public required int RetreatCooldownDays { get; init; }
    public required int RetreatLevelLoss { get; init; }

    // Sejr
    public required int ScoreCheckIntervalDays { get; init; }
    public required int CapitalLeadRequired { get; init; }
    public required int DoomsdayClockDays { get; init; }

    // Erobring og ingenmandsland
    public required int AttackerPriorityDays { get; init; }
    public required int NoMansLandRecoveryDays { get; init; }
    public required int NoMansLandCleanupActions { get; init; }
    public required int CaptureHoldDays { get; init; }

    // Overtagne stillinger
    public required float CapturedFortificationCoverFactor { get; init; }
}
