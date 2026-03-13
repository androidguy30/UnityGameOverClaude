using System;
using System.Collections.Generic;
using UnityEngine;
using ClashGame.Data;
using ClashGame.Buildings;
using ClashGame.Resources;
using ClashGame.Troops;

namespace ClashGame.SaveSystem
{
    public class SaveManager : MonoBehaviour
    {
        public static SaveManager Instance { get; private set; }

        private const string SAVE_KEY = "ClashGameSave";

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void SaveGame()
        {
            var data = new SaveData
            {
                playerName = "Player",
                lastSaveTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
            };

            // Save resources
            if (ResourceManager.Instance != null)
            {
                data.resources = ResourceManager.Instance.GetAllResources();
            }

            // Save buildings
            if (BuildingManager.Instance != null)
            {
                foreach (var building in BuildingManager.Instance.AllBuildings)
                {
                    var bsd = new BuildingSaveData
                    {
                        buildingDataName = building.buildingData.name,
                        buildingType = building.buildingData.buildingType,
                        level = building.currentLevel,
                        gridX = building.gridX,
                        gridZ = building.gridZ,
                        constructionTimeRemaining = building.ConstructionTimeRemaining,
                        uncollectedResources = building.GetUncollectedResources()
                    };
                    data.buildings.Add(bsd);
                }
            }

            // Save troop levels
            if (ArmyManager.Instance != null)
            {
                foreach (TroopType type in Enum.GetValues(typeof(TroopType)))
                {
                    data.troopLevels[type] = ArmyManager.Instance.GetTroopLevel(type);
                }
                data.trainedTroops = new Dictionary<TroopType, int>(ArmyManager.Instance.TrainedTroops);
            }

            string json = JsonUtility.ToJson(data, true);
            PlayerPrefs.SetString(SAVE_KEY, json);
            PlayerPrefs.Save();

            Debug.Log("Game saved successfully");
        }

        public bool HasSave()
        {
            return PlayerPrefs.HasKey(SAVE_KEY);
        }

        public SaveData LoadSaveData()
        {
            if (!HasSave()) return null;

            string json = PlayerPrefs.GetString(SAVE_KEY);
            return JsonUtility.FromJson<SaveData>(json);
        }

        public void DeleteSave()
        {
            PlayerPrefs.DeleteKey(SAVE_KEY);
            PlayerPrefs.Save();
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
                SaveGame();
        }

        private void OnApplicationQuit()
        {
            SaveGame();
        }
    }
}
