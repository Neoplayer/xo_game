using System;
using XOGame.Models;

namespace XOGame.Contracts
{
    /// <summary>
    /// Contract for console display operations
    /// </summary>
    public interface IDisplayService
    {
        /// <summary>
        /// Displays the current game board
        /// </summary>
        /// <param name="board">Game board to display</param>
        void DisplayBoard(GameBoard board);

        /// <summary>
        /// Displays the current player's turn
        /// </summary>
        /// <param name="player">Current active player</param>
        void DisplayCurrentPlayer(Player player);

        /// <summary>
        /// Displays a welcome message
        /// </summary>
        void DisplayWelcome();

        /// <summary>
        /// Displays game instructions
        /// </summary>
        void DisplayInstructions();

        /// <summary>
        /// Displays a move prompt for the current player
        /// </summary>
        /// <param name="player">Current active player</param>
        void DisplayMovePrompt(Player player);

        /// <summary>
        /// Displays an error message
        /// </summary>
        /// <param name="message">Error message to display</param>
        void DisplayError(string message);

        /// <summary>
        /// Displays a success message
        /// </summary>
        /// <param name="message">Success message to display</param>
        void DisplaySuccess(string message);

        /// <summary>
        /// Displays the game result
        /// </summary>
        /// <param name="winner">Winner player or null for draw</param>
        /// <param name="isDraw">True if game ended in draw</param>
        void DisplayGameResult(Player? winner, bool isDraw);

        /// <summary>
        /// Displays a prompt to play again
        /// </summary>
        void DisplayPlayAgainPrompt();

        /// <summary>
        /// Displays a goodbye message
        /// </summary>
        void DisplayGoodbye();
    }
}
