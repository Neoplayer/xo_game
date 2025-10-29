using System;
using XOGame.Models;

namespace XOGame.Contracts
{
    /// <summary>
    /// Contract for move validation operations
    /// </summary>
    public interface IValidationService
    {
        /// <summary>
        /// Validates if a move is legal
        /// </summary>
        /// <param name="row">Row coordinate</param>
        /// <param name="col">Column coordinate</param>
        /// <param name="board">Current game board</param>
        /// <returns>Validation result with success status and error message</returns>
        ValidationResult ValidateMove(int row, int col, GameBoard board);

        /// <summary>
        /// Validates if coordinates are within valid range
        /// </summary>
        /// <param name="row">Row coordinate</param>
        /// <param name="col">Column coordinate</param>
        /// <returns>True if coordinates are valid</returns>
        bool IsValidCoordinate(int row, int col);

        /// <summary>
        /// Validates if a position on the board is empty
        /// </summary>
        /// <param name="row">Row coordinate</param>
        /// <param name="col">Column coordinate</param>
        /// <param name="board">Current game board</param>
        /// <returns>True if position is empty</returns>
        bool IsPositionEmpty(int row, int col, GameBoard board);

        /// <summary>
        /// Validates if the game is in a valid state for making moves
        /// </summary>
        /// <param name="gameState">Current game state</param>
        /// <returns>True if game is in playing state</returns>
        bool IsGameInPlayingState(GameState gameState);
    }
}
