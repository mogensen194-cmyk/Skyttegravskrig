using DetNyeLand.Core;

namespace DetNyeLand.Definitions;

/// <summary>En befæstningstype som almindelig C# (laves fra FortificationData).</summary>
public sealed record FortificationDefinition(
    FortificationKind Kind,
    int Level,
    string DisplayName,
    bool RequiresManning,
    bool IncludesBarbedWire,
    ActionType BuildAction,
    int ActionCost,
    int BuildDays,
    int CoinCost,
    float Cover);
