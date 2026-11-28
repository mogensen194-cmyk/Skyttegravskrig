using System;
using System.Linq;
using DetNyeLand.Data;
using DetNyeLand.Definitions;
using Godot;

namespace DetNyeLand;

/// <summary>
/// Første scene: indlæser spillets data, laver dem om til almindelig C# og tjekker dem.
/// Uden vindue: godot --headless --path . -- --check (slutter med kode 0, hvis alt er i orden, ellers 1).
/// </summary>
public partial class Bootstrap : Node
{
    private const string CheckArgument = "--check";

    /// <summary>Alle data til spillet. Peger på testspillet, indtil det rigtige kort findes.</summary>
    [Export] public GameData? Data { get; private set; }

    public override void _Ready()
    {
        bool ok = LoadAndCheck();
        if (OS.GetCmdlineUserArgs().Contains(CheckArgument))
            GetTree().Quit(ok ? 0 : 1);
    }

    private bool LoadAndCheck()
    {
        if (Data == null)
        {
            GD.PrintErr("Bootstrap mangler GameData.");
            return false;
        }

        GameDefinition game;
        try
        {
            game = Data.ToDefinition();
        }
        catch (InvalidOperationException e)
        {
            GD.PrintErr($"Data kan ikke læses: {e.Message}");
            return false;
        }

        var map = game.Map;
        GD.Print($"Data: {Data.ResourcePath}");
        GD.Print($"  {game.Units.Count} enheder, {game.Fortifications.Count} befæstninger, {game.Terrains.Count} terræntyper");
        GD.Print($"  Kort: {map.Countries.Count} lande, {map.Regions.Count} regioner, " +
                 $"{map.Regions.Count(r => r.IsCapital)} hovedstæder, {map.Roads.Count} veje");

        var problems = DefinitionChecks.FindProblems(game);
        foreach (var problem in problems)
            GD.PrintErr($"  Problem: {problem}");
        GD.Print(problems.Count switch
        {
            0 => "Data OK",
            1 => "1 problem i data",
            _ => $"{problems.Count} problemer i data",
        });
        return problems.Count == 0;
    }
}
