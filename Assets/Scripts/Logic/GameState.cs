using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GameState
{
    public const int EmptyCell = -1;
    public const int WallCell = -2;

    private  bool[] walls;
    private  int[] occupancy;
    private  BlockColor[] blockColors;
    private  Vector2Int[] blockPositions;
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
        if (levelData == null)
        {
            throw new ArgumentNullException(nameof(levelData));
        }

        if (levelData.Width <= 0 || levelData.Height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(levelData), "Level dimensions must be positive.");
        }

        Level = levelData;
        Width = levelData.Width;
        Height = levelData.Height;

        int cellCount = Width * Height;
        walls = new bool[cellCount];
        occupancy = new int[cellCount];
        for (int i = 0; i < cellCount; i++)
        {
            occupancy[i] = EmptyCell;
        }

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
                    occupancy[idx] = WallCell;
                }
            }
        }

        List<BlockData> blockList = levelData.Blocks;
        BlockCount = blockList != null ? blockList.Count : 0;
        blockPositions = new Vector2Int[BlockCount];
        blockExited = new bool[BlockCount];
        blockOffsets = new Vector2Int[BlockCount][];
        blockColors = new BlockColor[BlockCount];

        for (int blockId = 0; blockId < BlockCount; blockId++)
        {
            BlockData blockdata = blockList[blockId];
            blockPositions[blockId] = blockdata.GridPosition;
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

            MarkBlockOccupied(blockId, blockPositions[blockId]);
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


    public int GetOccupant(int x, int y)
    {
        if (!IsInBounds(x, y))
        {
            return WallCell;
        }
        return occupancy[ToIndex(x, y)];
    }


    public int GetOccupant(Vector2Int cell)
    {
        return GetOccupant(cell.x, cell.y);
    }


    public bool IsCellBlocked(int x, int y, int movingBlockId)
    {
        int occupant = GetOccupant(x, y);
        return occupant != EmptyCell && occupant != movingBlockId;
    }


    public bool IsValidBlockId(int blockId)
    {
        return blockId >= 0 && blockId < BlockCount;
    }


    public Vector2Int GetBlockPosition(int blockId)
    {
        ValidateBlockId(blockId);
        return blockPositions[blockId];
    }


    public int GetBlockOffsetCount(int blockId)
    {
        ValidateBlockId(blockId);
        return blockOffsets[blockId].Length;
    }


    public Vector2Int GetBlockOffset(int blockId, int offsetIndex)
    {
        ValidateBlockId(blockId);
        return blockOffsets[blockId][offsetIndex];
    }


    public BlockColor GetBlockColor(int blockId)
    {
        ValidateBlockId(blockId);
        return blockColors[blockId];
    }


    public bool IsBlockExited(int blockId)
    {
        ValidateBlockId(blockId);
        return blockExited[blockId];
    }


    public bool CanBlockMove(int blockId)
    {
        ValidateBlockId(blockId);
        return !blockExited[blockId];
    }

    
    public void SetBlockPosition(int blockId, Vector2Int newPosition)
    {
        ValidateBlockId(blockId);
        if (blockExited[blockId])
        {
            throw new InvalidOperationException($"Cannot move exited Block {blockId}.");
        }
        if (blockPositions[blockId] == newPosition)
        {
            return;
        }
        ClearBlock(blockId, blockPositions[blockId]);
        blockPositions[blockId] = newPosition;
        MarkBlockOccupied(blockId, newPosition);
    }


    public void MarkBlockExited(int blockId)
    {
        ValidateBlockId(blockId);
        if (blockExited[blockId])
        {
            return;
        }
        ClearBlock(blockId, blockPositions[blockId]);
        blockExited[blockId] = true;
        ExitedCount++;
    }


    private void ClearBlock(int blockId, Vector2Int position)
    {
        Vector2Int[] offsets = blockOffsets[blockId];
        for (int i = 0; i < offsets.Length; i++)
        {
            int x = position.x + offsets[i].x;
            int y = position.y + offsets[i].y;
            if (IsInBounds(x, y))
            {
                int idx = ToIndex(x, y);
                if (occupancy[idx] == blockId)
                {
                    occupancy[idx] = walls[idx] ? WallCell : EmptyCell;
                }
            }
        }
    }


    private void MarkBlockOccupied(int blockId, Vector2Int position)
    {
        Vector2Int[] offsets = blockOffsets[blockId];
        for (int i = 0; i < offsets.Length; i++)
        {
            int x = position.x + offsets[i].x;
            int y = position.y + offsets[i].y;
            if (IsInBounds(x, y))
            {
                int idx = ToIndex(x, y);
                if (!walls[idx])
                {
                    occupancy[idx] = blockId;
                }
            }
        }
    }


    private int ToIndex(int x, int y)
    {
        return y * Width + x;
    }


    private void ValidateBlockId(int blockId)
    {
        if (blockId < 0 || blockId >= BlockCount)
        {
            throw new ArgumentOutOfRangeException(nameof(blockId), $"Invalid Block ID {blockId}.");
        }
    }
}