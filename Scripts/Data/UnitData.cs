using System.Linq;
using DetNyeLand.Core;
using DetNyeLand.Definitions;
using Godot;

namespace DetNyeLand.Data;

/// <summary>
/// En af de tre enheder (DESIGN.md afsnit 4). Størrelsen (100 mand eller arbejdere) står i GameRules.
/// Erfaring, niveauer og opgraderinger kommer senere (åbne spørgsmål i DESIGN.md).
/// </summary>
[GlobalClass]
public partial class UnitData : Resource
{
    [Export] public UnitRole Role { get; private set; }
    [Export] public string DisplayName { get; private set; } = "";
    [Export(PropertyHint.MultilineText)] public string Description { get; private set; } = "";

    /// <summary>Handlinger enheden kan bruge en dagshandling på. Kun enheder med Man kan bemande.</summary>
    [Export] public Godot.Collections.Array<ActionType> Actions { get; private set; } = new();

    public bool CanDo(ActionType action) => Actions.Contains(action);

    public UnitDefinition ToDefinition() => new(Role, DisplayName, Actions.ToHashSet());
}
