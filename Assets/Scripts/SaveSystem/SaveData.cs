using System;
using System.Collections.Generic;
using ClashGame.Data;

namespace ClashGame.SaveSystem
{
    [Serializable]
    public class SaveData
    {
        public string playerName;
        public int trophies;
        public long lastSaveTimestamp;

        public Dictionary<ResourceType, int> resources = new Dictionary<ResourceType, int>();
        public List<BuildingSaveData> buildings = new List<BuildingSaveData>();
        public Dictionary<TroopType, int> troopLevels = new Dictionary<TroopType, int>();
        public Dictionary<TroopType, int> trainedTroops = new Dictionary<TroopType, int>();
    }

    [Serializable]
    public class BuildingSaveData
    {
        public string buildingDataName; // ScriptableObject name reference
        public BuildingType buildingType;
        public int level;
        public int gridX;
        public int gridZ;
        public float constructionTimeRemaining;
        public float uncollectedResources;
    }
}
