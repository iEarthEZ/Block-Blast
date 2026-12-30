using UnityEngine;

public class GridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField] private GameObject cellPrefab;
    [SerializeField] private int columns = 10;
    [SerializeField] private int rows = 10;
    [SerializeField] private float cellSpacing = 1f;

    private void Start()
    {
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
}
