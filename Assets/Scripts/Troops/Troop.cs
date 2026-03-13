using System;
using UnityEngine;
using ClashGame.Data;
using ClashGame.Buildings;

namespace ClashGame.Troops
{
    public class Troop : MonoBehaviour
    {
        public TroopData troopData;
        public int currentLevel = 0;

        public float CurrentHealth { get; private set; }
        public float MaxHealth { get; private set; }
        public bool IsDead => CurrentHealth <= 0;
        public bool IsDeployed { get; private set; }

        public event Action<Troop> OnDeath;

        private Transform _target;
        private Building _targetBuilding;
        private float _attackCooldown;
        private TroopLevelData _levelData;

        public TroopLevelData LevelData => _levelData;

        public void Initialize(TroopData data, int level)
        {
            troopData = data;
            currentLevel = level;
            _levelData = data.GetLevelData(level);
            MaxHealth = _levelData.hitpoints;
            CurrentHealth = MaxHealth;
            IsDeployed = false;
        }

        public void Deploy(Vector3 position)
        {
            transform.position = position;
            IsDeployed = true;
            FindTarget();
        }

        private void Update()
        {
            if (!IsDeployed || IsDead) return;

            if (_target == null || (_targetBuilding != null && _targetBuilding.GetComponent<BuildingHealth>()?.IsDestroyed == true))
            {
                FindTarget();
                if (_target == null) return;
            }

            float distance = Vector3.Distance(transform.position, _target.position);

            if (distance <= _levelData.range)
            {
                Attack();
            }
            else
            {
                MoveToTarget();
            }
        }

        private void MoveToTarget()
        {
            if (_target == null) return;

            Vector3 direction = (_target.position - transform.position).normalized;

            if (troopData.movementType == TroopMovementType.Ground)
                direction.y = 0;

            transform.position += direction * _levelData.moveSpeed * Time.deltaTime;
            transform.LookAt(_target.position);
        }

        private void Attack()
        {
            _attackCooldown -= Time.deltaTime;
            if (_attackCooldown > 0) return;

            _attackCooldown = 1f / _levelData.attackSpeed;

            if (_targetBuilding != null)
            {
                var health = _targetBuilding.GetComponent<BuildingHealth>();
                if (health != null)
                {
                    health.TakeDamage(_levelData.damage);
                }
            }
        }

        private void FindTarget()
        {
            _target = null;
            _targetBuilding = null;

            Building[] buildings = FindObjectsOfType<Building>();
            if (buildings.Length == 0) return;

            float closestDist = float.MaxValue;
            Building preferred = null;
            Building fallback = null;
            float fallbackDist = float.MaxValue;

            foreach (var building in buildings)
            {
                var health = building.GetComponent<BuildingHealth>();
                if (health == null || health.IsDestroyed) continue;

                float dist = Vector3.Distance(transform.position, building.transform.position);

                // Check preferred target
                bool isPreferred = IsPreferredTarget(building);
                if (isPreferred && dist < closestDist)
                {
                    closestDist = dist;
                    preferred = building;
                }
                if (dist < fallbackDist)
                {
                    fallbackDist = dist;
                    fallback = building;
                }
            }

            Building chosen = preferred ?? fallback;
            if (chosen != null)
            {
                _target = chosen.transform;
                _targetBuilding = chosen;
            }
        }

        private bool IsPreferredTarget(Building building)
        {
            switch (troopData.preferredTarget)
            {
                case AttackTargetType.Defenses:
                    return building.buildingData.category == BuildingCategory.Defense;
                case AttackTargetType.Resources:
                    return building.buildingData.category == BuildingCategory.Resource ||
                           building.buildingData.category == BuildingCategory.Storage;
                case AttackTargetType.Walls:
                    return building.buildingData.buildingType == BuildingType.Wall;
                default:
                    return true;
            }
        }

        public void TakeDamage(float damage)
        {
            CurrentHealth -= damage;
            CurrentHealth = Mathf.Max(0, CurrentHealth);

            if (CurrentHealth <= 0)
            {
                Die();
            }
        }

        public void Heal(float amount)
        {
            CurrentHealth = Mathf.Min(CurrentHealth + amount, MaxHealth);
        }

        private void Die()
        {
            OnDeath?.Invoke(this);
            // Play death animation/effect then destroy
            Destroy(gameObject, 0.5f);
        }

        public float HealthPercentage => MaxHealth > 0 ? CurrentHealth / MaxHealth : 0;
    }
}
