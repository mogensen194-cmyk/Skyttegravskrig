using DetNyeLand.Definitions;
using Godot;

namespace DetNyeLand.Data;

/// <summary>Alle globale tal ét sted. Justér dem i inspectoren, ikke i kode.</summary>
[GlobalClass]
public partial class GameRules : Resource
{
    [ExportGroup("Tid")]
    [Export(PropertyHint.Range, "1,10,1,or_greater")]
    public int ActionsPerDay { get; private set; } = 3;

    /// <summary>Minutter i et RTS-slag, der svarer til én dag på kortet.</summary>
    [Export(PropertyHint.Range, "0.1,10,0.1,or_greater,suffix:min")]
    public float BattleMinutesPerDay { get; private set; } = 1f;

    /// <summary>En soldaterenhed er altid dette antal mand (fast tal for enkel matematik).</summary>
    [ExportGroup("Enheder")]
    [Export(PropertyHint.Range, "1,1000,1,or_greater,suffix:mand")]
    public int SoldierUnitSize { get; private set; } = 100;

    /// <summary>Ingeniørenheder er arbejdere, ikke soldater. Også 100.</summary>
    [Export(PropertyHint.Range, "1,1000,1,or_greater,suffix:mand")]
    public int EngineerUnitSize { get; private set; } = 100;

    /// <summary>Mønter pr. ejet region pr. udbetaling. De går i én fælles pung.</summary>
    [ExportGroup("Økonomi og bemanding")]
    [Export(PropertyHint.Range, "0,10,1,or_greater")]
    public int CoinsPerRegion { get; private set; } = 1;

    /// <summary>Dage mellem udbetalinger (besluttet: hver 60. dag).</summary>
    [Export(PropertyHint.Range, "1,365,1,or_greater,suffix:dage")]
    public int IncomeIntervalDays { get; private set; } = 60;

    /// <summary>Dagen for første udbetaling (besluttet: 1 = ved start). Derefter hver IncomeIntervalDays dag.</summary>
    [Export(PropertyHint.Range, "1,365,1,or_greater")]
    public int FirstIncomeDay { get; private set; } = 1;

    /// <summary>Bemandinger (grupper) pr. ejet region i et land.</summary>
    [Export(PropertyHint.Range, "0,10,1,or_greater")]
    public int ManningSlotsPerRegion { get; private set; } = 1;

    /// <summary>Mand pr. bemanding (fx 3 ved maskingevær og 2 ved kanon).</summary>
    [Export(PropertyHint.Range, "1,20,1,or_greater,suffix:mand")]
    public int MenPerManningSlot { get; private set; } = 5;

    /// <summary>Andel af en enheds styrke en mine tager (0.1 = 10%).</summary>
    [ExportGroup("Miner")]
    [Export(PropertyHint.Range, "0,1,0.01")]
    public float MineStrengthLoss { get; private set; } = 0.1f;

    /// <summary>Maks. afstand (i dage) en forstærkning kan komme fra.</summary>
    [ExportGroup("Hjælp og forstærkning")]
    [Export(PropertyHint.Range, "0,60,1,or_greater,suffix:dage")]
    public int MaxReinforcementDistanceDays { get; private set; } = 15;

    /// <summary>Inden for så mange regioner kan man se fjendens befæstninger (ikke bemanding).</summary>
    [ExportGroup("Synlighed")]
    [Export(PropertyHint.Range, "0,10,1,or_greater,suffix:regioner")]
    public int FortificationVisibilityRegions { get; private set; } = 3;

    /// <summary>Efter så mange dage (minutter i RTS) vinder forsvaret.</summary>
    [ExportGroup("Slag")]
    [Export(PropertyHint.Range, "1,120,1,or_greater,suffix:dage")]
    public int BattleTimeLimitDays { get; private set; } = 30;

    /// <summary>Dage en tilbagetrukket enhed ikke kan angribe.</summary>
    [ExportGroup("Tilbagetrækning")]
    [Export(PropertyHint.Range, "0,60,1,or_greater,suffix:dage")]
    public int RetreatCooldownDays { get; private set; } = 7;

    /// <summary>Niveauer en enhed mister ved tilbagetrækning.</summary>
    [Export(PropertyHint.Range, "0,5,1,or_greater")]
    public int RetreatLevelLoss { get; private set; } = 1;

    /// <summary>Dage mellem sponsorernes pointtælling af hovedstæder.</summary>
    [ExportGroup("Sejr")]
    [Export(PropertyHint.Range, "1,365,1,or_greater,suffix:dage")]
    public int ScoreCheckIntervalDays { get; private set; } = 60;

    /// <summary>Hvor mange hovedstæder en side skal føre med, før dommedagsuret starter for den anden.</summary>
    [Export(PropertyHint.Range, "1,5,1,or_greater")]
    public int CapitalLeadRequired { get; private set; } = 1;

    /// <summary>Dage dommedagsuret løber. Er man stadig bagud ved næste tælling, taber man.</summary>
    [Export(PropertyHint.Range, "1,365,1,or_greater,suffix:dage")]
    public int DoomsdayClockDays { get; private set; } = 60;

    /// <summary>Dage angriberen har første ret til en tabt region.</summary>
    [ExportGroup("Erobring og ingenmandsland")]
    [Export(PropertyHint.Range, "0,60,1,or_greater,suffix:dage")]
    public int AttackerPriorityDays { get; private set; } = 7;

    /// <summary>Dage før ingenmandsland genopstår af sig selv.</summary>
    [Export(PropertyHint.Range, "1,60,1,or_greater,suffix:dage")]
    public int NoMansLandRecoveryDays { get; private set; } = 14;

    /// <summary>Handlinger det koster at rydde ingenmandsland hurtigt.</summary>
    [Export(PropertyHint.Range, "1,10,1,or_greater")]
    public int NoMansLandCleanupActions { get; private set; } = 3;

    /// <summary>Dage en erobret region skal holdes, før den tæller som din.</summary>
    [Export(PropertyHint.Range, "0,30,1,or_greater,suffix:dage")]
    public int CaptureHoldDays { get; private set; } = 3;

    /// <summary>Cover i en overtaget grav, til en ingeniør har vendt den.</summary>
    [ExportGroup("Overtagne stillinger")]
    [Export(PropertyHint.Range, "0,1,0.05")]
    public float CapturedFortificationCoverFactor { get; private set; } = 0.5f;

    public RulesDefinition ToDefinition() => new()
    {
        ActionsPerDay = ActionsPerDay,
        BattleMinutesPerDay = BattleMinutesPerDay,
        SoldierUnitSize = SoldierUnitSize,
        EngineerUnitSize = EngineerUnitSize,
        CoinsPerRegion = CoinsPerRegion,
        IncomeIntervalDays = IncomeIntervalDays,
        FirstIncomeDay = FirstIncomeDay,
        ManningSlotsPerRegion = ManningSlotsPerRegion,
        MenPerManningSlot = MenPerManningSlot,
        MineStrengthLoss = MineStrengthLoss,
        MaxReinforcementDistanceDays = MaxReinforcementDistanceDays,
        FortificationVisibilityRegions = FortificationVisibilityRegions,
        BattleTimeLimitDays = BattleTimeLimitDays,
        RetreatCooldownDays = RetreatCooldownDays,
        RetreatLevelLoss = RetreatLevelLoss,
        ScoreCheckIntervalDays = ScoreCheckIntervalDays,
        CapitalLeadRequired = CapitalLeadRequired,
        DoomsdayClockDays = DoomsdayClockDays,
        AttackerPriorityDays = AttackerPriorityDays,
        NoMansLandRecoveryDays = NoMansLandRecoveryDays,
        NoMansLandCleanupActions = NoMansLandCleanupActions,
        CaptureHoldDays = CaptureHoldDays,
        CapturedFortificationCoverFactor = CapturedFortificationCoverFactor,
    };
}
