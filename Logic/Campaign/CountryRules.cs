using System;

namespace DetNyeLand.Campaign;

/// <summary>
/// Regler for økonomi og bemanding pr. land. Ren C# uden Godot,
/// så den kan testes uden at køre spillet.
/// Hver ejet region giver mønter og bemandinger.
/// </summary>
public static class CountryRules
{
    /// <summary>Mønter pr. udbetaling. Alle ejede regioner tæller, og mønterne går i én fælles pung.</summary>
    public static int Coins(int ownedRegions, int coinsPerRegion)
        => Math.Max(0, ownedRegions) * coinsPerRegion;

    /// <summary>Er der udbetaling i dag? Første gang på firstIncomeDay, derefter hver intervalDays dag.</summary>
    public static bool IsPayday(int day, int firstIncomeDay, int intervalDays)
        => day >= firstIncomeDay && (day - firstIncomeDay) % Math.Max(1, intervalDays) == 0;

    /// <summary>Antal bemandinger (grupper på 5 mand) en side har i et land.</summary>
    public static int ManningPool(int ownedRegionsInCountry, int slotsPerRegion)
        => Math.Max(0, ownedRegionsInCountry) * slotsPerRegion;

    public static int MenInManning(int slots, int menPerSlot)
        => Math.Max(0, slots) * menPerSlot;

    /// <summary>Hvor mange placerede bemandinger der skal fjernes, når puljen er blevet mindre.</summary>
    public static int ExcessManning(int placedSlots, int pool)
        => Math.Max(0, placedSlots - pool);
}
