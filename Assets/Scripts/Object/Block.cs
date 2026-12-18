using System.Collections.Generic;
using UnityEngine;

public class Block : MonoBehaviour
{
    public const float BLOCK_HEIGHT = 1.0F;
    public const float BLOCK_Y_LEVEL = 0.5F;
    private const float DRAG_Y_OFFSET = 0.02F;
    private const float COLLISION_SKIN_WIDTH = 0.01F;
    private const float MINIMUM_SWEEP_DISTANCE = 0.0001F;

    [SerializeField] private GameObject blockCellPrefab;
    [SerializeField] private Rigidbody body;
    [SerializeField] private float cellFillRatio = 0.975f;
    [SerializeField] private float maxFollowSpeed = 30f;

    public int BlockId { get; private set; }

    private Vector3 localHitPoint;
    private Vector3 targetWorldPosition;
    private bool isExiting;
    private bool isDragging;

    public void Initialize(int id, List<Vector2Int> localCells, Color color, Vector3 originWorldPosition)
    {
        BlockId = id;
        isExiting = false;
        isDragging = false;
        transform.position = originWorldPosition;
        targetWorldPosition = originWorldPosition;

        body.isKinematic = true;
        body.position = originWorldPosition;

        ClearVisuals();
        BuildMeshFromCells(localCells, color);
        Physics.SyncTransforms();
    }


    public void MoveTo(Vector3 newWorldPosition)
    {
        if (isExiting)
        {
            return;
        }

        if (!isDragging)
        {
            Vector3 position = transform.position;
            position.y = BLOCK_Y_LEVEL + DRAG_Y_OFFSET;
            transform.position = position;
            Physics.SyncTransforms();
        }

        targetWorldPosition = newWorldPosition;
        isDragging = true;
    }


    public void StopMoving()
    {
        isDragging = false;

        Vector3 pos = transform.position;
        pos.y = BLOCK_Y_LEVEL;
        transform.position = pos;
        Physics.SyncTransforms();
    }


    public void SetLocalHitPoint(Vector3 newLocalHitPoint)
    {
        localHitPoint = newLocalHitPoint;
    }


    public void PlayExitAndDestroy()
    {
        isExiting = true;
        gameObject.SetActive(false);
        Destroy(gameObject);
    }


    private void Update()
    {
        if (isExiting || !isDragging)
        {
            return;
        }

        Vector3 worldHitPoint = transform.TransformPoint(localHitPoint);
        Vector3 delta = targetWorldPosition - worldHitPoint;
        delta.y = 0f;
        delta = Vector3.ClampMagnitude(delta, maxFollowSpeed * Time.deltaTime);

        MoveAxis(new Vector3(delta.x, 0f, 0f));
        MoveAxis(new Vector3(0f, 0f, delta.z));
    }


    private void MoveAxis(Vector3 axisDelta)
    {
        float distance = axisDelta.magnitude;
        if (distance < MINIMUM_SWEEP_DISTANCE)
        {
            return;
        }

        Vector3 direction = axisDelta / distance;
        if (body.SweepTest(direction, out RaycastHit hit, distance + COLLISION_SKIN_WIDTH, QueryTriggerInteraction.Ignore))
        {
            distance = Mathf.Max(0f, hit.distance - COLLISION_SKIN_WIDTH);
        }

        transform.position += direction * distance;
        Physics.SyncTransforms();
    }


    private void ClearVisuals()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Destroy(transform.GetChild(i).gameObject);
        }
    }


    private void BuildMeshFromCells(List<Vector2Int> localCells, Color blockColor)
    {
        if (localCells == null || localCells.Count == 0)
        {
            return;
        }

        HashSet<Vector2Int> cellSet = new HashSet<Vector2Int>(localCells);
        float cellWidth = Cell.CELL_SIZE * cellFillRatio;
        float gap = Cell.CELL_SIZE * (1f - cellFillRatio);

        float bridgeThickness = gap + 0.02f;
        float bridgeWidth = cellWidth - 0.006f;
        float bridgeHeight = BLOCK_HEIGHT - 0.006f;

        // Spawn main cells
        foreach (Vector2Int localCell in localCells)
        {
            GameObject cell = Instantiate(blockCellPrefab, transform);
            cell.name = $"Cell_{localCell.x}_{localCell.y}";
            cell.transform.localPosition = new Vector3(localCell.x * Cell.CELL_SIZE, 0f, localCell.y * Cell.CELL_SIZE);
            cell.transform.localScale = new Vector3(cellWidth, BLOCK_HEIGHT, cellWidth);

            cell.GetComponentInChildren<Renderer>().material.color = blockColor;
        }

        // Spawn bridges between adjacent cells + center fillers for 2x2 squares
        foreach (Vector2Int localCell in localCells)
        {
            bool hasRight = cellSet.Contains(localCell + Vector2Int.right);
            bool hasUp = cellSet.Contains(localCell + Vector2Int.up);

            if (hasRight)
            {
                SpawnConnector(
                    $"BridgeH_{localCell.x}_{localCell.y}",
                    new Vector3((localCell.x + 0.5f) * Cell.CELL_SIZE, 0f, localCell.y * Cell.CELL_SIZE),
                    new Vector3(bridgeThickness, bridgeHeight, bridgeWidth),
                    blockColor
                );
            }

            if (hasUp)
            {
                SpawnConnector(
                    $"BridgeV_{localCell.x}_{localCell.y}",
                    new Vector3(localCell.x * Cell.CELL_SIZE, 0f, (localCell.y + 0.5f) * Cell.CELL_SIZE),
                    new Vector3(bridgeWidth, bridgeHeight - 0.006f, bridgeThickness),
                    blockColor
                );
            }

            // Fill the center pinhole on 2x2 regions
            if (hasRight && hasUp && cellSet.Contains(localCell + Vector2Int.right + Vector2Int.up))
            {
                SpawnConnector(
                    $"CornerFill_{localCell.x}_{localCell.y}",
                    new Vector3((localCell.x + 0.5f) * Cell.CELL_SIZE, 0f, (localCell.y + 0.5f) * Cell.CELL_SIZE),
                    new Vector3(bridgeThickness, bridgeHeight - 0.012f, bridgeThickness),
                    blockColor
                );
            }
        }
    }


    private void SpawnConnector(string objectName, Vector3 localPosition, Vector3 localScale, Color blockColor)
    {
        GameObject connector = GameObject.CreatePrimitive(PrimitiveType.Cube);
        connector.name = objectName;
        connector.transform.SetParent(transform, false);
        connector.transform.localPosition = localPosition;
        connector.transform.localScale = localScale;

        if (connector.TryGetComponent<Collider>(out var collider))
        {
            Destroy(collider);
        }

        if (connector.TryGetComponent<Renderer>(out var renderer))
        {
            renderer.material.color = blockColor;
        }
    }


    private static void ApplyMaterial(GameObject obj, Material mat)
    {
        if (obj.TryGetComponent<Renderer>(out var rend))
        {
            rend.sharedMaterial = mat;
        }
    }
}