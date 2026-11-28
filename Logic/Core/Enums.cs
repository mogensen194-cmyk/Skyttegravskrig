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

/// <summary>En regions status. Ingenmandsland giver hverken indkomst eller bemanding.</summary>
public enum RegionStatus { Owned, Contested, NoMansLand }

public enum Side { Player, Enemy }
