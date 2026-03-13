using System.Collections.Generic;
using UnityEngine;
using ClashGame.Buildings;
using ClashGame.Core;
using ClashGame.Data;

namespace ClashGame.Battle
{
    public class EnemyBaseGenerator : MonoBehaviour
    {
        public static EnemyBaseGenerator Instance { get; private set; }

        [SerializeField] private BuildingData townHallData;
        [SerializeField] private BuildingData cannonData;
        [SerializeField] private BuildingData archerTowerData;
        [SerializeField] private BuildingData goldStorageData;
        [SerializeField] private BuildingData elixirStorageData;

        private List<Building> _generatedBuildings = new List<Building>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public List<Building> GenerateEnemyBase(int difficulty)
        {
            ClearExistingBase();
            _generatedBuildings.Clear();

            // Town Hall at center
            PlaceEnemyBuilding(townHallData, 18, 18, Mathf.Min(difficulty, 5));

            // Scale buildings with difficulty
            int numCannons = 2 + difficulty;
            int numArcherTowers = 1 + difficulty;
            int numStorages = 2 + difficulty / 2;

            // Place cannons around town hall
            PlaceDefensesInRing(cannonData, numCannons, 15, 15, 5, Mathf.Min(difficulty, 5));

            // Place archer towers
            PlaceDefensesInRing(archerTowerData, numArcherTowers, 15, 15, 8, Mathf.Min(difficulty, 5));

            // Place storages
            PlaceStoragesNearCenter(goldStorageData, numStorages / 2 + 1, difficulty);
            PlaceStoragesNearCenter(elixirStorageData, numStorages / 2 + 1, difficulty);

            return new List<Building>(_generatedBuildings);
        }

        private void PlaceEnemyBuilding(BuildingData data, int gridX, int gridZ, int level)
        {
            if (data == null) return;

            GameObject obj;
            if (data.prefab != null)
            {
                obj = Instantiate(data.prefab);
            }
            else
            {
                obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
                obj.name = "Enemy_" + data.buildingName;
                obj.transform.localScale = new Vector3(
                    data.gridWidth * 0.9f,
                    1.5f,
                    data.gridHeight * 0.9f
                );

                var renderer = obj.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.material.color = data.category == BuildingCategory.Defense
                        ? new Color(0.8f, 0.2f, 0.2f)
                        : new Color(0.6f, 0.5f, 0.3f);
                }
            }

            Vector3 worldPos = GridSystem.Instance.GetBuildingCenterWorld(gridX, gridZ, data.gridWidth, data.gridHeight);
            obj.transform.position = worldPos;

            var building = obj.AddComponent<Building>();
            building.buildingData = data;
            building.currentLevel = level;
            building.gridX = gridX;
            building.gridZ = gridZ;

            var health = obj.AddComponent<BuildingHealth>();
            health.SetHealth(data.GetLevelData(level).hitpoints);

            _generatedBuildings.Add(building);
        }

        private void PlaceDefensesInRing(BuildingData data, int count, int centerX, int centerZ, int radius, int level)
        {
            if (data == null) return;

            for (int i = 0; i < count; i++)
            {
                float angle = (360f / count) * i * Mathf.Deg2Rad;
                int gx = centerX + Mathf.RoundToInt(Mathf.Cos(angle) * radius);
                int gz = centerZ + Mathf.RoundToInt(Mathf.Sin(angle) * radius);
                gx = Mathf.Clamp(gx, 2, 36);
                gz = Mathf.Clamp(gz, 2, 36);
                PlaceEnemyBuilding(data, gx, gz, level);
            }
        }

        private void PlaceStoragesNearCenter(BuildingData data, int count, int difficulty)
        {
            if (data == null) return;

            for (int i = 0; i < count; i++)
            {
                int gx = Random.Range(14, 24);
                int gz = Random.Range(14, 24);
                PlaceEnemyBuilding(data, gx, gz, Mathf.Min(difficulty, 5));
            }
        }

        public void ClearExistingBase()
        {
            foreach (var building in _generatedBuildings)
            {
                if (building != null)
                    Destroy(building.gameObject);
            }
            _generatedBuildings.Clear();
        }
    }
}
