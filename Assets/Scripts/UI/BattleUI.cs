using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ClashGame.Battle;
using ClashGame.Data;

namespace ClashGame.UI
{
    public class BattleUI : MonoBehaviour
    {
        [Header("Battle HUD")]
        [SerializeField] private GameObject battleHUDPanel;
        [SerializeField] private TextMeshProUGUI timerText;
        [SerializeField] private TextMeshProUGUI destructionText;
        [SerializeField] private Image[] starImages;
        [SerializeField] private Slider destructionBar;
        [SerializeField] private Button surrenderButton;

        [Header("Troop Deployment Bar")]
        [SerializeField] private Transform troopButtonContainer;
        [SerializeField] private GameObject troopButtonPrefab;

        [Header("Battle Result")]
        [SerializeField] private GameObject resultPanel;
        [SerializeField] private TextMeshProUGUI resultTitleText;
        [SerializeField] private TextMeshProUGUI resultStarsText;
        [SerializeField] private TextMeshProUGUI resultLootText;
        [SerializeField] private Button returnButton;

        private void Start()
        {
            if (surrenderButton != null)
                surrenderButton.onClick.AddListener(OnSurrenderClicked);
            if (returnButton != null)
                returnButton.onClick.AddListener(OnReturnClicked);

            if (battleHUDPanel != null)
                battleHUDPanel.SetActive(false);
            if (resultPanel != null)
                resultPanel.SetActive(false);

            if (BattleManager.Instance != null)
            {
                BattleManager.Instance.OnBattleEnd += OnBattleEnd;
                BattleManager.Instance.OnStarsChanged += OnStarsChanged;
                BattleManager.Instance.OnDestructionChanged += OnDestructionChanged;
            }
        }

        private void OnDestroy()
        {
            if (BattleManager.Instance != null)
            {
                BattleManager.Instance.OnBattleEnd -= OnBattleEnd;
                BattleManager.Instance.OnStarsChanged -= OnStarsChanged;
                BattleManager.Instance.OnDestructionChanged -= OnDestructionChanged;
            }
        }

        public void ShowBattleHUD()
        {
            if (battleHUDPanel != null)
                battleHUDPanel.SetActive(true);
            if (resultPanel != null)
                resultPanel.SetActive(false);

            UpdateStars(0);
        }

        public void HideBattleHUD()
        {
            if (battleHUDPanel != null)
                battleHUDPanel.SetActive(false);
        }

        private void Update()
        {
            if (BattleManager.Instance == null || !BattleManager.Instance.IsBattleActive) return;

            // Update timer
            float time = BattleManager.Instance.BattleTimeRemaining;
            int minutes = Mathf.FloorToInt(time / 60f);
            int seconds = Mathf.FloorToInt(time % 60f);
            if (timerText != null)
                timerText.text = $"{minutes}:{seconds:D2}";
        }

        private void OnDestructionChanged(float percent)
        {
            if (destructionText != null)
                destructionText.text = $"{percent:F0}%";
            if (destructionBar != null)
                destructionBar.value = percent / 100f;
        }

        private void OnStarsChanged(int stars)
        {
            UpdateStars(stars);
        }

        private void UpdateStars(int stars)
        {
            if (starImages == null) return;
            for (int i = 0; i < starImages.Length; i++)
            {
                if (starImages[i] != null)
                    starImages[i].color = i < stars ? Color.yellow : Color.gray;
            }
        }

        private void OnBattleEnd(BattleResult result, int stars)
        {
            HideBattleHUD();

            if (resultPanel != null)
                resultPanel.SetActive(true);

            if (resultTitleText != null)
            {
                switch (result)
                {
                    case BattleResult.Victory:
                        resultTitleText.text = "VICTORY!";
                        resultTitleText.color = Color.green;
                        break;
                    case BattleResult.Defeat:
                        resultTitleText.text = "DEFEAT";
                        resultTitleText.color = Color.red;
                        break;
                    default:
                        resultTitleText.text = "BATTLE OVER";
                        resultTitleText.color = Color.yellow;
                        break;
                }
            }

            if (resultStarsText != null)
                resultStarsText.text = $"Stars: {stars}/3";
        }

        private void OnSurrenderClicked()
        {
            BattleManager.Instance?.SurrenderBattle();
        }

        private void OnReturnClicked()
        {
            if (resultPanel != null)
                resultPanel.SetActive(false);
            // Return to village - handled by GameManager
        }
    }
}
