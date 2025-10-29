using System;

namespace XOGame.Models
{
    /// <summary>
    /// Represents the result of a move attempt
    /// </summary>
    public class MoveResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool IsGameOver { get; set; }
        public Player? Winner { get; set; }

        public MoveResult()
        {
            Success = false;
            Message = string.Empty;
            IsGameOver = false;
            Winner = null;
        }

        public MoveResult(bool success, string message, bool isGameOver = false, Player? winner = null)
        {
            Success = success;
            Message = message;
            IsGameOver = isGameOver;
            Winner = winner;
        }
    }
}
