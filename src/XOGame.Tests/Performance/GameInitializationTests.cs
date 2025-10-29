using System;
using System.Diagnostics;
using XOGame.Models;
using Xunit;

namespace XOGame.Tests.Performance
{
    public class GameInitializationTests
    {
        [Fact]
        public void GameBoard_Initialization_Performance_ShouldBeUnder1ms()
        {
            // Arrange
            var stopwatch = new Stopwatch();

            // Act
            stopwatch.Start();
            var board = new GameBoard();
            stopwatch.Stop();

            // Assert
            Assert.True(stopwatch.ElapsedMilliseconds < 1,
                $"GameBoard initialization took {stopwatch.ElapsedMilliseconds}ms, expected <1ms");
        }

        [Fact]
        public void Player_Creation_Performance_ShouldBeUnder1ms()
        {
            // Arrange
            var stopwatch = new Stopwatch();

            // Act
            stopwatch.Start();
            var player = new Player('X', "Player1");
            stopwatch.Stop();

            // Assert
            Assert.True(stopwatch.ElapsedMilliseconds < 1,
                $"Player creation took {stopwatch.ElapsedMilliseconds}ms, expected <1ms");
        }

        [Fact]
        public void GameState_Initialization_Performance_ShouldBeUnder1ms()
        {
            // Arrange
            var stopwatch = new Stopwatch();

            // Act
            stopwatch.Start();
            var gameState = new GameState();
            stopwatch.Stop();

            // Assert
            Assert.True(stopwatch.ElapsedMilliseconds < 1,
                $"GameState initialization took {stopwatch.ElapsedMilliseconds}ms, expected <1ms");
        }
    }
}
