using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class MouseDragManager : MonoBehaviour
{
    public event Action<Block> DragStarted;
    public event Action<Vector2Int> DragHovered;
    public event Action DragReleased;


    private const float MAX_RAYCAST_DISTANCE = 10.0F;

    [SerializeField] private Camera targetCamera;
    [SerializeField] private LayerMask blockLayerMask = ~0;
    [SerializeField] private LayerMask cellLayerMask = ~0;

    private Block currentHoldingBlock = null;
    private Vector2Int currentHoveringCellPosition = new Vector2Int(-99, -99);
    private Plane dragPlane;



    private void Awake()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }
    }


    private void Update()
    {
        if (Mouse.current == null) {
            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame) {
            TryPickBlock();
        } else if (Mouse.current.leftButton.wasReleasedThisFrame) {
            ReleaseBlock();
        }

        if (currentHoldingBlock != null && Mouse.current.leftButton.isPressed) {
            Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
            Ray ray = targetCamera.ScreenPointToRay(mouseScreenPos);

            if (dragPlane.Raycast(ray, out float enter)) {
                Vector3 worldPoint = ray.GetPoint(enter);
                currentHoldingBlock.MoveTo(worldPoint);
            }

            HoverOverCell();
        }
    }


    private void TryPickBlock() {
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Ray ray = targetCamera.ScreenPointToRay(mouseScreenPos);

        if (Physics.Raycast(ray, out RaycastHit hit, 100f, blockLayerMask)) {
            Block block = hit.collider.GetComponentInParent<Block>();
            if (block != null) {
                currentHoldingBlock = block;
                dragPlane = new Plane(Vector3.up, hit.point);

                Vector3 localHitPoint = block.transform.InverseTransformPoint(hit.point);
                block.SetLocalHitPoint(localHitPoint);
                DragStarted?.Invoke(currentHoldingBlock);
            }
        }
    }


    private void HoverOverCell()
    {
        Debug.DrawRay(currentHoldingBlock.transform.position, Vector3.down * MAX_RAYCAST_DISTANCE, Color.red);

        if (Physics.Raycast(currentHoldingBlock.transform.position, Vector3.down, out RaycastHit hit, MAX_RAYCAST_DISTANCE, cellLayerMask)) {
            Cell cell = hit.collider.GetComponent<Cell>();
            if (cell != null)
            {
                Debug.Log($"Hit: {hit.collider.gameObject.name} at {hit.point} (distance: {hit.distance})");
                if (currentHoveringCellPosition != cell.CellPosition)
                {
                    currentHoveringCellPosition = cell.CellPosition;
                    DragHovered?.Invoke(currentHoveringCellPosition);
                }
            }
        }
    }


    private void ReleaseBlock()
    {
        if (currentHoldingBlock == null) {
            return;
        }

        currentHoldingBlock.SetLocalHitPoint(Vector3.zero);
        currentHoldingBlock.StopMoving();
        currentHoldingBlock = null;
        currentHoveringCellPosition = new Vector2Int(-99, -99);
        DragReleased?.Invoke();
    }

    /*
    public static MouseDragManager Instance;

    [SerializeField] private AudioClip pickupSFX;
    [SerializeField] private AudioClip dropSFX;

    private Block draggingBlock;



    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }


    public void PickUpCell(CellSpawner cellSpawner)
    {
        holdingCellOrigin = cellSpawner;
        holdingCell = holdingCellOrigin.Cell;
        holdingCellStartPosition = holdingCell.transform.position;
        AudioManager.Instance.PlaySoundFX(pickupSFX, transform, 1.0f);
        //Debug.Log("Picking up...");
    }


    public void DragCell(Vector2 screenPosition)
    {
        if (!holdingCell)
        {
            return;
        }

        Ray ray = Camera.main.ScreenPointToRay(screenPosition);

        Plane boardPlane = new Plane(Vector3.up, holdingCellStartPosition);

        if (boardPlane.Raycast(ray, out float distance))
        {
            Vector3 worldPosition = ray.GetPoint(distance);

            holdingCell.transform.position = new Vector3(
                worldPosition.x,
                holdingCellStartPosition.y + 0.1f,
                worldPosition.z
            );
        }
    }


    public bool IsHoldingValidCell()
    {
        if (holdingCell == null)
        {
            return false;
        }

        return true;
    }


    public void HoverOverCell(Cell cell)
    {
        currentHoveringCell = cell;
        //Debug.Log("Hovering over " + cell.Coord.x + ":" + cell.Coord.y);
    }


    public void StopHoveringCell(Cell cell)
    {
        if (currentHoveringCell == cell)
        {
            currentHoveringCell = null;
        }
    }


    public void DropOverCell()
    {
        if (currentHoveringCell && holdingCellOrigin)
        {
            //Debug.Log("Dropped success");
            currentHoveringCell.DropCellSuccess();
            currentHoveringCell.Setup(holdingCellOrigin.CellData);
            holdingCellOrigin.DropSuccess();
            Destroy(holdingCell);
        } else
        {
            holdingCell.transform.position = holdingCellOrigin.transform.position;
        }

        AudioManager.Instance.PlaySoundFX(dropSFX, transform, 1.0f);

        //Debug.Log("No cell to drop");
        holdingCellOrigin = null;
        holdingCell = null;
        currentHoveringCell = null;
    }*/
}