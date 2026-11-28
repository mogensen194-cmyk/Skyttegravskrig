using System;

namespace DetNyeLand.Campaign;

/// <summary>
/// Regler for økonomi og bemanding pr. land. Ren C# uden Godot,
/// så den kan testes uden at køre spillet.
/// Hver ejet region giver mønter og bemandinger.
/// </summary>
public static class CountryRules
{
    public static int Coins(int ownedRegions, int coinsPerRegion)
        => Math.Max(0, ownedRegions) * coinsPerRegion;

    /// <summary>Antal bemandinger (grupper på 5 mand) en side har i et land.</summary>
    public static int ManningPool(int ownedRegionsInCountry, int slotsPerRegion)
        => Math.Max(0, ownedRegionsInCountry) * slotsPerRegion;

    public static int MenInManning(int slots, int menPerSlot)
        => Math.Max(0, slots) * menPerSlot;

    /// <summary>Hvor mange placerede bemandinger der skal fjernes, når puljen er blevet mindre.</summary>
    public static int ExcessManning(int placedSlots, int pool)
        => Math.Max(0, placedSlots - pool);
}
