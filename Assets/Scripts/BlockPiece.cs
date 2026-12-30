using UnityEngine;

public class BlockPiece : MonoBehaviour
{
    [Header("Block Settings")]
    [SerializeField] private GameObject blockUnitPrefab;
    [SerializeField] private Vector2Int[] shape = { new Vector2Int(0, 0), new Vector2Int(1, 0), new Vector2Int(0, 1) };

    public Vector2Int[] GetShape()
    {
        return shape;
    }

    private void Start()
    {
        if (blockUnitPrefab == null)
            return;

        foreach (Vector2Int cell in shape)
        {
            GameObject block = Instantiate(blockUnitPrefab, transform);

            block.transform.localPosition = new Vector3(cell.x, cell.y, 0f);
        }
    }
}
