using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ClashGame.Data;
using ClashGame.Buildings;

namespace ClashGame.UI
{
    public class BuildingMenuUI : MonoBehaviour
    {
        [SerializeField] private GameObject buildingMenuPanel;
        [SerializeField] private Transform buildingButtonContainer;
        [SerializeField] private GameObject buildingButtonPrefab;
        [SerializeField] private Button openMenuButton;
        [SerializeField] private Button closeMenuButton;

        [Header("Building Data")]
        [SerializeField] private BuildingData[] availableBuildings;

        [Header("Category Buttons")]
        [SerializeField] private Button resourcesTabButton;
        [SerializeField] private Button defenseTabButton;
        [SerializeField] private Button armyTabButton;

        private BuildingCategory _currentCategory = BuildingCategory.Resource;

        private void Start()
        {
            if (openMenuButton != null)
                openMenuButton.onClick.AddListener(OpenMenu);
            if (closeMenuButton != null)
                closeMenuButton.onClick.AddListener(CloseMenu);

            if (resourcesTabButton != null)
                resourcesTabButton.onClick.AddListener(() => ShowCategory(BuildingCategory.Resource));
            if (defenseTabButton != null)
                defenseTabButton.onClick.AddListener(() => ShowCategory(BuildingCategory.Defense));
            if (armyTabButton != null)
                armyTabButton.onClick.AddListener(() => ShowCategory(BuildingCategory.Army));

            if (buildingMenuPanel != null)
                buildingMenuPanel.SetActive(false);
        }

        public void OpenMenu()
        {
            if (buildingMenuPanel != null)
                buildingMenuPanel.SetActive(true);
            ShowCategory(_currentCategory);
        }

        public void CloseMenu()
        {
            if (buildingMenuPanel != null)
                buildingMenuPanel.SetActive(false);
        }

        private void ShowCategory(BuildingCategory category)
        {
            _currentCategory = category;
            PopulateBuildings();
        }

        private void PopulateBuildings()
        {
            if (buildingButtonContainer == null) return;

            // Clear existing buttons
            foreach (Transform child in buildingButtonContainer)
                Destroy(child.gameObject);

            if (availableBuildings == null) return;

            foreach (var data in availableBuildings)
            {
                if (data.category != _currentCategory) continue;

                CreateBuildingButton(data);
            }
        }

        private void CreateBuildingButton(BuildingData data)
        {
            if (buildingButtonPrefab == null) return;

            GameObject buttonObj = Instantiate(buildingButtonPrefab, buildingButtonContainer);
            buttonObj.name = data.buildingName + "_Button";

            var button = buttonObj.GetComponent<Button>();
            if (button != null)
            {
                button.onClick.AddListener(() => OnBuildingSelected(data));
            }

            // Set icon
            var icon = buttonObj.GetComponentInChildren<Image>();
            if (icon != null && data.icon != null)
            {
                icon.sprite = data.icon;
            }

            // Set text
            var text = buttonObj.GetComponentInChildren<TextMeshProUGUI>();
            if (text != null)
            {
                var levelData = data.GetLevelData(0);
                text.text = $"{data.buildingName}\n{levelData.buildCost} {levelData.buildCostType}";
            }
        }

        private void OnBuildingSelected(BuildingData data)
        {
            CloseMenu();
            BuildingPlacer.Instance?.StartPlacing(data);
        }
    }
}
