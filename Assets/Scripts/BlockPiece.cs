using UnityEngine;

public class BlockPiece : MonoBehaviour
{
    [Header("Block Settings")]
    [SerializeField] private GameObject blockUnitPrefab;
    [SerializeField] private Vector2Int[] shape;

    private bool blocksSpawned = false;

    public Vector2Int[] GetShape()
    {
        return shape;
    }

    public void Initialize(Vector2Int[] newShape)
    {
        if (newShape == null || newShape.Length == 0)
        {
            Debug.LogError("Cannot initialize a piece with an empty shape!", this);
            return;
        }

        shape = newShape;
        SpawnBlocks();
    }

    private void Start()
    {
        SpawnBlocks();
    }

    private void SpawnBlocks()
    {
        if (blocksSpawned)
            return;

        if (blockUnitPrefab == null)
        {
            Debug.LogError("Block Unit Prefab is not assigned!", this);
            return;
        }

        if (shape == null || shape.Length == 0)
        {
            Debug.LogError("Block shape is empty!", this);
            return;
        }

        foreach (Vector2Int cell in shape)
        {
            GameObject block = Instantiate(blockUnitPrefab, transform);
            block.transform.localPosition = new Vector3(cell.x, cell.y, 0f);
        }

        blocksSpawned = true;
    }
}
