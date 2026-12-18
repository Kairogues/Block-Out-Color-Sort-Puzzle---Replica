using System.Collections.Generic;
using UnityEngine;

public class Gate : MonoBehaviour
{
    public const float GATE_HEIGHT = 1.0F;
    public const float GATE_Y_LEVEL = 0.5F;

    [SerializeField] private GameObject gateCellPrefab;
    [SerializeField] private float cellFillRatio = 1.0f;

    public int GateId { get; private set; }
    public GateDirection OutwardDirection { get; private set; }
    public int Span { get; private set; }



    public void Initialize(int id, GateDirection outwardDirection, int span, Color color, Vector3 originWorldPosition)
    {
        GateId = id;
        OutwardDirection = outwardDirection;
        Span = span;
        transform.position = originWorldPosition;

        List<Vector2Int> localCells = BuildLocalCells(outwardDirection, span);

        ClearVisuals();
        BuildMeshFromCells(localCells, color);
    }


    private static List<Vector2Int> BuildLocalCells(GateDirection outwardDirection, int span)
    {
        List<Vector2Int> localCells = new List<Vector2Int>(span);
        Vector2Int spanDirection = GateData.GetSpanDirectionVector(outwardDirection);

        for (int i = 0; i < span; i++)
        {
            localCells.Add(spanDirection * i);
        }

        return localCells;
    }


    private void ClearVisuals()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Destroy(transform.GetChild(i).gameObject);
        }
    }


    private void BuildMeshFromCells(List<Vector2Int> localCells, Color gateColor)
    {
        if (gateCellPrefab == null || localCells == null || localCells.Count == 0)
        {
            return;
        }

        HashSet<Vector2Int> cellSet = new HashSet<Vector2Int>(localCells);
        float cellWidth = Cell.CELL_SIZE * cellFillRatio;
        float gap = Cell.CELL_SIZE * (1f - cellFillRatio);

        float bridgeThickness = gap + 0.02f;
        float bridgeWidth = cellWidth - 0.006f;
        float bridgeHeight = GATE_HEIGHT - 0.006f;

        foreach (Vector2Int localCell in localCells)
        {
            GameObject cell = Instantiate(gateCellPrefab, transform);
            cell.name = $"Cell_{localCell.x}_{localCell.y}";
            cell.transform.localPosition = new Vector3(localCell.x * Cell.CELL_SIZE, 0f, localCell.y * Cell.CELL_SIZE);
            cell.transform.localScale = new Vector3(cellWidth, GATE_HEIGHT, cellWidth);

            Renderer renderer = cell.GetComponentInChildren<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = gateColor;
            }
        }

        if (gap <= 0.0001f)
        {
            return;
        }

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
                    gateColor
                );
            }

            if (hasUp)
            {
                SpawnConnector(
                    $"BridgeV_{localCell.x}_{localCell.y}",
                    new Vector3(localCell.x * Cell.CELL_SIZE, 0f, (localCell.y + 0.5f) * Cell.CELL_SIZE),
                    new Vector3(bridgeWidth, bridgeHeight - 0.006f, bridgeThickness),
                    gateColor
                );
            }
        }
    }


    private void SpawnConnector(string objectName, Vector3 localPosition, Vector3 localScale, Color gateColor)
    {
        GameObject connector = GameObject.CreatePrimitive(PrimitiveType.Cube);
        connector.name = objectName;
        connector.layer = gameObject.layer;
        connector.transform.SetParent(transform, false);
        connector.transform.localPosition = localPosition;
        connector.transform.localScale = localScale;

        if (connector.TryGetComponent<Collider>(out var collider))
        {
            Destroy(collider);
        }

        if (connector.TryGetComponent<Renderer>(out var renderer))
        {
            renderer.material.color = gateColor;
        }
    }
}
