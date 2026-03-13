namespace ClashGame.Data
{
    public enum ResourceType
    {
        Gold,
        Elixir,
        DarkElixir,
        Gems
    }

    public enum BuildingType
    {
        TownHall,
        GoldMine,
        ElixirCollector,
        DarkElixirDrill,
        GoldStorage,
        ElixirStorage,
        DarkElixirStorage,
        Barracks,
        ArmyCamp,
        Laboratory,
        // Defenses
        Cannon,
        ArcherTower,
        Mortar,
        AirDefense,
        WizardTower,
        Wall
    }

    public enum BuildingCategory
    {
        Resource,
        Storage,
        Army,
        Defense
    }

    public enum TroopType
    {
        Barbarian,
        Archer,
        Giant,
        Goblin,
        WallBreaker,
        Balloon,
        Wizard,
        Healer,
        Dragon,
        Pekka
    }

    public enum AttackTargetType
    {
        Any,
        Defenses,
        Resources,
        Walls,
        Ground,
        Air
    }

    public enum TroopMovementType
    {
        Ground,
        Air
    }

    public enum GameState
    {
        Village,
        Building,
        Training,
        Battle,
        BattlePrep
    }

    public enum BattleResult
    {
        None,
        Victory,
        Defeat,
        Draw
    }
}
