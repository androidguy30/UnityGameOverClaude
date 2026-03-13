using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ClashGame.Data;

namespace ClashGame.Buildings
{
    public class BuildingManager : MonoBehaviour
    {
        public static BuildingManager Instance { get; private set; }

        private List<Building> _allBuildings = new List<Building>();

        public IReadOnlyList<Building> AllBuildings => _allBuildings;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void RegisterBuilding(Building building)
        {
            if (!_allBuildings.Contains(building))
                _allBuildings.Add(building);
        }

        public void UnregisterBuilding(Building building)
        {
            _allBuildings.Remove(building);
        }

        public List<Building> GetBuildingsByType(BuildingType type)
        {
            return _allBuildings.Where(b => b.buildingData.buildingType == type).ToList();
        }

        public List<Building> GetBuildingsByCategory(BuildingCategory category)
        {
            return _allBuildings.Where(b => b.buildingData.category == category).ToList();
        }

        public Building GetTownHall()
        {
            return _allBuildings.FirstOrDefault(b => b.buildingData.buildingType == BuildingType.TownHall);
        }

        public int GetTownHallLevel()
        {
            var th = GetTownHall();
            return th != null ? th.currentLevel : 0;
        }

        public int GetBuildingCount(BuildingType type)
        {
            return _allBuildings.Count(b => b.buildingData.buildingType == type);
        }

        public int GetTotalArmyCampCapacity()
        {
            return _allBuildings
                .Where(b => b.buildingData.buildingType == BuildingType.ArmyCamp && !b.IsConstructing)
                .Sum(b => b.CurrentLevelData.troopCapacity);
        }

        public void CollectAllResources()
        {
            foreach (var building in _allBuildings)
            {
                if (building.buildingData.category == BuildingCategory.Resource && !building.IsConstructing)
                {
                    building.CollectResources();
                }
            }
        }

        public List<Building> GetDefenseBuildings()
        {
            return _allBuildings
                .Where(b => b.buildingData.category == BuildingCategory.Defense && !b.IsConstructing)
                .ToList();
        }
    }
}
