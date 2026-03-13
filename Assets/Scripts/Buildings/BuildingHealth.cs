using System;
using UnityEngine;
using ClashGame.Data;

namespace ClashGame.Buildings
{
    public class BuildingHealth : MonoBehaviour
    {
        public float MaxHealth { get; private set; }
        public float CurrentHealth { get; private set; }
        public bool IsDestroyed => CurrentHealth <= 0;

        public event Action<BuildingHealth> OnDestroyed;
        public event Action<float, float> OnHealthChanged;

        private Building _building;

        private void Awake()
        {
            _building = GetComponent<Building>();
        }

        public void Initialize()
        {
            if (_building != null && _building.buildingData != null)
            {
                MaxHealth = _building.CurrentLevelData.hitpoints;
                CurrentHealth = MaxHealth;
            }
        }

        public void SetHealth(int hp)
        {
            MaxHealth = hp;
            CurrentHealth = hp;
        }

        public void TakeDamage(float damage)
        {
            CurrentHealth -= damage;
            CurrentHealth = Mathf.Max(0, CurrentHealth);
            OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);

            if (CurrentHealth <= 0)
            {
                OnDestroyed?.Invoke(this);
            }
        }

        public void Heal(float amount)
        {
            CurrentHealth = Mathf.Min(CurrentHealth + amount, MaxHealth);
            OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
        }

        public float HealthPercentage => MaxHealth > 0 ? CurrentHealth / MaxHealth : 0;
    }
}
