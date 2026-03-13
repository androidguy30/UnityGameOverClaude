using System.Collections.Generic;
using UnityEngine;

namespace ClashGame.Core
{
    public class GridSystem : MonoBehaviour
    {
        public static GridSystem Instance { get; private set; }

        [SerializeField] private int gridWidth = 40;
        [SerializeField] private int gridHeight = 40;
        [SerializeField] private float cellSize = 1f;
        [SerializeField] private Vector3 originPosition = new Vector3(-20, 0, -20);

        private bool[,] _occupiedCells;
        private Dictionary<Vector2Int, GameObject> _cellToBuilding = new Dictionary<Vector2Int, GameObject>();

        public int GridWidth => gridWidth;
        public int GridHeight => gridHeight;
        public float CellSize => cellSize;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            _occupiedCells = new bool[gridWidth, gridHeight];
        }

        public Vector3 GetWorldPosition(int x, int z)
        {
            return new Vector3(x, 0, z) * cellSize + originPosition;
        }

        public Vector2Int GetGridPosition(Vector3 worldPosition)
        {
            Vector3 offset = worldPosition - originPosition;
            int x = Mathf.FloorToInt(offset.x / cellSize);
            int z = Mathf.FloorToInt(offset.z / cellSize);
            return new Vector2Int(x, z);
        }

        public bool CanPlaceBuilding(int gridX, int gridZ, int width, int height)
        {
            for (int x = gridX; x < gridX + width; x++)
            {
                for (int z = gridZ; z < gridZ + height; z++)
                {
                    if (x < 0 || x >= gridWidth || z < 0 || z >= gridHeight)
                        return false;
                    if (_occupiedCells[x, z])
                        return false;
                }
            }
            return true;
        }

        public void OccupyCells(int gridX, int gridZ, int width, int height, GameObject building)
        {
            for (int x = gridX; x < gridX + width; x++)
            {
                for (int z = gridZ; z < gridZ + height; z++)
                {
                    _occupiedCells[x, z] = true;
                    _cellToBuilding[new Vector2Int(x, z)] = building;
                }
            }
        }

        public void FreeCells(int gridX, int gridZ, int width, int height)
        {
            for (int x = gridX; x < gridX + width; x++)
            {
                for (int z = gridZ; z < gridZ + height; z++)
                {
                    _occupiedCells[x, z] = false;
                    _cellToBuilding.Remove(new Vector2Int(x, z));
                }
            }
        }

        public GameObject GetBuildingAt(int gridX, int gridZ)
        {
            Vector2Int key = new Vector2Int(gridX, gridZ);
            return _cellToBuilding.ContainsKey(key) ? _cellToBuilding[key] : null;
        }

        public Vector3 GetBuildingCenterWorld(int gridX, int gridZ, int width, int height)
        {
            Vector3 corner = GetWorldPosition(gridX, gridZ);
            return corner + new Vector3(width * cellSize / 2f, 0, height * cellSize / 2f);
        }

        public void DrawGizmos()
        {
            Gizmos.color = Color.white;
            for (int x = 0; x <= gridWidth; x++)
            {
                Vector3 start = GetWorldPosition(x, 0);
                Vector3 end = GetWorldPosition(x, gridHeight);
                Gizmos.DrawLine(start, end);
            }
            for (int z = 0; z <= gridHeight; z++)
            {
                Vector3 start = GetWorldPosition(0, z);
                Vector3 end = GetWorldPosition(gridWidth, z);
                Gizmos.DrawLine(start, end);
            }
        }

        private void OnDrawGizmos()
        {
            DrawGizmos();
        }
    }
}
