using System.Collections.Generic;
using UnityEngine;

public static class GameRule
{
    public static bool CanPlaceBlockAt(GameState state, int blockId, Vector2Int position)
    {
        if (state == null || !state.IsValidBlockId(blockId) || state.IsBlockExited(blockId))
        {
            return false;
        }
        
        int offsetCount = state.GetBlockOffsetCount(blockId);
        for (int i = 0; i < offsetCount; i++)
        {
            Vector2Int offset = state.GetBlockOffset(blockId, i);
            int boardX = position.x + offset.x;
            int boardY = position.y + offset.y;
            if (!state.IsInBounds(boardX, boardY) || state.IsCellBlocked(boardX, boardY, blockId))
            {
                return false;
            }
        }
        return true;
    }


    public static bool TryFindMatchingGateExit(GameState state, int blockId, Vector2Int position, out int gateIndex)
    {
        gateIndex = -1;
        if (!CanPlaceBlockAt(state, blockId, position))
        {
            return false;
        }

        List<GateData> gates = state.Level.Gates;
        if (gates == null || gates.Count == 0)
        {
            return false;
        }

        BlockColor blockColor = state.GetBlockColor(blockId);
        for (int i = 0; i < gates.Count; i++)
        {
            GateData gate = gates[i];
            if (gate != null && gate.Span >= 1 && gate.Color == blockColor && CanExitThroughGate(state, blockId, position, gate))
            {
                gateIndex = i;
                return true;
            }
        }

        return false;
    }

    private static bool CanExitThroughGate(GameState state, int blockId, Vector2Int position, GateData gate)
    {
        Vector2Int outwardDirection = GateData.GetGateDirectionVector(gate.OutwardDirection);
        Vector2Int spanDirection = GateData.GetSpanDirectionVector(gate.OutwardDirection);
        int offsetCount = state.GetBlockOffsetCount(blockId);

        bool hasFlushCell = false;
        for (int i = 0; i < offsetCount; i++)
        {
            Vector2Int rel = position + state.GetBlockOffset(blockId, i) - gate.AnchorCell;
            int perpCoord = Dot(rel, spanDirection);
            int forwardCoord = Dot(rel, outwardDirection);

            if (perpCoord < 0 || perpCoord >= gate.Span || forwardCoord > 0)
            {
                return false;
            }

            if (forwardCoord == 0)
            {
                hasFlushCell = true;
            }
        }

        if (!hasFlushCell)
        {
            return false;
        }

        for (int i = 0; i < offsetCount; i++)
        {
            Vector2Int check = position + state.GetBlockOffset(blockId, i) + outwardDirection;
            while (Dot(check - gate.AnchorCell, outwardDirection) <= 0)
            {
                if (state.IsCellBlocked(check.x, check.y, blockId))
                {
                    return false;
                }
                check += outwardDirection;
            }
        }

        return true;
    }

    private static int Dot(Vector2Int a, Vector2Int b) {
        return a.x * b.x + a.y * b.y;
    }
}
