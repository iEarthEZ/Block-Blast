using UnityEngine;

public class PieceDrag : MonoBehaviour
{
    private Camera mainCamera;
    private Vector3 dragOffset;
    private GridManager gridManager;

    private Vector3 originalPosition;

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

    private void OnMouseDown()
    {
        if (mainCamera == null)
            return;
        
        dragOffset = transform.position - GetMouseWorldPosition();
        dragOffset.z = 0f;
        originalPosition = transform.position;
    }

    private void OnMouseDrag()
    {
        if (mainCamera == null)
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

        bool placed = gridManager.TryPlacePiece(snappedPosition, blockPiece.GetShape());

        if (placed)
        {
            transform.position = snappedPosition;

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
