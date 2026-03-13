using UnityEngine;
using ClashGame.Buildings;
using ClashGame.Troops;
using ClashGame.Data;

namespace ClashGame.Defense
{
    public class DefenseTower : MonoBehaviour
    {
        private Building _building;
        private Troop _currentTarget;
        private float _attackCooldown;

        [SerializeField] private Transform turretPivot;
        [SerializeField] private Transform firePoint;
        [SerializeField] private GameObject projectilePrefab;

        private void Start()
        {
            _building = GetComponent<Building>();
        }

        private void Update()
        {
            if (_building == null || _building.IsConstructing) return;

            var levelData = _building.CurrentLevelData;
            if (levelData.damage <= 0) return;

            if (_currentTarget == null || _currentTarget.IsDead ||
                Vector3.Distance(transform.position, _currentTarget.transform.position) > levelData.range)
            {
                FindTarget();
            }

            if (_currentTarget == null) return;

            // Rotate toward target
            if (turretPivot != null)
            {
                Vector3 dir = (_currentTarget.transform.position - turretPivot.position).normalized;
                Quaternion lookRot = Quaternion.LookRotation(dir);
                turretPivot.rotation = Quaternion.Slerp(turretPivot.rotation, lookRot, Time.deltaTime * 10f);
            }

            // Attack
            _attackCooldown -= Time.deltaTime;
            if (_attackCooldown <= 0)
            {
                Attack();
                _attackCooldown = 1f / levelData.attackSpeed;
            }
        }

        private void FindTarget()
        {
            _currentTarget = null;
            var levelData = _building.CurrentLevelData;
            float closestDist = float.MaxValue;

            Troop[] troops = FindObjectsOfType<Troop>();
            foreach (var troop in troops)
            {
                if (troop.IsDead || !troop.IsDeployed) continue;

                // Check if can attack air
                if (troop.troopData.movementType == TroopMovementType.Air && !levelData.canAttackAir)
                    continue;

                float dist = Vector3.Distance(transform.position, troop.transform.position);
                if (dist <= levelData.range && dist < closestDist)
                {
                    closestDist = dist;
                    _currentTarget = troop;
                }
            }
        }

        private void Attack()
        {
            if (_currentTarget == null) return;

            var levelData = _building.CurrentLevelData;

            if (projectilePrefab != null && firePoint != null)
            {
                var proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
                var projectile = proj.GetComponent<Projectile>();
                if (projectile != null)
                {
                    projectile.Initialize(_currentTarget, levelData.damage);
                }
            }
            else
            {
                // Instant damage (no projectile)
                _currentTarget.TakeDamage(levelData.damage);
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (_building != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(transform.position, _building.CurrentLevelData.range);
            }
        }
    }
}
