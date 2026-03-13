using UnityEngine;
using ClashGame.Core;
using ClashGame.Data;
using ClashGame.Resources;

namespace ClashGame.Buildings
{
    public class BuildingPlacer : MonoBehaviour
    {
        public static BuildingPlacer Instance { get; private set; }

        [SerializeField] private LayerMask groundLayer;
        [SerializeField] private Material validPlacementMaterial;
        [SerializeField] private Material invalidPlacementMaterial;

        private BuildingData _currentBuildingData;
        private GameObject _ghostBuilding;
        private bool _isPlacing;
        private bool _isValidPosition;
        private int _ghostGridX, _ghostGridZ;

        public bool IsPlacing => _isPlacing;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void StartPlacing(BuildingData data)
        {
            if (_isPlacing)
                CancelPlacement();

            _currentBuildingData = data;

            // Check if player can afford it
            var levelData = data.GetLevelData(0);
            if (!ResourceManager.Instance.HasEnough(levelData.buildCostType, levelData.buildCost))
            {
                Debug.Log("Not enough resources to build " + data.buildingName);
                return;
            }

            _isPlacing = true;

            // Create ghost building
            _ghostBuilding = new GameObject("GhostBuilding");
            var sr = _ghostBuilding.AddComponent<SpriteRenderer>();
            if (levelData.buildingSprite != null)
                sr.sprite = levelData.buildingSprite;
            sr.color = new Color(0, 1, 0, 0.5f);

            // Scale ghost to match grid size
            _ghostBuilding.transform.localScale = new Vector3(data.gridWidth, 1, data.gridHeight);
        }

        private void Update()
        {
            if (!_isPlacing || _ghostBuilding == null)
                return;

            UpdateGhostPosition();

            if (Input.GetMouseButtonDown(0) && _isValidPosition)
            {
                PlaceBuilding();
            }

            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1))
            {
                CancelPlacement();
            }
        }

        private void UpdateGhostPosition()
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, 100f, groundLayer))
            {
                Vector2Int gridPos = GridSystem.Instance.GetGridPosition(hit.point);
                _ghostGridX = gridPos.x;
                _ghostGridZ = gridPos.y;

                Vector3 worldPos = GridSystem.Instance.GetBuildingCenterWorld(
                    _ghostGridX, _ghostGridZ,
                    _currentBuildingData.gridWidth, _currentBuildingData.gridHeight
                );
                _ghostBuilding.transform.position = worldPos;

                _isValidPosition = GridSystem.Instance.CanPlaceBuilding(
                    _ghostGridX, _ghostGridZ,
                    _currentBuildingData.gridWidth, _currentBuildingData.gridHeight
                );

                var sr = _ghostBuilding.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    sr.color = _isValidPosition
                        ? new Color(0, 1, 0, 0.5f)
                        : new Color(1, 0, 0, 0.5f);
                }
            }
        }

        private void PlaceBuilding()
        {
            var levelData = _currentBuildingData.GetLevelData(0);
            if (!ResourceManager.Instance.TrySpend(levelData.buildCostType, levelData.buildCost))
                return;

            // Create actual building
            GameObject buildingObj;
            if (_currentBuildingData.prefab != null)
            {
                buildingObj = Instantiate(_currentBuildingData.prefab);
            }
            else
            {
                buildingObj = CreateDefaultBuildingVisual();
            }

            Vector3 worldPos = GridSystem.Instance.GetBuildingCenterWorld(
                _ghostGridX, _ghostGridZ,
                _currentBuildingData.gridWidth, _currentBuildingData.gridHeight
            );
            buildingObj.transform.position = worldPos;

            // Setup building component
            var building = buildingObj.GetComponent<Building>();
            if (building == null)
                building = buildingObj.AddComponent<Building>();

            building.Initialize(_currentBuildingData, _ghostGridX, _ghostGridZ);

            // Setup health
            var health = buildingObj.GetComponent<BuildingHealth>();
            if (health == null)
                health = buildingObj.AddComponent<BuildingHealth>();
            health.Initialize();

            // Occupy grid cells
            GridSystem.Instance.OccupyCells(
                _ghostGridX, _ghostGridZ,
                _currentBuildingData.gridWidth, _currentBuildingData.gridHeight,
                buildingObj
            );

            // Register with BuildingManager
            BuildingManager.Instance?.RegisterBuilding(building);

            CancelPlacement();
        }

        private GameObject CreateDefaultBuildingVisual()
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = _currentBuildingData.buildingName;
            obj.transform.localScale = new Vector3(
                _currentBuildingData.gridWidth * GridSystem.Instance.CellSize * 0.9f,
                1.5f,
                _currentBuildingData.gridHeight * GridSystem.Instance.CellSize * 0.9f
            );

            var renderer = obj.GetComponent<Renderer>();
            if (renderer != null)
            {
                Color color = GetBuildingColor(_currentBuildingData.category);
                renderer.material.color = color;
            }

            return obj;
        }

        private Color GetBuildingColor(BuildingCategory category)
        {
            switch (category)
            {
                case BuildingCategory.Resource: return new Color(1f, 0.84f, 0f);  // Gold
                case BuildingCategory.Storage: return new Color(0.6f, 0.4f, 0.2f); // Brown
                case BuildingCategory.Army: return new Color(0.5f, 0f, 0.5f);      // Purple
                case BuildingCategory.Defense: return new Color(0.7f, 0.1f, 0.1f); // Red
                default: return Color.gray;
            }
        }

        public void CancelPlacement()
        {
            _isPlacing = false;
            if (_ghostBuilding != null)
            {
                Destroy(_ghostBuilding);
                _ghostBuilding = null;
            }
            _currentBuildingData = null;
        }
    }
}
