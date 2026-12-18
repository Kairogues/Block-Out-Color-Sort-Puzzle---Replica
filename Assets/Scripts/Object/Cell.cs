using UnityEngine;

public class Cell : MonoBehaviour
{
    public const float CELL_SIZE = 1.0F;

    public Vector2Int CellPosition;



    public void Initialize(Vector2Int cellPosition)
    {
        CellPosition = cellPosition;
    }
}
