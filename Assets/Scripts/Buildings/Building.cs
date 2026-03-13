using System;
using UnityEngine;
using ClashGame.Data;
using ClashGame.Resources;

namespace ClashGame.Buildings
{
    public class Building : MonoBehaviour
    {
        public BuildingData buildingData;
        public int currentLevel = 0;
        public int gridX;
        public int gridZ;

        public bool IsConstructing { get; private set; }
        public float ConstructionTimeRemaining { get; private set; }
        public float ConstructionTotalTime { get; private set; }

        // Resource production
        private float _uncollectedResources;
        private float _lastCollectTime;

        public event Action<Building> OnConstructionComplete;
        public event Action<Building> OnUpgradeComplete;

        public BuildingLevelData CurrentLevelData => buildingData.GetLevelData(currentLevel);

        public void Initialize(BuildingData data, int gx, int gz)
        {
            buildingData = data;
            gridX = gx;
            gridZ = gz;
            currentLevel = 0;
            _lastCollectTime = Time.time;

            StartConstruction(CurrentLevelData.buildTimeSeconds);
        }

        private void Update()
        {
            if (IsConstructing)
            {
                ConstructionTimeRemaining -= Time.deltaTime;
                if (ConstructionTimeRemaining <= 0)
                {
                    CompleteConstruction();
                }
                return;
            }

            // Produce resources
            if (buildingData.category == BuildingCategory.Resource)
            {
                float elapsed = Time.time - _lastCollectTime;
                float produced = (CurrentLevelData.productionPerHour / 3600f) * elapsed;
                _uncollectedResources += produced;
                _lastCollectTime = Time.time;

                // Cap at storage capacity of the building
                float maxStore = CurrentLevelData.storageCapacity > 0 ? CurrentLevelData.storageCapacity : 500;
                _uncollectedResources = Mathf.Min(_uncollectedResources, maxStore);
            }
        }

        public float GetUncollectedResources() => _uncollectedResources;

        public int CollectResources()
        {
            int amount = Mathf.FloorToInt(_uncollectedResources);
            if (amount > 0 && ResourceManager.Instance != null)
            {
                ResourceManager.Instance.CollectFromBuilding(CurrentLevelData.productionType, amount);
                _uncollectedResources -= amount;
            }
            return amount;
        }

        public bool CanUpgrade()
        {
            if (IsConstructing) return false;
            if (currentLevel + 1 >= buildingData.MaxLevel) return false;

            var nextLevel = buildingData.GetLevelData(currentLevel + 1);
            return ResourceManager.Instance.HasEnough(nextLevel.buildCostType, nextLevel.buildCost);
        }

        public bool TryUpgrade()
        {
            if (!CanUpgrade()) return false;

            var nextLevel = buildingData.GetLevelData(currentLevel + 1);
            if (!ResourceManager.Instance.TrySpend(nextLevel.buildCostType, nextLevel.buildCost))
                return false;

            currentLevel++;
            StartConstruction(nextLevel.buildTimeSeconds);
            return true;
        }

        private void StartConstruction(float time)
        {
            IsConstructing = true;
            ConstructionTotalTime = time;
            ConstructionTimeRemaining = time;
        }

        private void CompleteConstruction()
        {
            IsConstructing = false;
            ConstructionTimeRemaining = 0;
            UpdateVisuals();

            if (buildingData.category == BuildingCategory.Storage)
            {
                ResourceManager.Instance?.AddToMaxStorage(
                    CurrentLevelData.productionType,
                    CurrentLevelData.storageCapacity
                );
            }

            OnConstructionComplete?.Invoke(this);
        }

        private void UpdateVisuals()
        {
            if (CurrentLevelData.buildingSprite != null)
            {
                var sr = GetComponent<SpriteRenderer>();
                if (sr != null)
                    sr.sprite = CurrentLevelData.buildingSprite;
            }
        }

        public void FinishConstructionInstant()
        {
            if (IsConstructing)
            {
                ConstructionTimeRemaining = 0;
                CompleteConstruction();
            }
        }

        public void TakeDamage(float damage)
        {
            // Handled by BuildingHealth component
        }
    }
}
