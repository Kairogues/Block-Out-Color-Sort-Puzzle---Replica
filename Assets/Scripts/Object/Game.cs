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
    private Grid2D<Cell> cellGrid;

    [SerializeField] private Cell cellPrefab;

    private Vector2 cellOffset;



    private void Awake()
    {
        Initialize();
    }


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


    public void Initialize()
    {
        if (LevelData == null)
        {
            throw new ArgumentNullException(nameof(LevelData));
        }

        cellGrid = new Grid2D<Cell>(new(LevelData.Width, LevelData.Height));

        cellOffset.x = -0.5f * (LevelData.Width - 1);
        cellOffset.y = -0.5f * (LevelData.Height - 1);
        for (int x = 0; x < LevelData.Width; x++)
        {
            for (int y = 0; y < LevelData.Height; y++)
            {
                cellGrid[x][y] = SpawnCell(x, y);
            }
        }

        GameState = new GameState(LevelData);
        RemainingSeconds = Math.Max(0f, LevelData.TimerSeconds);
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


    private Cell SpawnCell(float x, float y)
    {
        GameObject cellInstance = Instantiate(
                cellPrefab.gameObject,
                new Vector3(x + cellOffset.x, 0, y + cellOffset.y),
                Quaternion.identity,
                transform
            );

        if (cellInstance.TryGetComponent(out Cell cell))
        {

        }

        return cell;
    }
}
