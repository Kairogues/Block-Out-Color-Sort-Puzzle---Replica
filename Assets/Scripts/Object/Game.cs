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

    [SerializeField] private Cell cellPrefab;
    [SerializeField] private Block blockPrefab;
    [SerializeField] private ColorPalette colorPalette;

    public GameState GameState;
    public LevelData LevelData;
    public GameStatus Status { get; private set; }
    public float RemainingSeconds { get; private set; }
    public int ActiveDragBlockId { get; private set; } = -1;
    public bool IsDragging => ActiveDragBlockId >= 0;
    public bool IsInputLocked => Status == GameStatus.Won || Status == GameStatus.Lost;
    private Grid2D<Cell> cellGrid;
    private List<Block> blockList;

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

        cellOffset.x = -0.5f * (LevelData.Width - 1) * Cell.CELL_SIZE;
        cellOffset.y = -0.5f * (LevelData.Height - 1) * Cell.CELL_SIZE;
        
        SpawnCells();
        SpawnBlocks();
        //SpawnWalls();
        //SpawnGates();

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


    private void SpawnCells()
    {
        cellGrid = new Grid2D<Cell>(new(LevelData.Width, LevelData.Height));

        for (int x = 0; x < LevelData.Width; x++)
        {
            for (int y = 0; y < LevelData.Height; y++)
            {
                cellGrid[x][y] = Instantiate(
                    cellPrefab,
                    new Vector3(x + cellOffset.x, 0, y + cellOffset.y),
                    Quaternion.identity,
                    transform
                );
            }
        }
    }


    private void SpawnBlocks()
    {
        blockList = new List<Block>(LevelData.Blocks.Count);
        List<BlockData> blockDataList = LevelData.Blocks;

        for (int i = 0; i < LevelData.Blocks.Count; i++)
        {
            Block newBlock = Instantiate(
                    blockPrefab,
                    transform.position,
                    Quaternion.identity,
                    transform
                );

            newBlock.Initialize(
                    i, 
                    blockDataList[i].Offsets, 
                    colorPalette.GetColor(blockDataList[i].Color), 
                    new Vector3(blockDataList[i].WorldPosition.x + cellOffset.x, Block.BLOCK_Y_LEVEL, blockDataList[i].WorldPosition.y + cellOffset.y)
                );

            blockList.Add(newBlock);
        }
    }


    public bool UpdateDragAnchor(Vector2Int candidateAnchor)
    {
        if (!IsDragging || Status != GameStatus.Playing)
        {
            return false;
        }

        int blockId = ActiveDragBlockId;
        if (!GameRule.TryFindShortestPath(GameState, blockId, candidateAnchor, _pathBuffer))
        {
            return false;
        }

        Vector2Int originalAnchor = GameState.GetBlockAnchor(blockId);
        for (int i = 0; i < _pathBuffer.Count; i++)
        {
            Vector2Int stepAnchor = _pathBuffer[i];
            if (GameRule.TryFindMatchingGateExit(GameState, blockId, stepAnchor, out int gateIndex))
            {
                if (stepAnchor != originalAnchor)
                {
                    GameState.SetBlockAnchor(blockId, stepAnchor);
                    BlockMoved?.Invoke(blockId, originalAnchor, stepAnchor);
                }
                HandleBlockExit(blockId, gateIndex, stepAnchor);
                return true;
            }
        }
        if (candidateAnchor != originalAnchor)
        {
            GameState.SetBlockAnchor(blockId, candidateAnchor);
            BlockMoved?.Invoke(blockId, originalAnchor, candidateAnchor);
        }
        return true;
    }


    public bool TryGetActiveBlockAnchor(int blockId, out Vector2Int anchor)
    {
        if (GameState.IsValidBlockId(blockId) && !GameState.IsBlockExited(blockId))
        {
            anchor = GameState.GetBlockAnchor(blockId);
            return true;
        }
        anchor = Vector2Int.zero;
        return false;
    }


    public void Restart()
    {
        LevelData level = LevelData;
        GameState = new GameState(level);
        ActiveDragBlockId = -1;
        RemainingSeconds = Math.Max(0f, level.TimerSeconds);
        Status = GameStatus.Ready;
        Reset?.Invoke();
        TimerChanged?.Invoke(RemainingSeconds);
        StatusChanged?.Invoke(Status);
    }


    private void HandleBlockExit(int blockId, int gateIndex, Vector2Int exitAnchor)
    {
        GameState.MarkBlockExited(blockId);
        ActiveDragBlockId = -1;
        BlockExited?.Invoke(blockId, gateIndex, exitAnchor);
        //if (DidAnyFrozenCountChange())
        //{
        //    FrozenCountsChanged?.Invoke();
        //}
        CheckForWin();
    }

    /*
    private bool DidAnyFrozenCountChange()
    {
        int newExitedCount = GameState.ExitedCount;
        for (int i = 0; i < GameState.BlockCount; i++)
        {
            if (GameState.IsBlockExited(i))
            {
                continue;
            }
            int initialFreeze = GameState.GetInitialFreezeCount(i);
            if (initialFreeze > 0 && initialFreeze >= newExitedCount)
            {
                return true;
            }
        }
        return false;
    }
    */
}
