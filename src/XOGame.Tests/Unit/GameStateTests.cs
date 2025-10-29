using System;
using System.Linq;
using XOGame.Models;
using Xunit;

namespace XOGame.Tests.Unit
{
    public class GameStateTests
    {
        [Fact]
        public void GameState_Constructor_ShouldInitializeCorrectly()
        {
            // Arrange & Act
            var gameState = new GameState();

            // Assert
            Assert.Equal(GameStatus.NotStarted, gameState.Status);
            Assert.Null(gameState.CurrentPlayer);
            Assert.Null(gameState.Winner);
            Assert.Empty(gameState.Moves);
            Assert.True(gameState.StartTime <= DateTime.Now);
            Assert.Null(gameState.EndTime);
        }

        [Fact]
        public void GameState_StartGame_ShouldSetPlayingStatus()
        {
            // Arrange
            var gameState = new GameState();
            var player1 = new Player('X', "Player1");
            gameState.CurrentPlayer = player1;

            // Act
            gameState.StartGame();

            // Assert
            Assert.Equal(GameStatus.Playing, gameState.Status);
            Assert.True(gameState.StartTime <= DateTime.Now);
            Assert.Null(gameState.EndTime);
            Assert.Empty(gameState.Moves);
        }

        [Fact]
        public void GameState_EndGame_ShouldSetFinalStatus()
        {
            // Arrange
            var gameState = new GameState();
            var winner = new Player('X', "Player1");

            // Act
            gameState.EndGame(GameStatus.Won, winner);

            // Assert
            Assert.Equal(GameStatus.Won, gameState.Status);
            Assert.Equal(winner, gameState.Winner);
            Assert.True(gameState.EndTime.HasValue);
        }

        [Fact]
        public void GameState_AddMove_ShouldAddToMovesList()
        {
            // Arrange
            var gameState = new GameState();
            var move = new Move(0, 0, 'X');

            // Act
            gameState.AddMove(move);

            // Assert
            Assert.Single(gameState.Moves);
            Assert.Equal(move, gameState.Moves.First());
        }

        [Fact]
        public void GameState_IsGameOver_PlayingStatus_ShouldReturnFalse()
        {
            // Arrange
            var gameState = new GameState();
            gameState.Status = GameStatus.Playing;

            // Act & Assert
            Assert.False(gameState.IsGameOver());
        }

        [Theory]
        [InlineData(GameStatus.Won)]
        [InlineData(GameStatus.Draw)]
        public void GameState_IsGameOver_EndedStatus_ShouldReturnTrue(GameStatus status)
        {
            // Arrange
            var gameState = new GameState();
            gameState.Status = status;

            // Act & Assert
            Assert.True(gameState.IsGameOver());
        }

        [Fact]
        public void GameState_GetDuration_ShouldReturnCorrectDuration()
        {
            // Arrange
            var gameState = new GameState();
            var startTime = DateTime.Now.AddMinutes(-5);
            gameState.StartTime = startTime;
            gameState.EndTime = DateTime.Now;

            // Act
            var duration = gameState.GetDuration();

            // Assert
            Assert.True(duration.TotalMinutes >= 4.9 && duration.TotalMinutes <= 5.1);
        }
    }
}
