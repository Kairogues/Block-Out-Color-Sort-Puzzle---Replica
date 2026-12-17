using System;
using System.Collections.Generic;
using UnityEngine;

public static class GameRule
{
    private static readonly Vector2Int[] DirectionVector =
    {
        new Vector2Int(0, 1),
        new Vector2Int(0, -1),
        new Vector2Int(-1, 0),
        new Vector2Int(1, 0)
    };

    public static bool CanPlaceBlockAt(GameState state, int blockId, Vector2Int anchor)
    {
        if (state == null || !state.IsValidBlockId(blockId) || state.IsBlockExited(blockId))
        {
            return false;
        }
        
        int offsetCount = state.GetBlockOffsetCount(blockId);
        for (int i = 0; i < offsetCount; i++)
        {
            Vector2Int offset = state.GetBlockOffset(blockId, i);
            int boardX = anchor.x + offset.x;
            int boardY = anchor.y + offset.y;
            if (!state.IsInBounds(boardX, boardY))
            {
                return false;
            }
        }
        return true;
    }
}
