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
    [SerializeField] private BoardCamera boardCamera;
    [SerializeField] private Cell cellPrefab;
    [SerializeField] private Block blockPrefab;
    [SerializeField] private GameObject wallPrefab;
    [SerializeField] private Gate gatePrefab;
    [SerializeField] private ColorPalette colorPalette;
    [SerializeField] private LevelDatalog levelDatalog;

    public GameState GameState;
    public LevelData LevelData;
    public bool HasNextLevel => levelDatalog != null && currentLevelIndex + 1 < levelDatalog.Count;
    public GameStatus Status { get; private set; }
    public float RemainingSeconds { get; private set; }
    public int ActiveDragBlockId { get; private set; } = -1;
    public bool IsDragging => ActiveDragBlockId >= 0;
    public bool IsInputLocked => Status == GameStatus.Won || Status == GameStatus.Lost;
    private Grid2D<Cell> cellGrid;
    private List<Block> blockList;
    private List<GameObject> wallList;
    private List<Gate> gateList;
    private int currentLevelIndex;

    private Vector2 cellOffset;



    private void Awake()
    {
        mouseDragManager.DragStarted += OnMouseDragStarted;
        mouseDragManager.DragHovered += OnMouseDragHovered;
        mouseDragManager.DragReleased += OnMouseDragReleased;

        if (levelDatalog != null && levelDatalog.Count > 0)
        {
            LevelData = levelDatalog.GetLevel(currentLevelIndex);
        }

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

        mouseDragManager.CancelDrag();
        mouseDragManager.IsInputLocked = false;
        ClearBoard();

        cellOffset.x = -0.5f * (LevelData.Width - 1) * Cell.CELL_SIZE;
        cellOffset.y = -0.5f * (LevelData.Height - 1) * Cell.CELL_SIZE;
        
        SpawnCells();
        SpawnBlocks();
        SpawnWalls();
        SpawnGates();
        Physics.SyncTransforms();

        if (boardCamera != null)
        {
            boardCamera.SetBoardSize(LevelData.Width, LevelData.Height);
        }

        GameState = new GameState(LevelData);
        RemainingSeconds = Math.Max(0f, LevelData.TimerSeconds);
        Status = GameStatus.Ready;
        ActiveDragBlockId = -1;

        Reset?.Invoke();
        TimerChanged?.Invoke(RemainingSeconds);
        StatusChanged?.Invoke(Status);
    }


    private void OnMouseDragStarted(Block draggingBlock)
    {
        if (IsInputLocked || IsDragging || !GameState.CanBlockMove(draggingBlock.BlockId))
        {
            mouseDragManager.CancelDrag();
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
            mouseDragManager.CancelDrag();
            mouseDragManager.IsInputLocked = true;
            StatusChanged?.Invoke(Status);
        }
    }


    private void CheckForGameOver()
    {
        if (RemainingSeconds <= 0f && GameState.RemainingBlockCount > 0)
        {
            mouseDragManager.CancelDrag();
            mouseDragManager.IsInputLocked = true;
            ActiveDragBlockId = -1;
            Status = GameStatus.Lost;
            StatusChanged?.Invoke(Status);
        }
    }


    private void ClearBoard()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            GameObject child = transform.GetChild(i).gameObject;
            child.SetActive(false);
            Destroy(child);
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
                    new Vector3(x * Cell.CELL_SIZE + cellOffset.x, 0, y * Cell.CELL_SIZE + cellOffset.y),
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
                    new Vector3(blockDataList[i].GridPosition.x * Cell.CELL_SIZE + cellOffset.x, Block.BLOCK_Y_LEVEL, blockDataList[i].GridPosition.y * Cell.CELL_SIZE + cellOffset.y)
                );

            blockList.Add(newBlock);
        }
    }


    private void SpawnWalls()
    {
        HashSet<Vector2Int> gateBorderCells = new HashSet<Vector2Int>();
        for (int i = 0; i < LevelData.Gates.Count; i++) {
            GateData gate = LevelData.Gates[i];

            if (gate.Span < 1)
            {
                continue;
            }

            Vector2Int outwardDirection = GateData.GetGateDirectionVector(gate.OutwardDirection);
            Vector2Int spanDirection = GateData.GetSpanDirectionVector(gate.OutwardDirection);
            for (int span = 0; span < gate.Span; span++)
            {
                gateBorderCells.Add(gate.AnchorCell + outwardDirection + spanDirection * span);
            }
        }

        HashSet<Vector2Int> wallCells = new HashSet<Vector2Int>();

        for (int x = -1; x <= LevelData.Width; x++) {
            wallCells.Add(new Vector2Int(x, -1));
            wallCells.Add(new Vector2Int(x, LevelData.Height));
        }

        for (int y = 0; y < LevelData.Height; y++) {
            wallCells.Add(new Vector2Int(-1, y));
            wallCells.Add(new Vector2Int(LevelData.Width, y));
        }

        for (int i = 0; i < LevelData.Walls.Count; i++) {
            Vector2Int wall = LevelData.Walls[i];
            if (wall.x >= 0 && wall.x < LevelData.Width && wall.y >= 0 && wall.y < LevelData.Height) {
                wallCells.Add(wall);
            }
        }

        wallCells.ExceptWith(gateBorderCells);

        wallList = new List<GameObject>(wallCells.Count);
        Vector3 prefabScale = wallPrefab.transform.localScale;
        Vector3 wallScale = new Vector3(Cell.CELL_SIZE * prefabScale.x, prefabScale.y, Cell.CELL_SIZE * prefabScale.z);
        float wallY = wallScale.y * 0.5f;

        foreach (Vector2Int cellPosition in wallCells)
        {
            Vector3 worldPos = new Vector3(
                cellPosition.x * Cell.CELL_SIZE + cellOffset.x,
                wallY,
                cellPosition.y * Cell.CELL_SIZE + cellOffset.y
            );

            GameObject wall = Instantiate(wallPrefab, worldPos, Quaternion.identity, transform);
            wall.name = $"Wall_{cellPosition.x}_{cellPosition.y}";
            wall.transform.localScale = wallScale;
            wallList.Add(wall);
        }
    }


    private void SpawnGates()
    {
        gateList = new List<Gate>(LevelData.Gates.Count);
        List<GateData> gateDataList = LevelData.Gates;

        for (int i = 0; i < gateDataList.Count; i++)
        {
            GateData gateData = gateDataList[i];
            if (gateData.Span < 1)
            {
                continue;
            }

            Vector2Int outwardDirection = GateData.GetGateDirectionVector(gateData.OutwardDirection);
            Vector2Int originCell = gateData.AnchorCell + outwardDirection;

            Gate newGate = Instantiate(
                gatePrefab,
                transform.position,
                Quaternion.identity,
                transform
            );

            newGate.name = $"Gate_{i}_{gateData.Color}";
            newGate.Initialize(
                i,
                gateData.OutwardDirection,
                gateData.Span,
                colorPalette.GetColor(gateData.Color),
                new Vector3(originCell.x * Cell.CELL_SIZE + cellOffset.x, Gate.GATE_Y_LEVEL, originCell.y * Cell.CELL_SIZE + cellOffset.y)
            );

            gateList.Add(newGate);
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
        Initialize();
    }


    public void NextLevel()
    {
        if (!HasNextLevel)
        {
            return;
        }

        currentLevelIndex++;
        LevelData = levelDatalog.GetLevel(currentLevelIndex);
        Initialize();
    }


    private void HandleBlockExit(int blockId, int gateIndex, Vector2Int exitPosition)
    {
        GameState.MarkBlockExited(blockId);
        ActiveDragBlockId = -1;
        mouseDragManager.CancelDrag();
        blockList[blockId].PlayExitAndDestroy();
        BlockExited?.Invoke(blockId, gateIndex, exitPosition);

        CheckForWin();
    }
}
