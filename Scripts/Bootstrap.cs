using System;
using System.Linq;
using DetNyeLand.Campaign;
using DetNyeLand.Core;
using DetNyeLand.Data;
using DetNyeLand.Definitions;
using Godot;

namespace DetNyeLand;

/// <summary>
/// Første scene: indlæser spillets data, laver dem om til almindelig C#, tjekker dem
/// og opstiller kampagnen på dag 1.
/// Uden vindue: godot --headless --path . -- --check (slutter med kode 0, hvis alt er i orden, ellers 1).
/// </summary>
public partial class Bootstrap : Node
{
    private const string CheckArgument = "--check";

    /// <summary>Alle data til spillet. Peger på testspillet, indtil det rigtige kort findes.</summary>
    [Export] public GameData? Data { get; private set; }

    public override void _Ready()
    {
        var game = LoadAndCheck();
        if (game != null)
            PrintStart(game, CampaignSetup.CreateStart(game));
        if (OS.GetCmdlineUserArgs().Contains(CheckArgument))
            GetTree().Quit(game != null ? 0 : 1);
    }

    /// <summary>Spillets data som almindelig C#, eller null hvis de ikke kan læses eller har problemer.</summary>
    private GameDefinition? LoadAndCheck()
    {
        if (Data == null)
        {
            GD.PrintErr("Bootstrap mangler GameData.");
            return null;
        }

        GameDefinition game;
        try
        {
            game = Data.ToDefinition();
        }
        catch (InvalidOperationException e)
        {
            GD.PrintErr($"Data kan ikke læses: {e.Message}");
            return null;
        }

        var map = game.Map;
        GD.Print($"Data: {Data.ResourcePath}");
        GD.Print($"  {game.Units.Count} enheder, {game.Fortifications.Count} befæstninger, {game.Terrains.Count} terræntyper");
        GD.Print($"  Kort: {map.Countries.Count} lande, {map.Regions.Count} regioner, " +
                 $"{Capitals(map.Regions.Count(r => r.IsCapital))}, {map.Roads.Count} veje");

        var problems = DefinitionChecks.FindProblems(game);
        foreach (var problem in problems)
            GD.PrintErr($"  Problem: {problem}");
        GD.Print(problems.Count switch
        {
            0 => "Data OK",
            1 => "1 problem i data",
            _ => $"{problems.Count} problemer i data",
        });
        return problems.Count == 0 ? game : null;
    }

    private static void PrintStart(GameDefinition game, CampaignState state)
    {
        GD.Print($"Start, dag {state.Day}:");
        foreach (var (side, sideState) in state.Sides)
        {
            var owned = state.RegionsOwnedBy(side).Select(game.Map.Region).ToList();
            var unitRegions = sideState.Units.Select(u => game.Map.Region(u.RegionId).DisplayName).Distinct();
            GD.Print($"  {SideName(side)}: {owned.Count} regioner ({Capitals(owned.Count(r => r.IsCapital))}), " +
                     $"{sideState.Coins} mønter, enhederne står i {string.Join(", ", unitRegions)}");
        }
    }

    private static string SideName(Side side) => side == Side.Player ? "Du" : "Fjenden";

    private static string Capitals(int count) => count == 1 ? "1 hovedstad" : $"{count} hovedstæder";
}
