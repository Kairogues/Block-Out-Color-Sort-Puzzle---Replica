using System.Collections.Generic;
using UnityEngine;

public enum BlockColor
{
    Red = 0,
    Blue = 1,
    Green = 2,
    Yellow = 3,
    Purple = 4,
    Orange = 5,
    Cyan = 6,
    Pink = 7
}

[System.Serializable]
public class BlockData
{
    [SerializeField] private BlockColor color = BlockColor.Red;
    [SerializeField] private Vector2Int worldPosition;
    [SerializeField] private List<Vector2Int> offsets = new List<Vector2Int> { Vector2Int.zero };
    [SerializeField] private int freezeCount;

    public BlockColor Color => color;
    public Vector2Int WorldPosition => worldPosition;
    public List<Vector2Int> Offsets => offsets;
    public int FreezeCount => freezeCount;
}
