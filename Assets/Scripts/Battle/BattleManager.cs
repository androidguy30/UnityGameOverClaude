using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ClashGame.Data;
using ClashGame.Troops;
using ClashGame.Buildings;
using ClashGame.Resources;

namespace ClashGame.Battle
{
    public class BattleManager : MonoBehaviour
    {
        public static BattleManager Instance { get; private set; }

        [SerializeField] private float battleDurationSeconds = 180f; // 3 minutes
        [SerializeField] private float oneStarPercent = 50f;
        [SerializeField] private float twoStarPercent = 100f;

        public event Action<BattleResult, int> OnBattleEnd;
        public event Action<int> OnStarsChanged;
        public event Action<float> OnDestructionChanged;

        public bool IsBattleActive { get; private set; }
        public float BattleTimeRemaining { get; private set; }
        public int Stars { get; private set; }
        public float DestructionPercentage { get; private set; }

        private List<Troop> _deployedTroops = new List<Troop>();
        private List<Building> _enemyBuildings = new List<Building>();
        private int _totalBuildingHP;
        private int _destroyedBuildingHP;
        private bool _townHallDestroyed;
        private Dictionary<TroopType, int> _availableTroops;

        // Loot
        private int _availableGold;
        private int _availableElixir;
        private int _lootedGold;
        private int _lootedElixir;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void StartBattle(List<Building> enemyBuildings, Dictionary<TroopType, int> army,
            int lootGold = 5000, int lootElixir = 5000)
        {
            IsBattleActive = true;
            BattleTimeRemaining = battleDurationSeconds;
            Stars = 0;
            DestructionPercentage = 0;
            _townHallDestroyed = false;
            _deployedTroops.Clear();

            _enemyBuildings = new List<Building>(enemyBuildings);
            _availableTroops = new Dictionary<TroopType, int>(army);

            _totalBuildingHP = 0;
            _destroyedBuildingHP = 0;

            foreach (var building in _enemyBuildings)
            {
                var health = building.GetComponent<BuildingHealth>();
                if (health != null)
                {
                    _totalBuildingHP += (int)health.MaxHealth;
                    health.OnDestroyed += OnBuildingDestroyed;
                }
            }

            _availableGold = lootGold;
            _availableElixir = lootElixir;
            _lootedGold = 0;
            _lootedElixir = 0;
        }

        private void Update()
        {
            if (!IsBattleActive) return;

            BattleTimeRemaining -= Time.deltaTime;

            // Clean up dead troops
            _deployedTroops.RemoveAll(t => t == null || t.IsDead);

            // Check end conditions
            if (BattleTimeRemaining <= 0)
            {
                EndBattle();
            }
            else if (AllBuildingsDestroyed())
            {
                EndBattle();
            }
            else if (_deployedTroops.Count == 0 && GetTotalAvailableTroops() == 0)
            {
                // No more troops to deploy and all deployed troops are dead
                EndBattle();
            }
        }

        public bool DeployTroop(TroopData data, Vector3 position)
        {
            if (!IsBattleActive) return false;

            TroopType type = data.troopType;
            if (!_availableTroops.ContainsKey(type) || _availableTroops[type] <= 0)
                return false;

            _availableTroops[type]--;

            GameObject troopObj;
            if (data.prefab != null)
            {
                troopObj = Instantiate(data.prefab, position, Quaternion.identity);
            }
            else
            {
                troopObj = CreateDefaultTroopVisual(data);
                troopObj.transform.position = position;
            }

            var troop = troopObj.GetComponent<Troop>();
            if (troop == null)
                troop = troopObj.AddComponent<Troop>();

            int level = ArmyManager.Instance?.GetTroopLevel(type) ?? 0;
            troop.Initialize(data, level);
            troop.Deploy(position);
            troop.OnDeath += OnTroopDied;

            _deployedTroops.Add(troop);
            return true;
        }

        private GameObject CreateDefaultTroopVisual(TroopData data)
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            obj.name = data.troopName;
            obj.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);

            var renderer = obj.GetComponent<Renderer>();
            if (renderer != null)
            {
                Color color = GetTroopColor(data.troopType);
                renderer.material.color = color;
            }

            return obj;
        }

        private Color GetTroopColor(TroopType type)
        {
            switch (type)
            {
                case TroopType.Barbarian: return new Color(1f, 0.8f, 0.2f);
                case TroopType.Archer: return new Color(1f, 0.4f, 0.7f);
                case TroopType.Giant: return new Color(0.8f, 0.6f, 0.3f);
                case TroopType.Goblin: return new Color(0.2f, 0.8f, 0.2f);
                case TroopType.WallBreaker: return new Color(0.5f, 0.5f, 0.5f);
                case TroopType.Wizard: return new Color(0.3f, 0.3f, 0.9f);
                case TroopType.Dragon: return new Color(0.9f, 0.3f, 0.1f);
                case TroopType.Pekka: return new Color(0.2f, 0.2f, 0.6f);
                default: return Color.white;
            }
        }

        private void OnBuildingDestroyed(BuildingHealth health)
        {
            _destroyedBuildingHP += (int)health.MaxHealth;

            var building = health.GetComponent<Building>();
            if (building != null)
            {
                // Check town hall
                if (building.buildingData.buildingType == BuildingType.TownHall)
                {
                    _townHallDestroyed = true;
                }

                // Loot from destroyed buildings
                if (building.buildingData.category == BuildingCategory.Storage ||
                    building.buildingData.category == BuildingCategory.Resource)
                {
                    int goldLoot = _availableGold / Mathf.Max(1, _enemyBuildings.Count);
                    int elixirLoot = _availableElixir / Mathf.Max(1, _enemyBuildings.Count);
                    _lootedGold += goldLoot;
                    _lootedElixir += elixirLoot;
                }
            }

            UpdateDestructionAndStars();
        }

        private void UpdateDestructionAndStars()
        {
            if (_totalBuildingHP > 0)
                DestructionPercentage = ((float)_destroyedBuildingHP / _totalBuildingHP) * 100f;

            int newStars = 0;

            if (_townHallDestroyed)
                newStars++;

            if (DestructionPercentage >= oneStarPercent)
                newStars++;

            if (DestructionPercentage >= twoStarPercent)
                newStars++;

            if (newStars != Stars)
            {
                Stars = newStars;
                OnStarsChanged?.Invoke(Stars);
            }

            OnDestructionChanged?.Invoke(DestructionPercentage);
        }

        private void OnTroopDied(Troop troop)
        {
            _deployedTroops.Remove(troop);
        }

        private bool AllBuildingsDestroyed()
        {
            return _enemyBuildings.All(b =>
            {
                var health = b.GetComponent<BuildingHealth>();
                return health == null || health.IsDestroyed;
            });
        }

        private int GetTotalAvailableTroops()
        {
            return _availableTroops.Values.Sum();
        }

        public int GetAvailableTroopCount(TroopType type)
        {
            return _availableTroops.ContainsKey(type) ? _availableTroops[type] : 0;
        }

        private void EndBattle()
        {
            IsBattleActive = false;

            // Award loot
            if (ResourceManager.Instance != null)
            {
                ResourceManager.Instance.AddResource(ResourceType.Gold, _lootedGold);
                ResourceManager.Instance.AddResource(ResourceType.Elixir, _lootedElixir);
            }

            BattleResult result;
            if (Stars >= 2)
                result = BattleResult.Victory;
            else if (Stars >= 1)
                result = BattleResult.Draw;
            else
                result = BattleResult.Defeat;

            OnBattleEnd?.Invoke(result, Stars);

            // Clean up
            foreach (var troop in _deployedTroops)
            {
                if (troop != null)
                    Destroy(troop.gameObject);
            }
            _deployedTroops.Clear();
        }

        public void SurrenderBattle()
        {
            if (IsBattleActive)
            {
                EndBattle();
            }
        }
    }
}
