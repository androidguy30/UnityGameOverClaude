using System.Collections.Generic;
using UnityEngine;
using ClashGame.Data;
using ClashGame.Buildings;
using ClashGame.Battle;
using ClashGame.Troops;
using ClashGame.Resources;
using ClashGame.UI;

namespace ClashGame.Managers
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("State")]
        [SerializeField] private GameState currentState = GameState.Village;

        [Header("Camera")]
        [SerializeField] private Camera mainCamera;
        [SerializeField] private float cameraMoveSpeed = 20f;
        [SerializeField] private float cameraZoomSpeed = 5f;
        [SerializeField] private float minZoom = 5f;
        [SerializeField] private float maxZoom = 30f;

        [Header("References")]
        [SerializeField] private BuildingInfoUI buildingInfoUI;
        [SerializeField] private BattleUI battleUI;

        [Header("Troop Data (for battle deployment)")]
        [SerializeField] private TroopData[] allTroopData;

        public GameState CurrentState => currentState;

        private Building _selectedBuilding;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            if (mainCamera == null)
                mainCamera = Camera.main;
        }

        private void Start()
        {
            SetState(GameState.Village);

            if (BattleManager.Instance != null)
                BattleManager.Instance.OnBattleEnd += OnBattleEnd;
        }

        private void OnDestroy()
        {
            if (BattleManager.Instance != null)
                BattleManager.Instance.OnBattleEnd -= OnBattleEnd;
        }

        private void Update()
        {
            HandleCameraMovement();

            switch (currentState)
            {
                case GameState.Village:
                    HandleVillageInput();
                    break;
                case GameState.Battle:
                case GameState.BattlePrep:
                    HandleBattleInput();
                    break;
            }
        }

        private void HandleCameraMovement()
        {
            if (mainCamera == null) return;

            // WASD / Arrow key movement
            float h = Input.GetAxis("Horizontal");
            float v = Input.GetAxis("Vertical");
            Vector3 move = new Vector3(h, 0, v) * cameraMoveSpeed * Time.deltaTime;
            mainCamera.transform.position += move;

            // Mouse scroll zoom
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (mainCamera.orthographic)
            {
                mainCamera.orthographicSize -= scroll * cameraZoomSpeed;
                mainCamera.orthographicSize = Mathf.Clamp(mainCamera.orthographicSize, minZoom, maxZoom);
            }
            else
            {
                Vector3 camPos = mainCamera.transform.position;
                camPos.y -= scroll * cameraZoomSpeed;
                camPos.y = Mathf.Clamp(camPos.y, minZoom, maxZoom);
                mainCamera.transform.position = camPos;
            }

            // Edge scrolling
            Vector3 mousePos = Input.mousePosition;
            float edgeThreshold = 20f;
            Vector3 edgeMove = Vector3.zero;

            if (mousePos.x <= edgeThreshold) edgeMove.x = -1;
            else if (mousePos.x >= Screen.width - edgeThreshold) edgeMove.x = 1;
            if (mousePos.y <= edgeThreshold) edgeMove.z = -1;
            else if (mousePos.y >= Screen.height - edgeThreshold) edgeMove.z = 1;

            mainCamera.transform.position += edgeMove * cameraMoveSpeed * 0.5f * Time.deltaTime;
        }

        private void HandleVillageInput()
        {
            if (BuildingPlacer.Instance != null && BuildingPlacer.Instance.IsPlacing)
                return;

            if (Input.GetMouseButtonDown(0))
            {
                TrySelectBuilding();
            }
        }

        private void HandleBattleInput()
        {
            if (currentState != GameState.Battle) return;

            if (Input.GetMouseButtonDown(0))
            {
                TryDeployTroop();
            }
        }

        private void TrySelectBuilding()
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, 100f))
            {
                var building = hit.collider.GetComponent<Building>();
                if (building != null)
                {
                    _selectedBuilding = building;
                    buildingInfoUI?.ShowBuildingInfo(building);
                    return;
                }
            }

            // Clicked nothing - deselect
            _selectedBuilding = null;
            buildingInfoUI?.HideInfo();
        }

        private void TryDeployTroop()
        {
            if (BattleManager.Instance == null || !BattleManager.Instance.IsBattleActive) return;

            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, 100f))
            {
                // Deploy currently selected troop type at click position
                if (_selectedTroopForDeployment != null)
                {
                    BattleManager.Instance.DeployTroop(_selectedTroopForDeployment, hit.point);
                }
            }
        }

        private TroopData _selectedTroopForDeployment;

        public void SelectTroopForDeployment(TroopData data)
        {
            _selectedTroopForDeployment = data;
        }

        public void StartBattle()
        {
            if (EnemyBaseGenerator.Instance == null || BattleManager.Instance == null) return;

            int difficulty = BuildingManager.Instance?.GetTownHallLevel() ?? 1;
            var enemyBuildings = EnemyBaseGenerator.Instance.GenerateEnemyBase(difficulty);
            var army = ArmyManager.Instance?.GetArmySnapshot() ?? new Dictionary<TroopType, int>();

            BattleManager.Instance.StartBattle(enemyBuildings, army);
            SetState(GameState.Battle);
            battleUI?.ShowBattleHUD();
        }

        private void OnBattleEnd(BattleResult result, int stars)
        {
            Debug.Log($"Battle ended: {result} with {stars} stars");
            // Clean up enemy base after showing results
        }

        public void ReturnToVillage()
        {
            EnemyBaseGenerator.Instance?.ClearExistingBase();
            SetState(GameState.Village);
        }

        public void SetState(GameState state)
        {
            currentState = state;
        }
    }
}
