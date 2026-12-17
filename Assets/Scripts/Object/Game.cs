using System;
using System.Collections.Generic;
using UnityEngine;

public enum GameStatus
{
    Ready = 0,
    Playing = 1,
    Won = 2,
    Lost = 3
}

public class Game : MonoBehaviour
{
    private readonly List<Vector2Int> _pathBuffer = new List<Vector2Int>(32);
    
    public event Action<int, Vector2Int, Vector2Int> BlockMoved;
    public event Action<int, int, Vector2Int> BlockExited;
    public event Action<float> TimerChanged;
    public event Action Reset;
    public event Action<GameStatus> StatusChanged;

    public GameState GameState;
    public LevelData LevelData;
    public GameStatus Status { get; private set; }
    public float RemainingSeconds { get; private set; }
    public int ActiveDragBlockId { get; private set; } = -1;
    public bool IsDragging => ActiveDragBlockId >= 0;
    public bool IsInputLocked => Status == GameStatus.Won || Status == GameStatus.Lost;



    private void Update()
    {
        if (Status != GameStatus.Playing)
        {
            return;
        }

        HandleDrag();

        CheckForBlockExit();

        CheckForWin();

        float nextSeconds = RemainingSeconds - Time.deltaTime;
        if (nextSeconds < 0f)
        {
            nextSeconds = 0f;
        }
        RemainingSeconds = nextSeconds;
        TimerChanged?.Invoke(RemainingSeconds);
        
        CheckForGameOver();
    }


    public void Initialize(LevelData level)
    {
        if (level == null)
        {
            throw new ArgumentNullException(nameof(level));
        }

        GameState = new GameState(level);
        RemainingSeconds = Math.Max(0f, level.TimerSeconds);
        Status = GameStatus.Ready;
        ActiveDragBlockId = -1;
    }


    private bool TryBeginDrag(int blockId)
    {
        if (IsInputLocked || IsDragging)
        {
            return false;
        }

        if (!GameState.IsValidBlockId(blockId) || !GameState.CanBlockMove(blockId))
        {
            return false;
        }

        ActiveDragBlockId = blockId;
        if (Status == GameStatus.Ready)
        {
            Status = GameStatus.Playing;
            StatusChanged?.Invoke(Status);
        }

        return true;
    }


    private void EndDrag()
    {
        ActiveDragBlockId = -1;
    }


    private void HandleDrag()
    {
        
    }


    private void CheckForBlockExit()
    {
        
    }


    private void CheckForWin()
    {
        if (GameState.RemainingBlockCount == 0 && Status == GameStatus.Playing)
        {
            Status = GameStatus.Won;
            StatusChanged?.Invoke(Status);
        }
    }


    private void CheckForGameOver()
    {
        if (RemainingSeconds <= 0f && GameState.RemainingBlockCount > 0)
        {
            ActiveDragBlockId = -1;
            Status = GameStatus.Lost;
            StatusChanged?.Invoke(Status);
        }
    }
}
