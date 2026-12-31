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

    public void SetPieceSpawner(PieceSpawner spawner)
    {
        pieceSpawner = spawner;
    }

    private Vector3 GetMouseWorldPosition()
    {
        Vector3 mousePosition = Input.mousePosition;
        mousePosition.z = transform.position.z - mainCamera.transform.position.z;
        return mainCamera.ScreenToWorldPoint(mousePosition);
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
        if (isLocked || gridManager == null)
            return;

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

            int blocksPlaced = blockPiece.GetShape().Length;

            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.AddPlacementScore(blocksPlaced);
                ScoreManager.Instance.AddLineClearScore(linesCleared);
            }

            if (linesCleared > 0)
            {
                Debug.Log("Lines cleared: " + linesCleared);
            }

            isLocked = true;

            if (pieceSpawner != null)
            {
                pieceSpawner.RegisterPlacedPiece(gameObject);
            }

            Collider2D[] colliders = GetComponentsInChildren<Collider2D>(true);

            foreach (Collider2D pieceCollider in colliders)
            {
                if (pieceCollider != null)
                    pieceCollider.enabled = false;
            }

            enabled = false;
        }
        else
        {
            transform.position = originalPosition;
        }
    }

    public void HandleMouseDown()
    {
        OnMouseDown();
    }

    public void HandleMouseDrag()
    {
        OnMouseDrag();
    }

    public void HandleMouseUp()
    {
        OnMouseUp();
    }
}
