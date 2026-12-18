using UnityEngine;

public enum GateDirection
{
    Up = 0,
    Down = 1,
    Left = 2,
    Right = 3
}

[System.Serializable]
public class GateData
{
    [SerializeField] private BlockColor color = BlockColor.Red;
    [SerializeField] private Vector2Int anchorCell;
    [SerializeField] private GateDirection outwardDirection = GateDirection.Up;
    [SerializeField] private int span = 1;

    public BlockColor Color => color;
    public Vector2Int AnchorCell => anchorCell;
    public GateDirection OutwardDirection => outwardDirection;
    public int Span => span;



    public static Vector2Int GetGateDirectionVector(GateDirection direction)
    {
        switch (direction)
        {
            case GateDirection.Up:
                return new Vector2Int(0, 1);
            case GateDirection.Down:
                return new Vector2Int(0, -1);
            case GateDirection.Left:
                return new Vector2Int(-1, 0);
            case GateDirection.Right:
                return new Vector2Int(1, 0);
            default:
                return Vector2Int.zero;
        }
    }


    public static Vector2Int GetSpanDirectionVector(GateDirection direction)
    {
        switch (direction)
        {
            case GateDirection.Up:
            case GateDirection.Down:
                return new Vector2Int(1, 0);
            case GateDirection.Left:
            case GateDirection.Right:
                return new Vector2Int(0, 1);
            default:
                return Vector2Int.zero;
        }
    }


    public static bool IsVerticalGate(GateDirection direction)
    {
        if (direction == GateDirection.Up || direction == GateDirection.Down)
        {
            return true;
        }

        return false;
    }
}
