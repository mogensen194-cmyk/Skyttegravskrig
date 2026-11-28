using DetNyeLand.Core;
using DetNyeLand.Definitions;
using Godot;

namespace DetNyeLand.Data;

/// <summary>
/// En type befæstning (DESIGN.md afsnit 6, 8, 9 og 16). Skyttegrave findes i tre niveauer
/// med hver sin fil. Pigtråd bygges ikke for sig selv, men følger med den befæstede skyttegrav.
/// Tallene er pladsholdere.
/// </summary>
[GlobalClass]
public partial class FortificationData : Resource
{
    [Export] public FortificationKind Kind { get; private set; }

    /// <summary>Skyttegrave: 1 = hurtig, 2 = standard, 3 = befæstet. Andre befæstninger har kun niveau 1.</summary>
    [Export(PropertyHint.Range, "1,3,1")]
    public int Level { get; private set; } = 1;

    [Export] public string DisplayName { get; private set; } = "";

    /// <summary>Skyttegrave, kanoner og befæstede huse kræver bemanding. Miner og fælder er passive.</summary>
    [Export] public bool RequiresManning { get; private set; }

    /// <summary>Pigtråd følger med (kun den befæstede skyttegrav). Pigtråden er passiv.</summary>
    [Export] public bool IncludesBarbedWire { get; private set; }

    /// <summary>Handlingen, der bygger den. Hvilke enheder der kan udføre den, står i UnitData.</summary>
    [ExportGroup("Bygning")]
    [Export] public ActionType BuildAction { get; private set; }

    /// <summary>Dagshandlinger det koster at gå i gang.</summary>
    [Export(PropertyHint.Range, "1,4,1,or_greater")]
    public int ActionCost { get; private set; } = 1;

    /// <summary>Dage før den er færdig. For skyttegrave ændrer terrænets gravehastighed det.</summary>
    [Export(PropertyHint.Range, "0,30,1,or_greater,suffix:dage")]
    public int BuildDays { get; private set; } = 1;

    /// <summary>Materialer, betalt med mønter fra din pung.</summary>
    [Export(PropertyHint.Range, "0,10,1,or_greater,suffix:mønter")]
    public int CoinCost { get; private set; }

    /// <summary>Hvor godt den beskytter dem, der bemander den: 0 = intet, 1 = fuldt.</summary>
    [ExportGroup("Kamp")]
    [Export(PropertyHint.Range, "0,1,0.05")]
    public float Cover { get; private set; }

    public FortificationDefinition ToDefinition()
        => new(Kind, Level, DisplayName, RequiresManning, IncludesBarbedWire, BuildAction, ActionCost, BuildDays, CoinCost, Cover);
}
