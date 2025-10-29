using System;

namespace XOGame.Models
{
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

        /// <summary>
        /// Checks if the move coordinates are valid
        /// </summary>
        /// <returns>True if coordinates are within range</returns>
        public bool IsValid()
        {
            return Row >= 0 && Row < 3 && Column >= 0 && Column < 3;
        }

        /// <summary>
        /// Returns a string representation of the move
        /// </summary>
        /// <returns>Formatted move string</returns>
        public override string ToString()
        {
            return $"{Row}:{Column}";
        }
    }
}
