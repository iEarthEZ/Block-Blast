using UnityEngine;

public class PieceSpawner : MonoBehaviour
{
    [Header("Piece Settings")]
    [SerializeField] private GameObject piecePrefab;
    [SerializeField] private Transform[] spawnPoints;

    [SerializeField] private float trayPieceScale = 0.4f;
    [SerializeField] private float pieceCellSpacing = 2.25f;
    private int piecesPlacedThisSet = 0;
    private GridManager gridManager;
    private GameObject[] currentPieces = new GameObject[3];
    private bool gameOverLogged = false;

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

    private void Awake()
    {
        gridManager = FindObjectOfType<GridManager>();

        if (gridManager == null)
        {
            Debug.LogError("GridManager not found!", this);
        }
    }

    private void Start()
    {
        SpawnInitialPieces();
    }

    private void SpawnInitialPieces()
    {
        if (piecePrefab == null)
        {
            Debug.LogError("Piece Prefab is not assigned!", this);
            return;
        }

        if (spawnPoints == null || spawnPoints.Length < 3)
        {
            Debug.LogError("Three spawn points are required!", this);
            return;
        }

        if (gridManager == null)
        {
            Debug.LogError("GridManager is missing!", this);
            return;
        }

        bool[,] currentBoard = gridManager.GetBoardStateCopy();

        if (currentBoard == null)
            return;

        Vector2Int[][] selectedHand = null;
        const int maxAttempts = 100;

        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            Vector2Int[][] candidateHand = new Vector2Int[3][];

            for (int i = 0; i < 3; i++)
            {
                int randomIndex = Random.Range(0, shapes.Length);
                candidateHand[i] = shapes[randomIndex];
            }

            if (HandSolver.CanCompleteHand(currentBoard, candidateHand))
            {
                selectedHand = candidateHand;
                break;
            }
        }

        // Three single blocks are the safest fallback hand.
        if (selectedHand == null)
        {
            Vector2Int[][] fallbackHand =
            {
                shapes[0],
                shapes[0],
                shapes[0]
            };

            if (HandSolver.CanCompleteHand(currentBoard, fallbackHand))
            {
                selectedHand = fallbackHand;
            }
        }

        if (selectedHand == null)
        {
            gameOverLogged = true;
            Debug.Log("GAME OVER! No complete three-piece hand can fit on the board.");
            return;
        }

        piecesPlacedThisSet = 0;
        currentPieces = new GameObject[3];
        gameOverLogged = false;

        for (int i = 0; i < 3; i++)
        {
            SpawnPiece(i, selectedHand[i]);
        }
    }

    public void RegisterPlacedPiece(GameObject placedPiece)
    {
        if (placedPiece == null || currentPieces == null)
            return;

        int placedIndex = -1;

        for (int i = 0; i < currentPieces.Length; i++)
        {
            if (currentPieces[i] == placedPiece)
            {
                placedIndex = i;
                break;
            }
        }

        if (placedIndex == -1)
            return;

        currentPieces[placedIndex] = null;
        piecesPlacedThisSet++;

        if (piecesPlacedThisSet >= 3)
        {
            SpawnInitialPieces();
            return;
        }

        CheckGameOver();
    }


    private void CheckGameOver()
    {
        if (gameOverLogged || gridManager == null)
            return;

        bool[,] board = gridManager.GetBoardStateCopy();

        if (board == null)
            return;

        foreach (GameObject piece in currentPieces)
        {
            if (piece == null)
                continue;

            BlockPiece blockPiece = piece.GetComponent<BlockPiece>();

            if (blockPiece == null)
                continue;

            if (HandSolver.CanPlaceAnywhere(board, blockPiece.GetShape()))
            {
                return;
            }
        }

        LogGameOver();
        return;
    }


    private void LogGameOver()
    {
        if (gameOverLogged)
            return;

        gameOverLogged = true;

        if (GameManager.Instance != null)
        {
            int score = ScoreManager.Instance != null ? ScoreManager.Instance.CurrentScore : 0;
            int highScore = ScoreManager.Instance != null ? ScoreManager.Instance.HighScore : 0;

            GameManager.Instance.ShowGameOver(score, highScore);
        }
    }


    private void SpawnPiece(int slotIndex, Vector2Int[] selectedShape)
    {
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
        blockPiece.Initialize(selectedShape);
        newPiece.transform.localScale = Vector2.one * trayPieceScale;

        int minX = selectedShape[0].x;
        int maxX = selectedShape[0].x;
        int minY = selectedShape[0].y;
        int maxY = selectedShape[0].y;

        foreach (Vector2Int cell in selectedShape)
        {
            minX = Mathf.Min(minX, cell.x);
            maxX = Mathf.Max(maxX, cell.x);

            minY = Mathf.Min(minY, cell.y);
            maxY = Mathf.Max(maxY, cell.y);
        }

        Vector3 centerOffset = new Vector3((minX + maxX) * pieceCellSpacing / 2f, (minY + maxY) * pieceCellSpacing / 2f, 0);

        newPiece.transform.position = spawnPoints[slotIndex].position - centerOffset * trayPieceScale;

        currentPieces[slotIndex] = newPiece;
    }
}
