using XOGame.Contracts;
using XOGame.Models;

namespace XOGame.Services
{
    /// <summary>
    /// Service for detecting win conditions in the game
    /// </summary>
    public class WinDetectionService : IWinDetectionService
    {
        public bool CheckForWin(GameBoard board, char symbol)
        {
            // Check rows
            for (int i = 0; i < 3; i++)
            {
                if (board.GetSymbol(i, 0) == symbol &&
                    board.GetSymbol(i, 1) == symbol &&
                    board.GetSymbol(i, 2) == symbol)
                {
                    return true;
                }
            }

            // Check columns
            for (int j = 0; j < 3; j++)
            {
                if (board.GetSymbol(0, j) == symbol &&
                    board.GetSymbol(1, j) == symbol &&
                    board.GetSymbol(2, j) == symbol)
                {
                    return true;
                }
            }

            // Check diagonals
            if (board.GetSymbol(0, 0) == symbol &&
                board.GetSymbol(1, 1) == symbol &&
                board.GetSymbol(2, 2) == symbol)
            {
                return true;
            }

            if (board.GetSymbol(0, 2) == symbol &&
                board.GetSymbol(1, 1) == symbol &&
                board.GetSymbol(2, 0) == symbol)
            {
                return true;
            }

            return false;
        }

        public (int, int, int, int, int, int)? GetWinningPattern(GameBoard board, char symbol)
        {
            // Check rows
            for (int i = 0; i < 3; i++)
            {
                if (board.GetSymbol(i, 0) == symbol &&
                    board.GetSymbol(i, 1) == symbol &&
                    board.GetSymbol(i, 2) == symbol)
                {
                    return (i, 0, i, 1, i, 2); // Row win
                }
            }

            // Check columns
            for (int j = 0; j < 3; j++)
            {
                if (board.GetSymbol(0, j) == symbol &&
                    board.GetSymbol(1, j) == symbol &&
                    board.GetSymbol(2, j) == symbol)
                {
                    return (0, j, 1, j, 2, j); // Column win
                }
            }

            // Check diagonals
            if (board.GetSymbol(0, 0) == symbol &&
                board.GetSymbol(1, 1) == symbol &&
                board.GetSymbol(2, 2) == symbol)
            {
                return (0, 0, 1, 1, 2, 2); // Main diagonal
            }

            if (board.GetSymbol(0, 2) == symbol &&
                board.GetSymbol(1, 1) == symbol &&
                board.GetSymbol(2, 0) == symbol)
            {
                return (0, 2, 1, 1, 2, 0); // Anti-diagonal
            }

            return null;
        }
    }
}


