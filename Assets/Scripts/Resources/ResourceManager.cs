using System;
using System.Collections.Generic;
using UnityEngine;
using ClashGame.Data;

namespace ClashGame.Resources
{
    public class ResourceManager : MonoBehaviour
    {
        public static ResourceManager Instance { get; private set; }

        public event Action<ResourceType, int> OnResourceChanged;

        private Dictionary<ResourceType, int> _resources = new Dictionary<ResourceType, int>();
        private Dictionary<ResourceType, int> _maxStorage = new Dictionary<ResourceType, int>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            foreach (ResourceType type in Enum.GetValues(typeof(ResourceType)))
            {
                _resources[type] = 0;
                _maxStorage[type] = 1000; // default starter storage
            }

            // Starting resources
            _resources[ResourceType.Gold] = 500;
            _resources[ResourceType.Elixir] = 500;
            _resources[ResourceType.Gems] = 50;
        }

        public int GetResource(ResourceType type) => _resources.ContainsKey(type) ? _resources[type] : 0;

        public int GetMaxStorage(ResourceType type) => _maxStorage.ContainsKey(type) ? _maxStorage[type] : 0;

        public bool HasEnough(ResourceType type, int amount) => GetResource(type) >= amount;

        public bool TrySpend(ResourceType type, int amount)
        {
            if (!HasEnough(type, amount))
                return false;

            _resources[type] -= amount;
            OnResourceChanged?.Invoke(type, _resources[type]);
            return true;
        }

        public void AddResource(ResourceType type, int amount)
        {
            if (!_resources.ContainsKey(type))
                _resources[type] = 0;

            _resources[type] = Mathf.Min(_resources[type] + amount, GetMaxStorage(type));
            OnResourceChanged?.Invoke(type, _resources[type]);
        }

        public void SetMaxStorage(ResourceType type, int maxAmount)
        {
            _maxStorage[type] = maxAmount;
        }

        public void AddToMaxStorage(ResourceType type, int additionalAmount)
        {
            if (!_maxStorage.ContainsKey(type))
                _maxStorage[type] = 0;

            _maxStorage[type] += additionalAmount;
        }

        public void CollectFromBuilding(ResourceType type, int amount)
        {
            AddResource(type, amount);
        }

        public Dictionary<ResourceType, int> GetAllResources()
        {
            return new Dictionary<ResourceType, int>(_resources);
        }

        public void LoadResources(Dictionary<ResourceType, int> saved)
        {
            foreach (var kvp in saved)
            {
                _resources[kvp.Key] = kvp.Value;
                OnResourceChanged?.Invoke(kvp.Key, kvp.Value);
            }
        }
    }
}
