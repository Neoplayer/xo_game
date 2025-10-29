using System;

namespace XOGame.Models
{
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

        /// <summary>
        /// Sets the active status of the player
        /// </summary>
        /// <param name="isActive">Whether the player is active</param>
        public void SetActive(bool isActive)
        {
            IsActive = isActive;
        }
    }
}
