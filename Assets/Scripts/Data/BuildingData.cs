using UnityEngine;

namespace ClashGame.Data
{
    [CreateAssetMenu(fileName = "NewBuilding", menuName = "ClashGame/Building Data")]
    public class BuildingData : ScriptableObject
    {
        public string buildingName;
        public BuildingType buildingType;
        public BuildingCategory category;
        public Sprite icon;
        public GameObject prefab;

        [Header("Grid")]
        public int gridWidth = 1;
        public int gridHeight = 1;

        [Header("Levels")]
        public BuildingLevelData[] levels;

        public BuildingLevelData GetLevelData(int level)
        {
            if (level < 0 || level >= levels.Length)
                return levels[levels.Length - 1];
            return levels[level];
        }

        public int MaxLevel => levels.Length;
    }

    [System.Serializable]
    public class BuildingLevelData
    {
        public int hitpoints;
        public int buildCost;
        public ResourceType buildCostType;
        public float buildTimeSeconds;

        [Header("Production (Resource Buildings)")]
        public float productionPerHour;
        public ResourceType productionType;

        [Header("Storage")]
        public int storageCapacity;

        [Header("Defense")]
        public float damage;
        public float attackSpeed;
        public float range;
        public bool canAttackAir;

        [Header("Army")]
        public int troopCapacity;

        [Header("Visuals")]
        public Sprite buildingSprite;
        public GameObject levelPrefab;
    }
}
