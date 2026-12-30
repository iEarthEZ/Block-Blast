using UnityEngine;

public class PieceSpawner : MonoBehaviour
{
    [SerializeField] private GameObject piecePrefab;
    [SerializeField] private Transform[] spawnPoints;

    private int piecesPlacedThisSet = 0;

    private Vector2Int[][] shapes =
    {
        // Single
        new Vector2Int[]
        {
            new Vector2Int(0, 0)
        },

        // Line 2H
        new Vector2Int[]
        {
            new Vector2Int(0, 0),
            new Vector2Int(1, 0)
        },

        // Line 2V
        new Vector2Int[]
        {
            new Vector2Int(0, 0),
            new Vector2Int(0, 1)
        },

        // Line 3H
        new Vector2Int[]
        {
            new Vector2Int(0, 0),
            new Vector2Int(1, 0),
            new Vector2Int(2, 0)
        },

        // Line 3V
        new Vector2Int[]
        {
            new Vector2Int(0, 0),
            new Vector2Int(0, 1),
            new Vector2Int(0, 2)
        },

        // Line 4H
        new Vector2Int[]
        {
            new Vector2Int(0, 0),
            new Vector2Int(1, 0),
            new Vector2Int(2, 0),
            new Vector2Int(3, 0)
        },

        // Line 4V
        new Vector2Int[]
        {
            new Vector2Int(0, 0),
            new Vector2Int(0, 1),
            new Vector2Int(0, 2),
            new Vector2Int(0, 3)
        },

        // Line 5H
        new Vector2Int[]
        {
            new Vector2Int(0, 0),
            new Vector2Int(1, 0),
            new Vector2Int(2, 0),
            new Vector2Int(3, 0),
            new Vector2Int(4, 0)
        },

        // Line 5V
        new Vector2Int[]
        {
            new Vector2Int(0, 0),
            new Vector2Int(0, 1),
            new Vector2Int(0, 2),
            new Vector2Int(0, 3),
            new Vector2Int(0, 4)
        },

        // Square 2x2
        new Vector2Int[]
        {
            new Vector2Int(0, 0),
            new Vector2Int(1, 0),
            new Vector2Int(0, 1),
            new Vector2Int(1, 1)
        },

        // Rectangle 3x2
        new Vector2Int[]
        {
            new Vector2Int(0, 0),
            new Vector2Int(1, 0),
            new Vector2Int(2, 0),
            new Vector2Int(0, 1),
            new Vector2Int(1, 1),
            new Vector2Int(2, 1)
        },

        // Rectangle 2x3
        new Vector2Int[]
        {
            new Vector2Int(0, 0),
            new Vector2Int(1, 0),
            new Vector2Int(0, 1),
            new Vector2Int(1, 1),
            new Vector2Int(0, 2),
            new Vector2Int(1, 2)
        },

        // Square 3x3
        new Vector2Int[]
        {
            new Vector2Int(0, 0),
            new Vector2Int(1, 0),
            new Vector2Int(2, 0),
            new Vector2Int(0, 1),
            new Vector2Int(1, 1),
            new Vector2Int(2, 1),
            new Vector2Int(0, 2),
            new Vector2Int(1, 2),
            new Vector2Int(2, 2)
        },

        // Corner BL
        new Vector2Int[]
        {
            new Vector2Int(0, 0),
            new Vector2Int(1, 0),
            new Vector2Int(0, 1)
        },

        // Corner BR
        new Vector2Int[]
        {
            new Vector2Int(0, 0),
            new Vector2Int(1, 0),
            new Vector2Int(1, 1)
        },

        // Corner TL
        new Vector2Int[]
        {
            new Vector2Int(0, 0),
            new Vector2Int(0, 1),
            new Vector2Int(1, 1)
        },

        // Corner TR
        new Vector2Int[]
        {
            new Vector2Int(1, 0),
            new Vector2Int(0, 1),
            new Vector2Int(1, 1)
        },

        // L1
        new Vector2Int[]
        {
            new Vector2Int(0, 0),
            new Vector2Int(0, 1),
            new Vector2Int(0, 2),
            new Vector2Int(1, 0)
        },

        // L2
        new Vector2Int[]
        {
            new Vector2Int(0, 0),
            new Vector2Int(1, 0),
            new Vector2Int(2, 0),
            new Vector2Int(0, 1)
        },

        // L3
        new Vector2Int[]
        {
            new Vector2Int(1, 0),
            new Vector2Int(1, 1),
            new Vector2Int(1, 2),
            new Vector2Int(0, 2)
        },

        // L4
        new Vector2Int[]
        {
            new Vector2Int(0, 0),
            new Vector2Int(1, 0),
            new Vector2Int(2, 0),
            new Vector2Int(2, 1)
        },

        // J1
        new Vector2Int[]
        {
            new Vector2Int(1, 0),
            new Vector2Int(1, 1),
            new Vector2Int(1, 2),
            new Vector2Int(0, 0)
        },

        // J2
        new Vector2Int[]
        {
            new Vector2Int(0, 0),
            new Vector2Int(1, 0),
            new Vector2Int(2, 0),
            new Vector2Int(0, 1)
        },

        // J3
        new Vector2Int[]
        {
            new Vector2Int(0, 0),
            new Vector2Int(0, 1),
            new Vector2Int(0, 2),
            new Vector2Int(1, 2)
        },

        // J4
        new Vector2Int[]
        {
            new Vector2Int(0, 1),
            new Vector2Int(1, 1),
            new Vector2Int(2, 1),
            new Vector2Int(2, 0)
        },

        // Large Corner 1
        new Vector2Int[]
        {
            new Vector2Int(0, 0),
            new Vector2Int(1, 0),
            new Vector2Int(2, 0),
            new Vector2Int(0, 1),
            new Vector2Int(0, 2)
        },

        // Large Corner 2
        new Vector2Int[]
        {
            new Vector2Int(0, 0),
            new Vector2Int(0, 1),
            new Vector2Int(0, 2),
            new Vector2Int(1, 2),
            new Vector2Int(2, 2)
        },

        // Large Corner 3
        new Vector2Int[]
        {
            new Vector2Int(0, 2),
            new Vector2Int(1, 2),
            new Vector2Int(2, 2),
            new Vector2Int(2, 1),
            new Vector2Int(2, 0)
        },

        // Large Corner 4
        new Vector2Int[]
        {
            new Vector2Int(2, 0),
            new Vector2Int(2, 1),
            new Vector2Int(2, 2),
            new Vector2Int(1, 0),
            new Vector2Int(0, 0)
        },

        // T Up
        new Vector2Int[]
        {
            new Vector2Int(0, 0),
            new Vector2Int(1, 0),
            new Vector2Int(2, 0),
            new Vector2Int(1, 1)
        },

        // T Right
        new Vector2Int[]
        {
            new Vector2Int(0, 0),
            new Vector2Int(0, 1),
            new Vector2Int(0, 2),
            new Vector2Int(1, 1)
        },

        // T Down
        new Vector2Int[]
        {
            new Vector2Int(0, 1),
            new Vector2Int(1, 1),
            new Vector2Int(2, 1),
            new Vector2Int(1, 0)
        },

        // T Left
        new Vector2Int[]
        {
            new Vector2Int(1, 0),
            new Vector2Int(1, 1),
            new Vector2Int(1, 2),
            new Vector2Int(0, 1)
        },

        // S Horizontal
        new Vector2Int[]
        {
            new Vector2Int(1, 0),
            new Vector2Int(2, 0),
            new Vector2Int(0, 1),
            new Vector2Int(1, 1)
        },

        // Z Horizontal
        new Vector2Int[]
        {
            new Vector2Int(0, 0),
            new Vector2Int(1, 0),
            new Vector2Int(1, 1),
            new Vector2Int(2, 1)
        },

        // S Vertical
        new Vector2Int[]
        {
            new Vector2Int(0, 0),
            new Vector2Int(0, 1),
            new Vector2Int(1, 1),
            new Vector2Int(1, 2)
        },

        // Z Vertical
        new Vector2Int[]
        {
            new Vector2Int(0, 1),
            new Vector2Int(0, 2),
            new Vector2Int(1, 0),
            new Vector2Int(1, 1)
        }
    };

    private void Start()
    {
        SpawnInitialPieces();
    }

    private void SpawnInitialPieces()
    {
        if (piecePrefab == null)
            return;
        
        if (spawnPoints == null || spawnPoints.Length < 3)
            return;

        for (int i = 0; i < 3; i++)
        {
            SpawnPiece(i);
        }
    }

    public void RegisterPlacedPiece()
    {
        piecesPlacedThisSet++;

        if (piecesPlacedThisSet >= 3)
        {
            piecesPlacedThisSet = 0;

            SpawnInitialPieces();
        }
    }

    private void SpawnPiece(int slotIndex)
    {
        int randomIndex = Random.Range(0, shapes.Length);

        GameObject newPiece = Instantiate(piecePrefab, spawnPoints[slotIndex].position, Quaternion.identity);

        BlockPiece blockPiece = newPiece.GetComponent<BlockPiece>();

        if (blockPiece == null)
        {
            Destroy(newPiece);
            return;
        }

        PieceDrag pieceDrag = newPiece.GetComponent<PieceDrag>();

        if (pieceDrag == null)
        {
            Destroy(newPiece);
            return;
        }

        pieceDrag.SetPieceSpawner(this);

        blockPiece.Initialize(shapes[randomIndex]);
    }
}
