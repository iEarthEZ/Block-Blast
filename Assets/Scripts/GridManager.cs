using System.Collections;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField] private GameObject cellPrefab;
    [SerializeField] private int columns = 8;
    [SerializeField] private int rows = 8;
    [SerializeField] private float cellSpacing = 1f;
    [SerializeField] private float clearAnimationDuration = 0.25f;

    private bool[,] occupied;
    private GameObject[,] placedBlocks;

    private void Awake()
    {
        occupied = new bool[columns, rows];
        placedBlocks = new GameObject[columns, rows];

        if (cellPrefab == null)
        {
            Debug.LogError("Cell Prefab is not assigned!", this);
            return;
        }

        Vector2 startPosition = new Vector2(
            transform.position.x - (columns - 1) * cellSpacing / 2f,
            transform.position.y - (rows - 1) * cellSpacing / 2f
        );

        for (int x = 0; x < columns; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                Vector3 position = new Vector3(
                    startPosition.x + x * cellSpacing,
                    startPosition.y + y * cellSpacing,
                    0f
                );

                Instantiate(cellPrefab, position, Quaternion.identity, transform);
            }
        }
    }

    public Vector3 GetNearestCellPosition(Vector3 worldPosition)
    {
        Vector2 startPosition = new Vector2(
            transform.position.x - (columns - 1) * cellSpacing / 2f,
            transform.position.y - (rows - 1) * cellSpacing / 2f
        );

        int x = Mathf.RoundToInt(
            (worldPosition.x - startPosition.x) / cellSpacing
        );

        int y = Mathf.RoundToInt(
            (worldPosition.y - startPosition.y) / cellSpacing
        );

        return new Vector3(
            startPosition.x + x * cellSpacing,
            startPosition.y + y * cellSpacing,
            worldPosition.z
        );
    }

    public bool CanPlacePiece(Vector3 piecePosition, Vector2Int[] shape)
    {
        if (occupied == null || shape == null || shape.Length == 0)
            return false;

        Vector2 startPosition = new Vector2(transform.position.x - (columns - 1) * cellSpacing / 2f, transform.position.y - (rows - 1) * cellSpacing / 2f);

        int startX = Mathf.RoundToInt((piecePosition.x - startPosition.x) / cellSpacing);
        int startY = Mathf.RoundToInt((piecePosition.y - startPosition.y) / cellSpacing);

        foreach (Vector2Int cell in shape)
        {
            int x = startX + cell.x;
            int y = startY + cell.y;

            if (x < 0 || x >= columns || y < 0 || y >= rows)
                return false;

            if (occupied[x, y])
                return false;
        }
        return true;
    }

    public bool TryPlacePiece(
        Vector3 piecePosition,
        Vector2Int[] shape,
        Transform pieceTransform)
    {
        if (occupied == null || placedBlocks == null)
            return false;

        if (shape == null || shape.Length == 0 || pieceTransform == null ||
            pieceTransform.childCount < shape.Length)
        {
            return false;
        }

        Vector2 startPosition = new Vector2(
            transform.position.x - (columns - 1) * cellSpacing / 2f,
            transform.position.y - (rows - 1) * cellSpacing / 2f
        );

        int startX = Mathf.RoundToInt(
            (piecePosition.x - startPosition.x) / cellSpacing
        );

        int startY = Mathf.RoundToInt(
            (piecePosition.y - startPosition.y) / cellSpacing
        );

        foreach (Vector2Int cell in shape)
        {
            int x = startX + cell.x;
            int y = startY + cell.y;

            if (x < 0 || x >= columns || y < 0 || y >= rows)
                return false;

            if (occupied[x, y])
                return false;
        }

        for (int i = 0; i < shape.Length; i++)
        {
            int x = startX + shape[i].x;
            int y = startY + shape[i].y;

            occupied[x, y] = true;
            placedBlocks[x, y] = pieceTransform.GetChild(i).gameObject;
        }

        return true;
    }

    public int ClearCompletedLines()
    {
        if (occupied == null || placedBlocks == null)
            return 0;

        bool[] fullRows = new bool[rows];
        bool[] fullColumns = new bool[columns];
        int linesCleared = 0;

        for (int y = 0; y < rows; y++)
        {
            bool complete = true;

            for (int x = 0; x < columns; x++)
            {
                if (!occupied[x, y])
                {
                    complete = false;
                    break;
                }
            }

            fullRows[y] = complete;
        }

        for (int x = 0; x < columns; x++)
        {
            bool complete = true;

            for (int y = 0; y < rows; y++)
            {
                if (!occupied[x, y])
                {
                    complete = false;
                    break;
                }
            }

            fullColumns[x] = complete;
        }

        for (int y = 0; y < rows; y++)
        {
            if (!fullRows[y])
                continue;

            linesCleared++;

            for (int x = 0; x < columns; x++)
            {
                ClearCell(x, y);
            }
        }

        for (int x = 0; x < columns; x++)
        {
            if (!fullColumns[x])
                continue;

            linesCleared++;

            for (int y = 0; y < rows; y++)
            {
                ClearCell(x, y);
            }
        }

        return linesCleared;
    }

    public bool[,] GetBoardStateCopy()
    {
        if (occupied == null)
        {
            Debug.LogError("Board has not been initialized!", this);
            return null;
        }

        bool[,] boardCopy = new bool[columns, rows];

        for (int x = 0; x < columns; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                boardCopy[x, y] = occupied[x, y];
            }
        }

        return boardCopy;
    }

    private void ClearCell(int x, int y)
    {
        GameObject block = placedBlocks[x, y];

        placedBlocks[x, y] = null;
        occupied[x, y] = false;

        if (block != null)
        {
            StartCoroutine(AnimateBlockClear(block));
        }
    }

    private IEnumerator AnimateBlockClear(GameObject block)
    {
        SpriteRenderer sprite = block.GetComponent<SpriteRenderer>();

        Vector3 originalScale = block.transform.localScale;
        Color originalColor = sprite != null ? sprite.color : Color.white;

        float elapsed = 0f;

        while (elapsed < clearAnimationDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / clearAnimationDuration);

            block.transform.localScale = Vector3.Lerp(originalScale, Vector3.zero, progress);

            if (sprite != null)
            {
                Color fadedColor = originalColor;
                fadedColor.a = Mathf.Lerp(1f, 0f, progress);
                sprite.color = fadedColor;
            }

            yield return null;
        }

        Destroy(block);
    }
}
