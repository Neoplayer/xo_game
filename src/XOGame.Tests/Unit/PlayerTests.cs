using System;
using XOGame.Models;
using Xunit;

namespace XOGame.Tests.Unit
{
    public class PlayerTests
    {
        [Fact]
        public void Player_Constructor_ShouldInitializeCorrectly()
        {
            // Arrange & Act
            var player = new Player('X', "Player1");

            // Assert
            Assert.Equal('X', player.Symbol);
            Assert.Equal("Player1", player.Name);
            Assert.False(player.IsActive);
        }

        [Fact]
        public void Player_SetActive_ShouldUpdateActiveStatus()
        {
            // Arrange
            var player = new Player('O', "Player2");

            // Act
            player.SetActive(true);

            // Assert
            Assert.True(player.IsActive);

            // Act
            player.SetActive(false);

            // Assert
            Assert.False(player.IsActive);
        }
    }
}
