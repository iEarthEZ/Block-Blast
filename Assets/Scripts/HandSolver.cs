using UnityEngine;

public static class HandSolver
{
    public static bool CanCompleteHand(bool[,] startingBoard, Vector2Int[][] hand)
    {
        if (startingBoard == null || hand == null || hand.Length == 0)
            return false;

        for (int i = 0; i < hand.Length; i++)
        {
            if (hand[i] == null || hand[i].Length == 0)
                return false;
        }

        bool[,] boardCopy = CloneBoard(startingBoard);
        bool[] usedPieces = new bool[hand.Length];

        return Search(boardCopy, hand, usedPieces, 0);
    }

    public static bool CanPlaceAnywhere(bool[,] board, Vector2Int[] shape)
    {
        if (board == null || shape == null || shape.Length == 0)
            return false;

        int columns = board.GetLength(0);
        int rows = board.GetLength(1);

        for (int x = 0; x < columns; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                if (CanPlace(board, shape, x, y))
                    return true;
            }
        }

        return false;
    }

    private static bool Search(
        bool[,] board,
        Vector2Int[][] hand,
        bool[] usedPieces,
        int piecesPlaced)
    {
        if (piecesPlaced == hand.Length)
            return true;

        int columns = board.GetLength(0);
        int rows = board.GetLength(1);

        for (int pieceIndex = 0; pieceIndex < hand.Length; pieceIndex++)
        {
            if (usedPieces[pieceIndex])
                continue;

            Vector2Int[] shape = hand[pieceIndex];

            for (int x = 0; x < columns; x++)
            {
                for (int y = 0; y < rows; y++)
                {
                    if (!CanPlace(board, shape, x, y))
                        continue;

                    bool[,] nextBoard = CloneBoard(board);
                    PlacePiece(nextBoard, shape, x, y);
                    ClearCompletedLines(nextBoard);

                    usedPieces[pieceIndex] = true;

                    bool canFinish = Search(
                        nextBoard,
                        hand,
                        usedPieces,
                        piecesPlaced + 1
                    );

                    usedPieces[pieceIndex] = false;

                    if (canFinish)
                        return true;
                }
            }
        }

        return false;
    }

    private static bool CanPlace(
        bool[,] board,
        Vector2Int[] shape,
        int startX,
        int startY)
    {
        int columns = board.GetLength(0);
        int rows = board.GetLength(1);

        foreach (Vector2Int cell in shape)
        {
            int x = startX + cell.x;
            int y = startY + cell.y;

            if (x < 0 || x >= columns || y < 0 || y >= rows)
                return false;

            if (board[x, y])
                return false;
        }

        return true;
    }

    private static void PlacePiece(
        bool[,] board,
        Vector2Int[] shape,
        int startX,
        int startY)
    {
        foreach (Vector2Int cell in shape)
        {
            int x = startX + cell.x;
            int y = startY + cell.y;
            board[x, y] = true;
        }
    }

    private static void ClearCompletedLines(bool[,] board)
    {
        int columns = board.GetLength(0);
        int rows = board.GetLength(1);
        bool[] fullRows = new bool[rows];
        bool[] fullColumns = new bool[columns];

        for (int y = 0; y < rows; y++)
        {
            bool complete = true;

            for (int x = 0; x < columns; x++)
            {
                if (!board[x, y])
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
                if (!board[x, y])
                {
                    complete = false;
                    break;
                }
            }

            fullColumns[x] = complete;
        }

        for (int x = 0; x < columns; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                if (fullRows[y] || fullColumns[x])
                {
                    board[x, y] = false;
                }
            }
        }
    }

    private static bool[,] CloneBoard(bool[,] original)
    {
        int columns = original.GetLength(0);
        int rows = original.GetLength(1);
        bool[,] copy = new bool[columns, rows];

        for (int x = 0; x < columns; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                copy[x, y] = original[x, y];
            }
        }

        return copy;
    }
}
