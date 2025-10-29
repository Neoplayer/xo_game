using System;
using System.Collections.Generic;
using XOGame.Models;

namespace XOGame.Contracts
{
    /// <summary>
    /// Contract for game service operations
    /// </summary>
    public interface IGameService
    {
        /// <summary>
        /// Starts a new game with two players
        /// </summary>
        /// <param name="player1Name">Name of first player</param>
        /// <param name="player2Name">Name of second player</param>
        /// <returns>GameState representing the new game</returns>
        GameState StartGame(string player1Name, string player2Name);

        /// <summary>
        /// Makes a move for the current player
        /// </summary>
        /// <param name="row">Row coordinate (0-2)</param>
        /// <param name="col">Column coordinate (0-2)</param>
        /// <returns>Result of the move attempt</returns>
        MoveResult MakeMove(int row, int col);

        /// <summary>
        /// Gets the current game state
        /// </summary>
        /// <returns>Current GameState</returns>
        GameState GetGameState();

        /// <summary>
        /// Gets the current game board
        /// </summary>
        /// <returns>Current GameBoard</returns>
        GameBoard GetBoard();

        /// <summary>
        /// Gets the current active player
        /// </summary>
        /// <returns>Current Player</returns>
        Player GetCurrentPlayer();

        /// <summary>
        /// Checks if the game is over
        /// </summary>
        /// <returns>True if game is won or drawn</returns>
        bool IsGameOver();

        /// <summary>
        /// Gets the winner if the game is won
        /// </summary>
        /// <returns>Winner Player or null if no winner</returns>
        Player? GetWinner();

        /// <summary>
        /// Resets the game to initial state
        /// </summary>
        void ResetGame();
    }
}
