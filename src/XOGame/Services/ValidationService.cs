using System;
using XOGame.Contracts;
using XOGame.Models;

namespace XOGame.Services
{
    /// <summary>
    /// Service for validating game moves and input
    /// </summary>
    public class ValidationService : IValidationService
    {
        public ValidationResult ValidateMove(int row, int col, GameBoard board)
        {
            // Check if coordinates are valid
            if (!IsValidCoordinate(row, col))
            {
                return new ValidationResult(false, "Invalid coordinates. Please use 0-2 for row and column.");
            }

            // Check if position is empty
            if (!IsPositionEmpty(row, col, board))
            {
                return new ValidationResult(false, "Position is already occupied. Please choose an empty position.");
            }

            return new ValidationResult(true);
        }

        public bool IsValidCoordinate(int row, int col)
        {
            return row >= 0 && row < 3 && col >= 0 && col < 3;
        }

        public bool IsPositionEmpty(int row, int col, GameBoard board)
        {
            if (!IsValidCoordinate(row, col))
            {
                return false;
            }

            return board.IsEmpty(row, col);
        }

        public bool IsGameInPlayingState(GameState gameState)
        {
            return gameState.Status == GameStatus.Playing;
        }
    }
}
