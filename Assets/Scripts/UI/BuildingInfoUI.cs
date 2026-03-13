using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ClashGame.Buildings;
using ClashGame.Data;

namespace ClashGame.UI
{
    public class BuildingInfoUI : MonoBehaviour
    {
        [SerializeField] private GameObject infoPanel;
        [SerializeField] private TextMeshProUGUI buildingNameText;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private TextMeshProUGUI statsText;
        [SerializeField] private TextMeshProUGUI constructionText;
        [SerializeField] private Slider constructionProgressBar;
        [SerializeField] private Button upgradeButton;
        [SerializeField] private TextMeshProUGUI upgradeCostText;
        [SerializeField] private Button collectButton;
        [SerializeField] private Button closeButton;

        private Building _selectedBuilding;

        private void Start()
        {
            if (upgradeButton != null)
                upgradeButton.onClick.AddListener(OnUpgradeClicked);
            if (collectButton != null)
                collectButton.onClick.AddListener(OnCollectClicked);
            if (closeButton != null)
                closeButton.onClick.AddListener(HideInfo);

            HideInfo();
        }

        private void Update()
        {
            if (_selectedBuilding == null || !infoPanel.activeSelf) return;

            if (_selectedBuilding.IsConstructing)
            {
                UpdateConstructionProgress();
            }
        }

        public void ShowBuildingInfo(Building building)
        {
            _selectedBuilding = building;
            if (infoPanel != null)
                infoPanel.SetActive(true);

            UpdateDisplay();
        }

        public void HideInfo()
        {
            _selectedBuilding = null;
            if (infoPanel != null)
                infoPanel.SetActive(false);
        }

        private void UpdateDisplay()
        {
            if (_selectedBuilding == null) return;

            var data = _selectedBuilding.buildingData;
            var levelData = _selectedBuilding.CurrentLevelData;

            if (buildingNameText != null)
                buildingNameText.text = data.buildingName;

            if (levelText != null)
                levelText.text = $"Level {_selectedBuilding.currentLevel + 1}";

            if (statsText != null)
            {
                string stats = $"HP: {levelData.hitpoints}";
                if (data.category == BuildingCategory.Resource)
                    stats += $"\nProduction: {levelData.productionPerHour}/hr";
                if (data.category == BuildingCategory.Defense)
                    stats += $"\nDamage: {levelData.damage}\nRange: {levelData.range}";
                if (data.category == BuildingCategory.Storage)
                    stats += $"\nCapacity: {levelData.storageCapacity}";
                statsText.text = stats;
            }

            // Upgrade button
            bool canUpgrade = _selectedBuilding.CanUpgrade();
            if (upgradeButton != null)
                upgradeButton.gameObject.SetActive(!_selectedBuilding.IsConstructing && _selectedBuilding.currentLevel + 1 < data.MaxLevel);

            if (upgradeCostText != null && _selectedBuilding.currentLevel + 1 < data.MaxLevel)
            {
                var nextLevel = data.GetLevelData(_selectedBuilding.currentLevel + 1);
                upgradeCostText.text = $"Upgrade: {nextLevel.buildCost} {nextLevel.buildCostType}";
            }

            // Collect button - only for resource buildings
            if (collectButton != null)
            {
                bool showCollect = data.category == BuildingCategory.Resource &&
                                   !_selectedBuilding.IsConstructing &&
                                   _selectedBuilding.GetUncollectedResources() >= 1;
                collectButton.gameObject.SetActive(showCollect);
            }

            // Construction
            if (_selectedBuilding.IsConstructing)
            {
                if (constructionText != null)
                    constructionText.gameObject.SetActive(true);
                if (constructionProgressBar != null)
                    constructionProgressBar.gameObject.SetActive(true);
                UpdateConstructionProgress();
            }
            else
            {
                if (constructionText != null)
                    constructionText.gameObject.SetActive(false);
                if (constructionProgressBar != null)
                    constructionProgressBar.gameObject.SetActive(false);
            }
        }

        private void UpdateConstructionProgress()
        {
            float progress = 1f - (_selectedBuilding.ConstructionTimeRemaining / _selectedBuilding.ConstructionTotalTime);
            if (constructionProgressBar != null)
                constructionProgressBar.value = progress;

            if (constructionText != null)
            {
                int seconds = Mathf.CeilToInt(_selectedBuilding.ConstructionTimeRemaining);
                constructionText.text = $"Building... {seconds}s";
            }
        }

        private void OnUpgradeClicked()
        {
            if (_selectedBuilding != null && _selectedBuilding.TryUpgrade())
            {
                UpdateDisplay();
            }
        }

        private void OnCollectClicked()
        {
            if (_selectedBuilding != null)
            {
                int collected = _selectedBuilding.CollectResources();
                if (collected > 0)
                {
                    Debug.Log($"Collected {collected} {_selectedBuilding.CurrentLevelData.productionType}");
                    UpdateDisplay();
                }
            }
        }
    }
}
