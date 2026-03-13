using UnityEngine;
using ClashGame.Buildings;

namespace ClashGame.Defense
{
    public class Wall : MonoBehaviour
    {
        private Building _building;
        private BuildingHealth _health;

        [SerializeField] private Material[] wallLevelMaterials;

        private void Start()
        {
            _building = GetComponent<Building>();
            _health = GetComponent<BuildingHealth>();

            if (_health != null)
            {
                _health.OnDestroyed += OnWallDestroyed;
            }

            UpdateWallVisual();
        }

        private void UpdateWallVisual()
        {
            if (_building == null) return;

            var renderer = GetComponent<Renderer>();
            if (renderer != null && wallLevelMaterials != null && wallLevelMaterials.Length > 0)
            {
                int matIndex = Mathf.Clamp(_building.currentLevel, 0, wallLevelMaterials.Length - 1);
                renderer.material = wallLevelMaterials[matIndex];
            }
        }

        private void OnWallDestroyed(BuildingHealth health)
        {
            // Wall crumble effect
            var renderer = GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = new Color(0.3f, 0.3f, 0.3f, 0.5f);
            }

            // Disable collider so troops can walk through
            var collider = GetComponent<Collider>();
            if (collider != null)
            {
                collider.enabled = false;
            }
        }
    }
}
