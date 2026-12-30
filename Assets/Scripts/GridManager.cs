using UnityEngine;

public class GridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField] private GameObject cellPrefab;
    [SerializeField] private int columns = 10;
    [SerializeField] private int rows = 10;
    [SerializeField] private float cellSpacing = 1f;

    private bool[,] occupied;
    private GameObject[,] placedBlocks;

    private void Start()
    {
        occupied = new bool[columns, rows];
        placedBlocks = new GameObject[columns, rows];

        if (cellPrefab == null)
        {
            return;
        }

        Vector2 startPosition = new Vector2(-(columns - 1) * cellSpacing / 2f, -(rows - 1) * cellSpacing / 2f);

        for (int x = 0; x < columns; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                Vector3 position = new Vector3(startPosition.x + x * cellSpacing, startPosition.y + y * cellSpacing, 0f);

                Instantiate(cellPrefab, position, Quaternion.identity, transform);
            }
        }
    }

    public Vector3 GetNearestCellPosition(Vector3 worldPosition)
    {
        Vector2 startPosition = new Vector2(transform.position.x - (columns - 1) * cellSpacing / 2f, transform.position.y - (rows - 1) * cellSpacing / 2f);

        int x = Mathf.RoundToInt((worldPosition.x - startPosition.x) / cellSpacing);
        int y = Mathf.RoundToInt((worldPosition.y - startPosition.y) / cellSpacing);

        return new Vector3(startPosition.x + x * cellSpacing, startPosition.y + y * cellSpacing, worldPosition.z);
    }

    public bool TryPlacePiece(Vector3 piecePosition, Vector2Int[] shape, Transform pieceTransform)
    {
        if (shape == null || shape.Length == 0 || pieceTransform == null || pieceTransform.childCount < shape.Length)
        {
            return false;
        }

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

        for (int i = 0; i < shape.Length; i++)
        {
            int x = startX + shape[i].x;
            int y = startY + shape[i].y;

            occupied[x, y] = true;
            placedBlocks[x, y] = pieceTransform.GetChild(i).gameObject;
        }

        return true;
    }
}
