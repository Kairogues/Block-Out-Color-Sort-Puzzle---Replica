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

    [SerializeField] private MouseDragManager mouseDragManager;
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

        mouseDragManager.DragStarted += OnMouseDragStarted;
        mouseDragManager.DragHovered += OnMouseDragHovered;
        mouseDragManager.DragReleased += OnMouseDragReleased;
    }


    private void OnMouseDragStarted(Block draggingBlock)
    {
        if (IsInputLocked || IsDragging || !GameState.CanBlockMove(draggingBlock.BlockId))
        {
            return;
        }

        ActiveDragBlockId = draggingBlock.BlockId;
        if (Status == GameStatus.Ready)
        {
            Status = GameStatus.Playing;
            StatusChanged?.Invoke(Status);
        }
    }


    private void OnMouseDragHovered(Vector2Int cellPosition)
    {
        if (!IsDragging || Status != GameStatus.Playing)
        {
            return;
        }

        Vector2Int originalPosition = GameState.GetBlockPosition(ActiveDragBlockId);
        if (cellPosition != originalPosition)
        {
            GameState.SetBlockPosition(ActiveDragBlockId, cellPosition);
            BlockMoved?.Invoke(ActiveDragBlockId, originalPosition, cellPosition);
        }

        if (GameRule.TryFindMatchingGateExit(GameState, ActiveDragBlockId, cellPosition, out int gateIndex))
        {
            HandleBlockExit(ActiveDragBlockId, gateIndex, cellPosition);
        }
    }


    private void OnMouseDragReleased()
    {
        if (!IsDragging)
        {
            return;
        }

        if (TryGetActiveBlockPosition(ActiveDragBlockId, out Vector2Int position))
        {
            Vector3 snapPos = new Vector3(
                position.x * Cell.CELL_SIZE + cellOffset.x,
                Block.BLOCK_Y_LEVEL,
                position.y * Cell.CELL_SIZE + cellOffset.y
            );
            blockList[ActiveDragBlockId].transform.position = snapPos;
            Physics.SyncTransforms();
        }

        ActiveDragBlockId = -1;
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

                cellGrid[x][y].Initialize(new(x, y));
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
                    new Vector3(blockDataList[i].GridPosition.x + cellOffset.x, Block.BLOCK_Y_LEVEL, blockDataList[i].GridPosition.y + cellOffset.y)
                );

            blockList.Add(newBlock);
        }
    }


    public bool TryGetActiveBlockPosition(int blockId, out Vector2Int position)
    {
        if (GameState.IsValidBlockId(blockId) && !GameState.IsBlockExited(blockId))
        {
            position = GameState.GetBlockPosition(blockId);
            return true;
        }
        position = Vector2Int.zero;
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


    private void HandleBlockExit(int blockId, int gateIndex, Vector2Int exitPosition)
    {
        GameState.MarkBlockExited(blockId);
        ActiveDragBlockId = -1;
        BlockExited?.Invoke(blockId, gateIndex, exitPosition);

        CheckForWin();
    }
}
