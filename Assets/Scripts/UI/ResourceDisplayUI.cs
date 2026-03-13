using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ClashGame.Data;
using ClashGame.Resources;

namespace ClashGame.UI
{
    public class ResourceDisplayUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI goldText;
        [SerializeField] private TextMeshProUGUI elixirText;
        [SerializeField] private TextMeshProUGUI darkElixirText;
        [SerializeField] private TextMeshProUGUI gemsText;

        private void Start()
        {
            if (ResourceManager.Instance != null)
            {
                ResourceManager.Instance.OnResourceChanged += OnResourceChanged;
                UpdateAllDisplays();
            }
        }

        private void OnDestroy()
        {
            if (ResourceManager.Instance != null)
                ResourceManager.Instance.OnResourceChanged -= OnResourceChanged;
        }

        private void OnResourceChanged(ResourceType type, int amount)
        {
            UpdateDisplay(type, amount);
        }

        private void UpdateAllDisplays()
        {
            if (ResourceManager.Instance == null) return;

            UpdateDisplay(ResourceType.Gold, ResourceManager.Instance.GetResource(ResourceType.Gold));
            UpdateDisplay(ResourceType.Elixir, ResourceManager.Instance.GetResource(ResourceType.Elixir));
            UpdateDisplay(ResourceType.DarkElixir, ResourceManager.Instance.GetResource(ResourceType.DarkElixir));
            UpdateDisplay(ResourceType.Gems, ResourceManager.Instance.GetResource(ResourceType.Gems));
        }

        private void UpdateDisplay(ResourceType type, int amount)
        {
            string formatted = FormatNumber(amount);
            int max = ResourceManager.Instance.GetMaxStorage(type);

            switch (type)
            {
                case ResourceType.Gold:
                    if (goldText != null) goldText.text = $"{formatted}/{FormatNumber(max)}";
                    break;
                case ResourceType.Elixir:
                    if (elixirText != null) elixirText.text = $"{formatted}/{FormatNumber(max)}";
                    break;
                case ResourceType.DarkElixir:
                    if (darkElixirText != null) darkElixirText.text = $"{formatted}/{FormatNumber(max)}";
                    break;
                case ResourceType.Gems:
                    if (gemsText != null) gemsText.text = formatted;
                    break;
            }
        }

        private string FormatNumber(int num)
        {
            if (num >= 1000000) return (num / 1000000f).ToString("0.#") + "M";
            if (num >= 1000) return (num / 1000f).ToString("0.#") + "K";
            return num.ToString();
        }
    }
}
