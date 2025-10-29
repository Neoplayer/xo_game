using XOGame.Models;

namespace XOGame.Contracts
{
    /// <summary>
    /// Contract for win detection operations
    /// </summary>
    public interface IWinDetectionService
    {
        /// <summary>
        /// Checks if a player has won the game
        /// </summary>
        /// <param name="board">The game board to check</param>
        /// <param name="symbol">The player symbol to check for</param>
        /// <returns>True if the player has won</returns>
        bool CheckForWin(GameBoard board, char symbol);

        /// <summary>
        /// Gets the winning pattern if a player has won
        /// </summary>
        /// <param name="board">The game board to check</param>
        /// <param name="symbol">The player symbol to check for</param>
        /// <returns>Winning pattern coordinates or null if no win</returns>
        (int, int, int, int, int, int)? GetWinningPattern(GameBoard board, char symbol);
    }
}


