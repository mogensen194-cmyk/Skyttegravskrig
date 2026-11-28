namespace DetNyeLand.Core;

public enum UnitRole { Soldier, Engineer, AdvancedEngineer }

/// <summary>Is og Desert er udskudt til senere versioner.</summary>
public enum TerrainType { Grass, Forest, Urban, Ice, Desert }

public enum FortificationKind { Trench, Mine, Trap, BarbedWire, FortifiedBuilding, Cannon }

public enum ActionType
{
    Move, Dig, LayMine, LayTrap, Fortify,
    Man, Capture, ClearMines, Scout, SetupCannon, ClearNoMansLand
}

public enum RegionState { Owned, Contested, NoMansLand }

public enum Side { Player, Enemy }
