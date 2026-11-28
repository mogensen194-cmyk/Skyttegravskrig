using System;
using System.Collections.Generic;
using System.Linq;
using DetNyeLand.Core;

namespace DetNyeLand.Definitions;

/// <summary>
/// Tjekker, at data følger reglerne i DESIGN.md og CLAUDE.md. Giver en liste med problemer;
/// en tom liste betyder, at alt er i orden.
/// </summary>
public static class DefinitionChecks
{
    private const int TrenchLevels = 3;

    public static IReadOnlyList<string> FindProblems(GameDefinition game)
    {
        var problems = new List<string>();
        CheckRules(game.Rules, problems);
        CheckUnits(game, problems);
        CheckFortifications(game, problems);
        CheckMap(game, problems);
        CheckStart(game.Map, problems);
        return problems;
    }

    private static void CheckRules(RulesDefinition rules, List<string> problems)
    {
        if (rules.ActionsPerDay < 1)
            problems.Add("Der skal være mindst 1 handling pr. dag.");
        if (rules.IncomeIntervalDays < 1)
            problems.Add("Der skal være mindst 1 dag mellem udbetalinger.");
        if (rules.FirstIncomeDay < 1)
            problems.Add("Første udbetaling skal være dag 1 eller senere.");
    }

    private static void CheckUnits(GameDefinition game, List<string> problems)
    {
        // DESIGN.md afsnit 4: de tre enheder findes hele spillet, én af hver
        foreach (var role in Enum.GetValues<UnitRole>())
        {
            int count = game.Units.Count(u => u.Role == role);
            if (count != 1)
                problems.Add($"Der skal være præcis én enhed af typen {role}, men der er {count}.");
        }

        // Kerneregel: ingeniører bemander ikke
        foreach (var unit in game.Units.Where(u => u.Role != UnitRole.Soldier && u.CanDo(ActionType.Man)))
            problems.Add($"{unit.DisplayName} må ikke kunne bemande (kun soldater bemander).");
    }

    private static void CheckFortifications(GameDefinition game, List<string> problems)
    {
        foreach (var f in game.Fortifications)
        {
            // Kerneregel: skyttegrave, kanoner og befæstede huse kræver bemanding; resten er passive
            bool shouldBeManned = f.Kind is FortificationKind.Trench or FortificationKind.Cannon or FortificationKind.FortifiedBuilding;
            if (f.RequiresManning != shouldBeManned)
                problems.Add(shouldBeManned
                    ? $"{f.DisplayName} skal kræve bemanding."
                    : $"{f.DisplayName} er passiv og må ikke kræve bemanding.");

            if (!game.Units.Any(u => u.CanDo(f.BuildAction)))
                problems.Add($"Ingen enhed kan bygge {f.DisplayName} (handlingen {f.BuildAction}).");

            // Besluttet: pigtråd bygges ikke for sig selv, men følger med den befæstede skyttegrav
            if (f.Kind == FortificationKind.BarbedWire)
                problems.Add($"{f.DisplayName}: pigtråd bygges ikke for sig selv.");
            bool isFortifiedTrench = f.Kind == FortificationKind.Trench && f.Level == TrenchLevels;
            if (f.IncludesBarbedWire != isFortifiedTrench)
                problems.Add(isFortifiedTrench
                    ? $"{f.DisplayName} skal have pigtråd."
                    : $"Kun den befæstede skyttegrav har pigtråd, ikke {f.DisplayName}.");
        }

        // DESIGN.md afsnit 8: tre niveauer af skyttegrave
        var levels = game.Fortifications.Where(f => f.Kind == FortificationKind.Trench).Select(f => f.Level).Order();
        if (!levels.SequenceEqual(Enumerable.Range(1, TrenchLevels)))
            problems.Add($"Skyttegrave skal findes i præcis {TrenchLevels} niveauer (1-{TrenchLevels}).");
    }

    private static void CheckMap(GameDefinition game, List<string> problems)
    {
        var map = game.Map;

        foreach (var id in Duplicates(map.Regions.Select(r => r.Id)))
            problems.Add($"Region-id'et '{id}' findes flere gange.");
        foreach (var id in Duplicates(map.Countries.Select(c => c.Id)))
            problems.Add($"Lande-id'et '{id}' findes flere gange.");
        foreach (var id in Duplicates(map.Countries.SelectMany(c => c.RegionIds)))
            problems.Add($"Regionen '{id}' hører til flere lande.");
        foreach (var type in Duplicates(game.Terrains.Select(t => t.Type)))
            problems.Add($"Terrænet {type} findes flere gange.");

        foreach (var region in map.Regions)
        {
            if (!map.Countries.Any(c => c.Id == region.CountryId && c.RegionIds.Contains(region.Id)))
                problems.Add($"{region.DisplayName} hører ikke til et land.");
            if (!game.Terrains.Any(t => t.Type == region.Terrain))
                problems.Add($"{region.DisplayName} bruger terrænet {region.Terrain}, som ikke findes i data.");
        }

        foreach (var road in map.Roads)
        {
            if (!map.HasRegion(road.RegionA) || !map.HasRegion(road.RegionB))
                problems.Add($"Vejen {road.RegionA}-{road.RegionB} går til en region, der ikke findes.");
            else if (road.RegionA == road.RegionB)
                problems.Add($"Vejen fra {road.RegionA} går til sig selv.");
            if (road.DistanceDays < 1)
                problems.Add($"Vejen {road.RegionA}-{road.RegionB} skal være mindst 1 dag lang.");
        }
        var roadPairs = map.Roads.Select(r => string.CompareOrdinal(r.RegionA, r.RegionB) < 0 ? (r.RegionA, r.RegionB) : (r.RegionB, r.RegionA));
        foreach (var (a, b) in Duplicates(roadPairs))
            problems.Add($"Vejen {a}-{b} findes flere gange.");

        // DESIGN.md afsnit 18: kortet har et ulige antal hovedstæder
        int capitals = map.Regions.Count(r => r.IsCapital);
        if (capitals % 2 == 0)
            problems.Add($"Kortet skal have et ulige antal hovedstæder, men har {capitals}.");

        // Alle regioner skal kunne nås ad veje
        if (map.Regions.Count > 0)
        {
            var reached = new HashSet<string> { map.Regions[0].Id };
            var queue = new Queue<string>(reached);
            while (queue.Count > 0)
                foreach (var (next, _) in map.Neighbours(queue.Dequeue()))
                    if (reached.Add(next))
                        queue.Enqueue(next);
            foreach (var region in map.Regions.Where(r => !reached.Contains(r.Id)))
                problems.Add($"{region.DisplayName} kan ikke nås ad veje fra resten af kortet.");
        }
    }

    private static void CheckStart(MapDefinition map, List<string> problems)
    {
        // Hver side skal eje mindst ét land og starte i en region, den selv ejer
        foreach (var side in Enum.GetValues<Side>())
        {
            if (!map.Countries.Any(c => c.StartOwner == side))
                problems.Add($"{side} ejer ingen lande ved start.");

            if (!map.StartRegions.TryGetValue(side, out var startId) || !map.HasRegion(startId))
            {
                problems.Add($"{side} mangler en startregion, der findes på kortet.");
                continue;
            }
            var start = map.Region(startId);
            if (!map.HasCountry(start.CountryId) || map.Country(start.CountryId).StartOwner != side)
                problems.Add($"Startregionen for {side} ({start.DisplayName}) ejes ikke af {side} ved start.");
        }
    }

    private static IEnumerable<T> Duplicates<T>(IEnumerable<T> items)
        => items.GroupBy(x => x).Where(g => g.Count() > 1).Select(g => g.Key);
}
