using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ClashGame.Data;
using ClashGame.Troops;

namespace ClashGame.UI
{
    public class TrainingUI : MonoBehaviour
    {
        [SerializeField] private GameObject trainingPanel;
        [SerializeField] private Transform troopButtonContainer;
        [SerializeField] private GameObject troopButtonPrefab;
        [SerializeField] private TextMeshProUGUI armySizeText;
        [SerializeField] private TextMeshProUGUI queueText;
        [SerializeField] private Button closeButton;

        [Header("Available Troops")]
        [SerializeField] private TroopData[] availableTroops;

        private void Start()
        {
            if (closeButton != null)
                closeButton.onClick.AddListener(ClosePanel);
            if (trainingPanel != null)
                trainingPanel.SetActive(false);

            if (ArmyManager.Instance != null)
                ArmyManager.Instance.OnArmyChanged += UpdateDisplay;
        }

        private void OnDestroy()
        {
            if (ArmyManager.Instance != null)
                ArmyManager.Instance.OnArmyChanged -= UpdateDisplay;
        }

        public void OpenPanel()
        {
            if (trainingPanel != null)
                trainingPanel.SetActive(true);

            PopulateTroopButtons();
            UpdateDisplay();
        }

        public void ClosePanel()
        {
            if (trainingPanel != null)
                trainingPanel.SetActive(false);
        }

        private void PopulateTroopButtons()
        {
            if (troopButtonContainer == null) return;

            foreach (Transform child in troopButtonContainer)
                Destroy(child.gameObject);

            if (availableTroops == null) return;

            foreach (var data in availableTroops)
            {
                CreateTroopButton(data);
            }
        }

        private void CreateTroopButton(TroopData data)
        {
            if (troopButtonPrefab == null) return;

            GameObject buttonObj = Instantiate(troopButtonPrefab, troopButtonContainer);
            buttonObj.name = data.troopName + "_TrainBtn";

            var button = buttonObj.GetComponent<Button>();
            if (button != null)
            {
                button.onClick.AddListener(() => OnTrainTroop(data));
            }

            var text = buttonObj.GetComponentInChildren<TextMeshProUGUI>();
            if (text != null)
            {
                int level = ArmyManager.Instance?.GetTroopLevel(data.troopType) ?? 0;
                var levelData = data.GetLevelData(level);
                text.text = $"{data.troopName}\n{levelData.trainingCost} {levelData.trainingCostType}";
            }

            var icon = buttonObj.GetComponentInChildren<Image>();
            if (icon != null && data.icon != null)
            {
                icon.sprite = data.icon;
            }
        }

        private void OnTrainTroop(TroopData data)
        {
            ArmyManager.Instance?.TrainTroop(data);
        }

        private void UpdateDisplay()
        {
            if (ArmyManager.Instance == null) return;

            if (armySizeText != null)
            {
                armySizeText.text = $"Army: {ArmyManager.Instance.GetCurrentArmySize()}/{ArmyManager.Instance.GetMaxArmySize()}";
            }

            if (queueText != null)
            {
                var queue = ArmyManager.Instance.TrainingQueue;
                if (queue.Count > 0)
                {
                    var current = queue[0];
                    queueText.text = $"Training: {current.troopData.troopName} ({current.trainingTimeRemaining:F0}s)\nQueue: {queue.Count}";
                }
                else
                {
                    queueText.text = "No troops training";
                }
            }
        }

        private void Update()
        {
            if (trainingPanel != null && trainingPanel.activeSelf)
            {
                UpdateDisplay();
            }
        }
    }
}
