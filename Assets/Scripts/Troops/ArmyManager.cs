using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ClashGame.Data;
using ClashGame.Buildings;
using ClashGame.Resources;

namespace ClashGame.Troops
{
    [Serializable]
    public class TrainingSlot
    {
        public TroopData troopData;
        public int level;
        public float trainingTimeRemaining;
        public float trainingTotalTime;
        public bool isComplete;
    }

    public class ArmyManager : MonoBehaviour
    {
        public static ArmyManager Instance { get; private set; }

        public event Action OnArmyChanged;

        private List<TrainingSlot> _trainingQueue = new List<TrainingSlot>();
        private Dictionary<TroopType, int> _trainedTroops = new Dictionary<TroopType, int>();
        private Dictionary<TroopType, int> _troopLevels = new Dictionary<TroopType, int>();

        public IReadOnlyList<TrainingSlot> TrainingQueue => _trainingQueue;
        public IReadOnlyDictionary<TroopType, int> TrainedTroops => _trainedTroops;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            foreach (TroopType type in Enum.GetValues(typeof(TroopType)))
            {
                _trainedTroops[type] = 0;
                _troopLevels[type] = 0;
            }
        }

        private void Update()
        {
            ProcessTrainingQueue();
        }

        public int GetCurrentArmySize()
        {
            int total = 0;
            foreach (var kvp in _trainedTroops)
            {
                total += kvp.Value; // Simplified - should multiply by housing space
            }
            return total;
        }

        public int GetMaxArmySize()
        {
            return BuildingManager.Instance?.GetTotalArmyCampCapacity() ?? 20;
        }

        public bool CanTrainTroop(TroopData data)
        {
            var levelData = data.GetLevelData(GetTroopLevel(data.troopType));
            int pendingCount = _trainingQueue.Count(s => !s.isComplete);
            int currentSize = GetCurrentArmySize() + pendingCount;

            if (currentSize + levelData.housingSpace > GetMaxArmySize())
                return false;

            return ResourceManager.Instance.HasEnough(levelData.trainingCostType, levelData.trainingCost);
        }

        public bool TrainTroop(TroopData data)
        {
            if (!CanTrainTroop(data)) return false;

            int level = GetTroopLevel(data.troopType);
            var levelData = data.GetLevelData(level);

            if (!ResourceManager.Instance.TrySpend(levelData.trainingCostType, levelData.trainingCost))
                return false;

            var slot = new TrainingSlot
            {
                troopData = data,
                level = level,
                trainingTimeRemaining = levelData.trainingTimeSeconds,
                trainingTotalTime = levelData.trainingTimeSeconds,
                isComplete = false
            };

            _trainingQueue.Add(slot);
            OnArmyChanged?.Invoke();
            return true;
        }

        private void ProcessTrainingQueue()
        {
            if (_trainingQueue.Count == 0) return;

            var current = _trainingQueue.FirstOrDefault(s => !s.isComplete);
            if (current == null) return;

            current.trainingTimeRemaining -= Time.deltaTime;
            if (current.trainingTimeRemaining <= 0)
            {
                current.isComplete = true;
                _trainedTroops[current.troopData.troopType]++;
                _trainingQueue.Remove(current);
                OnArmyChanged?.Invoke();
            }
        }

        public int GetTroopLevel(TroopType type)
        {
            return _troopLevels.ContainsKey(type) ? _troopLevels[type] : 0;
        }

        public void UpgradeTroop(TroopType type)
        {
            if (!_troopLevels.ContainsKey(type))
                _troopLevels[type] = 0;
            _troopLevels[type]++;
        }

        public bool UseTroop(TroopType type)
        {
            if (_trainedTroops.ContainsKey(type) && _trainedTroops[type] > 0)
            {
                _trainedTroops[type]--;
                OnArmyChanged?.Invoke();
                return true;
            }
            return false;
        }

        public void ClearArmy()
        {
            foreach (var key in _trainedTroops.Keys.ToList())
            {
                _trainedTroops[key] = 0;
            }
            _trainingQueue.Clear();
            OnArmyChanged?.Invoke();
        }

        public Dictionary<TroopType, int> GetArmySnapshot()
        {
            return new Dictionary<TroopType, int>(_trainedTroops);
        }
    }
}
