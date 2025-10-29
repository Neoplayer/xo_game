using System;
using System.Collections.Generic;

namespace XOGame.Contracts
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
    }

    /// <summary>
    /// Represents the result of move validation
    /// </summary>
    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
    }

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
    }

    /// <summary>
    /// Represents a game player
    /// </summary>
    public class Player
    {
        public char Symbol { get; }
        public string Name { get; }
        public bool IsActive { get; set; }

        public Player(char symbol, string name)
        {
            Symbol = symbol;
            Name = name;
            IsActive = false;
        }
    }

    /// <summary>
    /// Represents a game move
    /// </summary>
    public struct Move
    {
        public int Row { get; }
        public int Column { get; }
        public char Symbol { get; }
        public DateTime Timestamp { get; }

        public Move(int row, int col, char symbol)
        {
            Row = row;
            Column = col;
            Symbol = symbol;
            Timestamp = DateTime.Now;
        }
    }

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

        public bool IsGameOver() => Status == GameStatus.Won || Status == GameStatus.Draw;
        public TimeSpan GetDuration() => (EndTime ?? DateTime.Now) - StartTime;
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
