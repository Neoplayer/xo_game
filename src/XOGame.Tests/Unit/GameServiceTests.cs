using System;
using XOGame.Contracts;
using XOGame.Models;
using XOGame.Services;
using Xunit;

namespace XOGame.Tests.Unit
{
    public class GameServiceTests
    {
        [Fact]
        public void GameService_StartGame_ShouldInitializeCorrectly()
        {
            // Arrange
            var validationService = new ValidationService();
            var winDetectionService = new WinDetectionService();
            var gameService = new GameService(validationService, winDetectionService);

            // Act
            var gameState = gameService.StartGame("Player1", "Player2");

            // Assert
            Assert.NotNull(gameState);
            Assert.Equal("Player1", gameState.CurrentPlayer.Name);
            Assert.Equal('X', gameState.CurrentPlayer.Symbol);
            Assert.True(gameState.CurrentPlayer.IsActive);
        }

        [Fact]
        public void GameService_MakeMove_ValidMove_ShouldSucceed()
        {
            // Arrange
            var validationService = new ValidationService();
            var winDetectionService = new WinDetectionService();
            var gameService = new GameService(validationService, winDetectionService);
            gameService.StartGame("Player1", "Player2");

            // Act
            var result = gameService.MakeMove(0, 0);

            // Assert
            Assert.True(result.Success);
            Assert.Equal("Move placed successfully", result.Message);
            Assert.False(result.IsGameOver);
        }

        [Fact]
        public void GameService_MakeMove_InvalidMove_ShouldFail()
        {
            // Arrange
            var validationService = new ValidationService();
            var winDetectionService = new WinDetectionService();
            var gameService = new GameService(validationService, winDetectionService);
            gameService.StartGame("Player1", "Player2");
            gameService.MakeMove(0, 0); // First move

            // Act - Try to place on same position
            var result = gameService.MakeMove(0, 0);

            // Assert
            Assert.False(result.Success);
            Assert.Contains("Position is already occupied", result.Message);
        }

        [Fact]
        public void GameService_MakeMove_WinningMove_ShouldDetectWin()
        {
            // Arrange
            var validationService = new ValidationService();
            var winDetectionService = new WinDetectionService();
            var gameService = new GameService(validationService, winDetectionService);
            gameService.StartGame("Player1", "Player2");

            // Set up winning scenario
            gameService.MakeMove(0, 0); // X
            gameService.MakeMove(1, 0); // O
            gameService.MakeMove(0, 1); // X
            gameService.MakeMove(1, 1); // O

            // Act - Winning move
            var result = gameService.MakeMove(0, 2);

            // Assert
            Assert.True(result.Success);
            Assert.True(result.IsGameOver);
            Assert.NotNull(result.Winner);
            Assert.Equal('X', result.Winner.Symbol);
        }

        [Fact]
        public void GameService_GetCurrentPlayer_ShouldReturnActivePlayer()
        {
            // Arrange
            var validationService = new ValidationService();
            var winDetectionService = new WinDetectionService();
            var gameService = new GameService(validationService, winDetectionService);
            gameService.StartGame("Player1", "Player2");

            // Act
            var currentPlayer = gameService.GetCurrentPlayer();

            // Assert
            Assert.NotNull(currentPlayer);
            Assert.Equal("Player1", currentPlayer.Name);
            Assert.Equal('X', currentPlayer.Symbol);
            Assert.True(currentPlayer.IsActive);
        }

        [Fact]
        public void GameService_IsGameOver_NewGame_ShouldReturnFalse()
        {
            // Arrange
            var validationService = new ValidationService();
            var winDetectionService = new WinDetectionService();
            var gameService = new GameService(validationService, winDetectionService);
            gameService.StartGame("Player1", "Player2");

            // Act
            var isOver = gameService.IsGameOver();

            // Assert
            Assert.False(isOver);
        }

        [Fact]
        public void GameService_ResetGame_ShouldClearBoard()
        {
            // Arrange
            var validationService = new ValidationService();
            var winDetectionService = new WinDetectionService();
            var gameService = new GameService(validationService, winDetectionService);
            gameService.StartGame("Player1", "Player2");
            gameService.MakeMove(0, 0);

            // Act
            gameService.ResetGame();

            // Assert
            var board = gameService.GetBoard();
            Assert.True(board.IsEmpty(0, 0));
            Assert.Equal(GameStatus.NotStarted, gameService.GetGameState().Status);
        }
    }
}
