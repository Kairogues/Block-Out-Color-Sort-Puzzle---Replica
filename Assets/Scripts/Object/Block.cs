using System.Collections.Generic;
using UnityEngine;

public class Block : MonoBehaviour
{
    public const float BLOCK_HEIGHT = 1.0F;
    public const float BLOCK_Y_LEVEL = 0.5F;

    [SerializeField] private GameObject blockCellPrefab;
    [SerializeField] private MovementComponent movementComponent;
    [SerializeField] private float cellFillRatio = 0.975f;
    [SerializeField] private float movementSpeed = 15.0f;

    public int BlockId { get; private set; }

    private Vector3 touchingPosition;
    private Vector3 targetWorldPosition;
    private bool isExiting;

    public void Initialize(int id, List<Vector2Int> localCells, Color color, Vector3 originWorldPosition) {
        BlockId = id;
        isExiting = false;
        transform.position = originWorldPosition;
        targetWorldPosition = originWorldPosition;

        movementComponent.SetSpeed(movementSpeed);

        ClearVisuals();
        BuildMeshFromCells(localCells, color);
    }


    public void MoveTo(Vector3 newWorldPosition) {
        if (isExiting) {
            return;
        }

        targetWorldPosition = newWorldPosition;
    }


    public void PlayExitAndDestroy() {
        isExiting = true;
        Destroy(gameObject);
    }


    private void Update() {
        if (isExiting) {
            return;
        }

        movementComponent.SetDirection((targetWorldPosition - touchingPosition).normalized);
    }


    private void ClearVisuals() {
        for (int i = transform.childCount - 1; i >= 0; i--) {
            Destroy(transform.GetChild(i).gameObject);
        }
    }


    private void BuildMeshFromCells(List<Vector2Int> localCells, Color blockColor) {
        if (localCells == null || localCells.Count == 0) 
        {
            return;
        }
        
        HashSet<Vector2Int> cellSet = new HashSet<Vector2Int>(localCells);
        float cellWidth = Cell.CELL_SIZE * cellFillRatio;
        float gap = Cell.CELL_SIZE * (1f - cellFillRatio);

        float bridgeThickness = gap + 0.02f;
        float bridgeHeight = BLOCK_HEIGHT - 0.002f;

        // Spawn main cells
        foreach (Vector2Int localCell in localCells) {
            GameObject cell = Instantiate(blockCellPrefab, transform);
            cell.name = $"Cell_{localCell.x}_{localCell.y}";
            cell.transform.localPosition = new Vector3(localCell.x * Cell.CELL_SIZE, 0f, localCell.y * Cell.CELL_SIZE);
            cell.transform.localScale = new Vector3(cellWidth, BLOCK_HEIGHT, cellWidth);
            
            cell.GetComponentInChildren<Renderer>().material.color = blockColor;
        }

        // Spawn bridges between adjacent cells + center fillers for 2x2 squares
        foreach (Vector2Int localCell in localCells) {
            bool hasRight = cellSet.Contains(localCell + Vector2Int.right);
            bool hasUp = cellSet.Contains(localCell + Vector2Int.up);

            if (hasRight) {
                SpawnConnector(
                    $"BridgeH_{localCell.x}_{localCell.y}",
                    new Vector3((localCell.x + 0.5f) * Cell.CELL_SIZE, 0f, localCell.y * Cell.CELL_SIZE),
                    new Vector3(bridgeThickness, bridgeHeight, cellWidth),
                    blockColor
                );
            }

            if (hasUp) {
                SpawnConnector(
                    $"BridgeV_{localCell.x}_{localCell.y}",
                    new Vector3(localCell.x * Cell.CELL_SIZE, 0f, (localCell.y + 0.5f) * Cell.CELL_SIZE),
                    new Vector3(cellWidth, bridgeHeight, bridgeThickness),
                    blockColor
                );
            }

            // Fill the center pinhole on 2x2 regions
            if (hasRight && hasUp && cellSet.Contains(localCell + Vector2Int.right + Vector2Int.up)) {
                SpawnConnector(
                    $"CornerFill_{localCell.x}_{localCell.y}",
                    new Vector3((localCell.x + 0.5f) * Cell.CELL_SIZE, 0f, (localCell.y + 0.5f) * Cell.CELL_SIZE),
                    new Vector3(bridgeThickness, bridgeHeight, bridgeThickness),
                    blockColor
                );
            }
        }
    }


    private void SpawnConnector(string objectName, Vector3 localPosition, Vector3 localScale, Color blockColor) {
        GameObject connector = GameObject.CreatePrimitive(PrimitiveType.Cube);
        connector.name = objectName;
        connector.transform.SetParent(transform, false);
        connector.transform.localPosition = localPosition;
        connector.transform.localScale = localScale;

        if (connector.TryGetComponent<Collider>(out var collider)) {
            Destroy(collider);
        }

        if (connector.TryGetComponent<Renderer>(out var renderer)) {
            renderer.material.color = blockColor;
        }
    }


    private static void ApplyMaterial(GameObject obj, Material mat) {
        if (obj.TryGetComponent<Renderer>(out var rend)) {
            rend.sharedMaterial = mat;
        }
    }
}