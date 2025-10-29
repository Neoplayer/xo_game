using System;

namespace XOGame.Models
{
    /// <summary>
    /// Represents the game board
    /// </summary>
    public class GameBoard
    {
        public char[,] Board { get; set; } = new char[3, 3];
        public int Size => 3;

        public GameBoard()
        {
            // Initialize with empty spaces
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Board[i, j] = ' ';
                }
            }
        }

        /// <summary>
        /// Checks if a position is empty
        /// </summary>
        /// <param name="row">Row coordinate (0-2)</param>
        /// <param name="col">Column coordinate (0-2)</param>
        /// <returns>True if position is empty</returns>
        public bool IsEmpty(int row, int col)
        {
            return Board[row, col] == ' ';
        }

        /// <summary>
        /// Places a move on the board
        /// </summary>
        /// <param name="row">Row coordinate (0-2)</param>
        /// <param name="col">Column coordinate (0-2)</param>
        /// <param name="symbol">Player symbol ('X' or 'O')</param>
        public void PlaceMove(int row, int col, char symbol)
        {
            Board[row, col] = symbol;
        }

        /// <summary>
        /// Gets the symbol at a position
        /// </summary>
        /// <param name="row">Row coordinate (0-2)</param>
        /// <param name="col">Column coordinate (0-2)</param>
        /// <returns>Symbol at position</returns>
        public char GetSymbol(int row, int col)
        {
            return Board[row, col];
        }

        /// <summary>
        /// Checks if the board is full
        /// </summary>
        /// <returns>True if all positions are occupied</returns>
        public bool IsFull()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (Board[i, j] == ' ')
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// Clears the board
        /// </summary>
        public void Clear()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Board[i, j] = ' ';
                }
            }
        }
    }
}
