using System.Collections.Generic;
using DetNyeLand.Core;

namespace DetNyeLand.Definitions;

/// <summary>En enhedstype som almindelig C# (laves fra UnitData).</summary>
public sealed record UnitDefinition(UnitRole Role, string DisplayName, IReadOnlySet<ActionType> Actions)
{
    public bool CanDo(ActionType action) => Actions.Contains(action);
}
