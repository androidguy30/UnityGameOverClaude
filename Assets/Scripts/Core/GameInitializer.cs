using UnityEngine;
using ClashGame.Resources;
using ClashGame.Buildings;
using ClashGame.Troops;
using ClashGame.Battle;
using ClashGame.Managers;
using ClashGame.SaveSystem;

namespace ClashGame.Core
{
    /// <summary>
    /// Bootstraps all game systems. Attach to a single root GameObject in the scene.
    /// </summary>
    public class GameInitializer : MonoBehaviour
    {
        [Header("Scene Setup")]
        [SerializeField] private bool createGroundPlane = true;
        [SerializeField] private float groundSize = 50f;
        [SerializeField] private Material groundMaterial;

        private void Awake()
        {
            EnsureManager<ResourceManager>("ResourceManager");
            EnsureManager<GridSystem>("GridSystem");
            EnsureManager<BuildingManager>("BuildingManager");
            EnsureManager<BuildingPlacer>("BuildingPlacer");
            EnsureManager<ArmyManager>("ArmyManager");
            EnsureManager<BattleManager>("BattleManager");
            EnsureManager<EnemyBaseGenerator>("EnemyBaseGenerator");
            EnsureManager<SaveManager>("SaveManager");
            EnsureManager<GameManager>("GameManager");

            if (createGroundPlane)
                CreateGround();

            SetupCamera();
        }

        private T EnsureManager<T>(string name) where T : MonoBehaviour
        {
            T existing = FindObjectOfType<T>();
            if (existing != null) return existing;

            GameObject obj = new GameObject(name);
            return obj.AddComponent<T>();
        }

        private void CreateGround()
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.position = Vector3.zero;
            ground.transform.localScale = new Vector3(groundSize / 10f, 1, groundSize / 10f);
            ground.layer = LayerMask.NameToLayer("Default");

            var renderer = ground.GetComponent<Renderer>();
            if (renderer != null)
            {
                if (groundMaterial != null)
                {
                    renderer.material = groundMaterial;
                }
                else
                {
                    renderer.material.color = new Color(0.3f, 0.6f, 0.2f); // Grass green
                }
            }
        }

        private void SetupCamera()
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                GameObject camObj = new GameObject("Main Camera");
                cam = camObj.AddComponent<Camera>();
                camObj.tag = "MainCamera";
                camObj.AddComponent<AudioListener>();
            }

            // Isometric-style camera setup
            cam.transform.position = new Vector3(0, 25, -20);
            cam.transform.rotation = Quaternion.Euler(50, 0, 0);

            if (cam.GetComponent<CameraController>() == null)
                cam.gameObject.AddComponent<CameraController>();
        }
    }
}
