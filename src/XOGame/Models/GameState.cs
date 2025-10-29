using System;
using System.Collections.Generic;

namespace XOGame.Models
{
    /// <summary>
    /// Represents the current game state
    /// </summary>
    public class GameState
    {
        public GameStatus Status { get; set; }
        public Player CurrentPlayer { get; set; }
        public Player? Winner { get; set; }
        public List<Move> Moves { get; set; } = new List<Move>();
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }

        public GameState()
        {
            Status = GameStatus.NotStarted;
            CurrentPlayer = null!;
            Winner = null;
            Moves = new List<Move>();
            StartTime = DateTime.Now;
            EndTime = null;
        }

        /// <summary>
        /// Starts a new game
        /// </summary>
        public void StartGame()
        {
            Status = GameStatus.Playing;
            StartTime = DateTime.Now;
            EndTime = null;
            Moves.Clear();
            Winner = null;
        }

        /// <summary>
        /// Ends the game with a result
        /// </summary>
        /// <param name="status">Final game status</param>
        /// <param name="winner">Winner if game is won</param>
        public void EndGame(GameStatus status, Player? winner)
        {
            Status = status;
            Winner = winner;
            EndTime = DateTime.Now;
        }

        /// <summary>
        /// Switches the current player
        /// </summary>
        public void SwitchPlayer()
        {
            if (CurrentPlayer != null)
            {
                CurrentPlayer.SetActive(false);
            }
        }

        /// <summary>
        /// Adds a move to the game history
        /// </summary>
        /// <param name="move">Move to add</param>
        public void AddMove(Move move)
        {
            Moves.Add(move);
        }

        /// <summary>
        /// Checks if the game is over
        /// </summary>
        /// <returns>True if game is won or drawn</returns>
        public bool IsGameOver()
        {
            return Status == GameStatus.Won || Status == GameStatus.Draw;
        }

        /// <summary>
        /// Gets the duration of the game
        /// </summary>
        /// <returns>Time span of the game</returns>
        public TimeSpan GetDuration()
        {
            return (EndTime ?? DateTime.Now) - StartTime;
        }
    }

    /// <summary>
    /// Represents the status of the game
    /// </summary>
    public enum GameStatus
    {
        NotStarted,
        Playing,
        Won,
        Draw
    }
}
