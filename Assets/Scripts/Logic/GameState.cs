using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GameState
{
    public const int EmptyCell = -1;
    public const int WallCell = -2;

    private  bool[] walls;
    private  BlockColor[] blockColors;
    private  Vector2Int[] blockAnchors;
    private  Vector2Int[][] blockOffsets;
    private  bool[] blockExited;

    public LevelData Level { get; }
    public int Width { get; }
    public int Height { get; }
    public int BlockCount { get; }
    public int ExitedCount { get; private set; }
    public int RemainingBlockCount => BlockCount - ExitedCount;



    public GameState(LevelData levelData)
    {
        Level = levelData;
        Width = levelData.Width;
        Height = levelData.Height;

        int cellCount = Width * Height;
        walls = new bool[cellCount];

        List<Vector2Int> wallList = levelData.Walls;
        if (wallList != null)
        {
            for (int i = 0; i < wallList.Count; i++)
            {
                Vector2Int wall = wallList[i];
                if (IsInBounds(wall.x, wall.y))
                {
                    int idx = ToIndex(wall.x, wall.y);
                    walls[idx] = true;
                }
            }
        }

        List<BlockData> blockList = levelData.Blocks;
        BlockCount = blockList != null ? blockList.Count : 0;
        blockAnchors = new Vector2Int[BlockCount];
        blockExited = new bool[BlockCount];
        blockOffsets = new Vector2Int[BlockCount][];
        blockColors = new BlockColor[BlockCount];

        for (int blockId = 0; blockId < BlockCount; blockId++)
        {
            BlockData blockdata = blockList[blockId];
            blockAnchors[blockId] = blockdata.Anchor;
            blockColors[blockId] = blockdata.Color;

            List<Vector2Int> srcOffsets = blockdata.Offsets;
            if (srcOffsets != null && srcOffsets.Count > 0)
            {
                Vector2Int[] copy = new Vector2Int[srcOffsets.Count];
                for (int j = 0; j < srcOffsets.Count; j++)
                {
                    copy[j] = srcOffsets[j];
                }
                blockOffsets[blockId] = copy;
            }
            else
            {
                blockOffsets[blockId] = new[] { Vector2Int.zero };
            }
        }
    }


    public bool IsInBounds(int x, int y)
    {
        return x >= 0 && x < Width && y >= 0 && y < Height;
    }


    public bool IsInBounds(Vector2Int cell)
    {
        return IsInBounds(cell.x, cell.y);
    }


    public bool IsWall(int x, int y)
    {
        return !IsInBounds(x, y) || walls[ToIndex(x, y)];
    }


    public bool IsWall(Vector2Int cell)
    {
        return IsWall(cell.x, cell.y);
    }


    private int ToIndex(int x, int y)
    {
        return y * Width + x;
    }
}