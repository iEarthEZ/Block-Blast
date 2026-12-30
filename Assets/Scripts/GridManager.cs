using UnityEngine;

public class GridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField] private GameObject cellPrefab;
    [SerializeField] private int columns = 10;
    [SerializeField] private int rows = 10;
    [SerializeField] private float cellSpacing = 1f;
    private bool[,] occupied;

    private void Start()
    {
        occupied = new bool[columns, rows];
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

    public bool TryPlacePiece(Vector3 piecePosition, Vector2Int[] shape)
    {
        Vector2 startPosition = new Vector2(transform.position.x - (columns - 1) * cellSpacing / 2f, transform.position.y - (rows - 1) * cellSpacing / 2f);

        int startX = Mathf.RoundToInt((piecePosition.x - piecePosition.y) / cellSpacing);
        int startY = Mathf.RoundToInt((piecePosition.y - piecePosition.y) / cellSpacing);

        foreach (Vector2Int cell in shape)
        {
            int x = startX + cell.x;
            int y = startY + cell.y;

            if (x < 0 || x >= columns || y < 0 || y >= rows)
                return false;

            if (occupied[x, y])
                return false;
        }

        foreach (Vector2Int cell in shape)
        {
            int x = startX + cell.x;
            int y = startY + cell.y;

            occupied[x, y] = true;
        }
        
        return true;
    }
}
