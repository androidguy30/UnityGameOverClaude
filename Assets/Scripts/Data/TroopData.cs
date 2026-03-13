using UnityEngine;

namespace ClashGame.Data
{
    [CreateAssetMenu(fileName = "NewTroop", menuName = "ClashGame/Troop Data")]
    public class TroopData : ScriptableObject
    {
        public string troopName;
        public TroopType troopType;
        public Sprite icon;
        public GameObject prefab;

        [Header("Target Preference")]
        public AttackTargetType preferredTarget;
        public TroopMovementType movementType;

        [Header("Levels")]
        public TroopLevelData[] levels;

        public TroopLevelData GetLevelData(int level)
        {
            if (level < 0 || level >= levels.Length)
                return levels[levels.Length - 1];
            return levels[level];
        }

        public int MaxLevel => levels.Length;
    }

    [System.Serializable]
    public class TroopLevelData
    {
        public int hitpoints;
        public float damage;
        public float attackSpeed;
        public float moveSpeed;
        public float range;
        public int housingSpace;

        [Header("Training")]
        public int trainingCost;
        public ResourceType trainingCostType;
        public float trainingTimeSeconds;

        [Header("Upgrade")]
        public int upgradeCost;
        public ResourceType upgradeCostType;
        public float upgradeTimeSeconds;
    }
}
