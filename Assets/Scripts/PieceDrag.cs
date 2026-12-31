
using UnityEngine;

public class PieceDrag : MonoBehaviour
{
    private Camera mainCamera;
    private Vector3 dragOffset;

    private GridManager gridManager;
    private PieceSpawner pieceSpawner;

    private Vector3 originalPosition;
    private Vector3 originalScale;

    private bool isLocked = false;

    [Header("Placement Preview")]
    [SerializeField] private Color validPreviewColor =
        new Color(0.65f, 0.68f, 0.72f, 0.55f);

    [SerializeField] private Color invalidPreviewColor =
        new Color(1f, 0.1f, 0.1f, 0.45f);

    private Transform placementPreviewRoot;
    private SpriteRenderer[] placementPreviewRenderers;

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

        originalPosition = transform.position;
        originalScale = transform.localScale;

        Vector3 mousePosition = GetMouseWorldPosition();

        Vector3 localMouseOffset = transform.InverseTransformPoint(mousePosition);

        transform.localScale = Vector3.one;

        transform.position = mousePosition - transform.TransformVector(localMouseOffset);

        dragOffset = transform.position - mousePosition;
        dragOffset.z = 0f;
    }

    private void OnMouseDrag()
    {
        if (isLocked || mainCamera == null)
            return;

        transform.position = GetMouseWorldPosition() + dragOffset;

        UpdatePlacementPreview();
    }

    private void OnMouseUp()
    {
        ClearPlacementPreview();

        if (isLocked || gridManager == null)
            return;

        BlockPiece blockPiece = GetComponent<BlockPiece>();

        if (blockPiece == null)
            return;

        Vector3 snappedPosition = gridManager.GetNearestCellPosition(transform.position);

        bool placed = gridManager.TryPlacePiece(snappedPosition, blockPiece.GetShape(), blockPiece.transform);

        if (placed)
        {
            // Lock the piece.
            transform.position = snappedPosition;
            transform.SetParent(gridManager.transform, true);

            isLocked = true;

            Collider2D[] colliders =
                GetComponentsInChildren<Collider2D>(true);

            foreach (Collider2D pieceCollider in colliders)
            {
                if (pieceCollider != null)
                    pieceCollider.enabled = false;
            }

            enabled = false;

            // Clear completed lines.
            int linesCleared = gridManager.ClearCompletedLines();

            // Award score and combo points.
            if (ScoreManager.Instance != null)
            {
                int blocksPlaced = blockPiece.GetShape().Length;

                ScoreManager.Instance.RegisterPlacement(blocksPlaced, linesCleared);
            }

            // Notify the spawner.
            if (pieceSpawner != null)
            {
                pieceSpawner.RegisterPlacedPiece(gameObject);
            }
        }
        else
        {
            // Return invalid placement to tray.
            transform.position = originalPosition;
            transform.localScale = originalScale;
        }
    }

    private void CreatePlacementPreview()
    {
        if (placementPreviewRoot != null || gridManager == null)
            return;

        placementPreviewRoot = new GameObject("PlacementPreview").transform;

        placementPreviewRoot.SetParent(gridManager.transform,false);

        BlockPiece blockPiece = GetComponent<BlockPiece>();

        if (blockPiece == null)
            return;

        placementPreviewRenderers = new SpriteRenderer[transform.childCount];

        for (int i = 0; i < transform.childCount; i++)
        {
            Transform originalBlock = transform.GetChild(i);

            SpriteRenderer originalRenderer = originalBlock.GetComponent<SpriteRenderer>();

            if (originalRenderer == null)
                continue;

            GameObject ghostBlock = new GameObject("GhostBlock");

            ghostBlock.transform.SetParent(placementPreviewRoot, false);

            ghostBlock.transform.localPosition = originalBlock.localPosition;

            ghostBlock.transform.localRotation = originalBlock.localRotation;

            ghostBlock.transform.localScale = originalBlock.localScale;

            SpriteRenderer ghostRenderer = ghostBlock.AddComponent<SpriteRenderer>();

            ghostRenderer.sprite = originalRenderer.sprite;
            ghostRenderer.sharedMaterial = originalRenderer.sharedMaterial;

            ghostRenderer.sortingLayerID = originalRenderer.sortingLayerID;

            ghostRenderer.sortingOrder = originalRenderer.sortingOrder - 1;

            ghostRenderer.color = validPreviewColor;

            placementPreviewRenderers[i] = ghostRenderer;
        }
    }

    private void UpdatePlacementPreview()
    {
        if (gridManager == null)
            return;

        BlockPiece blockPiece = GetComponent<BlockPiece>();

        if (blockPiece == null)
            return;

        CreatePlacementPreview();

        if (placementPreviewRoot == null)
            return;

        Vector3 snappedPosition = gridManager.GetNearestCellPosition(transform.position);

        bool isValid = gridManager.CanPlacePiece(snappedPosition, blockPiece.GetShape());

        placementPreviewRoot.position = snappedPosition;

        Color previewColor = isValid ? validPreviewColor : invalidPreviewColor;

        foreach (SpriteRenderer renderer in placementPreviewRenderers)
        {
            if (renderer != null)
                renderer.color = previewColor;
        }
    }

    private void ClearPlacementPreview()
    {
        if (placementPreviewRoot != null)
        {
            Destroy(placementPreviewRoot.gameObject);

            placementPreviewRoot = null;
            placementPreviewRenderers = null;
        }
    }

    // Input methods called by individual block colliders.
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
