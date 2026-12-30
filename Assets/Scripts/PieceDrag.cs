using UnityEngine;

public class PieceDrag : MonoBehaviour
{
    private Camera mainCamera;
    private Vector3 dragOffset;
    private GridManager gridManager;
    private PieceSpawner pieceSpawner;
    private Vector3 originalPosition;
    private bool isLocked = false;

    private void Awake()
    {
        mainCamera = Camera.main;
        gridManager = FindObjectOfType<GridManager>();
    }

    private Vector3 GetMouseWorldPosition()
    {
        Vector3 mousePosition = Input.mousePosition;

        mousePosition.z = transform.position.z - mainCamera.transform.position.z;

        return mainCamera.ScreenToWorldPoint(mousePosition);
    }

    public void SetPieceSpawner(PieceSpawner spawner)
    {
        pieceSpawner = spawner;
    }

    private void OnMouseDown()
    {
        if (isLocked || mainCamera == null)
            return;
        
        dragOffset = transform.position - GetMouseWorldPosition();
        dragOffset.z = 0f;
        originalPosition = transform.position;
    }

    private void OnMouseDrag()
    {
        if (isLocked || mainCamera == null)
            return;
        
        transform.position = GetMouseWorldPosition() + dragOffset;
    }

    private void OnMouseUp()
    {
        if (gridManager == null)
        {
            return;
        }
        
        BlockPiece blockPiece = GetComponent<BlockPiece>();

        if (blockPiece == null)
            return;
        
        Vector3 snappedPosition = gridManager.GetNearestCellPosition(transform.position);

        bool placed = gridManager.TryPlacePiece(snappedPosition, blockPiece.GetShape(), blockPiece.transform);

        if (placed)
        {
            transform.position = snappedPosition;

            transform.SetParent(gridManager.transform, true);

            int linesCleared = gridManager.ClearCompletedLines();

            if (linesCleared > 0)
            {
                Debug.Log("lines cleared: " + linesCleared);
            }

            isLocked = true;

            if (pieceSpawner != null)
            {
                pieceSpawner.RegisterPlacedPiece();
            }

            Collider2D collider2D = GetComponent<Collider2D>();

            if (collider2D != null)
                collider2D.enabled = false;

            // prevent moving an already placed piece
            enabled = false;
        }
        else
        {
            // if invalid placement return the piece to original position
            transform.position = originalPosition;
        }
    }
}
