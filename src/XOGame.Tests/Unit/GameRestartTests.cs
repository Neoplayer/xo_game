using System;
using XOGame.Models;
using XOGame.Services;
using Xunit;

namespace XOGame.Tests.Unit
{
    public class GameRestartTests
    {
        [Fact]
        public void GameService_ResetGame_ShouldClearBoard()
        {
            // Arrange
            var validationService = new ValidationService();
            var winDetectionService = new WinDetectionService();
            var gameService = new GameService(validationService, winDetectionService);
            gameService.StartGame("Player1", "Player2");
            gameService.MakeMove(0, 0);
            gameService.MakeMove(1, 1);

            // Act
            gameService.ResetGame();

            // Assert
            var board = gameService.GetBoard();
            Assert.True(board.IsEmpty(0, 0));
            Assert.True(board.IsEmpty(1, 1));
            Assert.Equal(GameStatus.NotStarted, gameService.GetGameState().Status);
        }

        [Fact]
        public void GameService_ResetGame_ShouldAllowNewGame()
        {
            // Arrange
            var validationService = new ValidationService();
            var winDetectionService = new WinDetectionService();
            var gameService = new GameService(validationService, winDetectionService);
            gameService.StartGame("Player1", "Player2");
            gameService.MakeMove(0, 0);
            gameService.ResetGame();

            // Act
            var newGameState = gameService.StartGame("Player3", "Player4");

            // Assert
            Assert.Equal("Player3", newGameState.CurrentPlayer.Name);
            Assert.Equal('X', newGameState.CurrentPlayer.Symbol);
            Assert.True(newGameState.CurrentPlayer.IsActive);
        }

        [Fact]
        public void GameService_ResetGame_ShouldClearMoveHistory()
        {
            // Arrange
            var validationService = new ValidationService();
            var winDetectionService = new WinDetectionService();
            var gameService = new GameService(validationService, winDetectionService);
            gameService.StartGame("Player1", "Player2");
            gameService.MakeMove(0, 0);
            gameService.MakeMove(1, 1);
            var originalMoves = gameService.GetGameState().Moves.Count;

            // Act
            gameService.ResetGame();

            // Assert
            Assert.True(originalMoves > 0);
            Assert.Empty(gameService.GetGameState().Moves);
        }

        [Fact]
        public void GameService_ResetGame_ShouldResetGameState()
        {
            // Arrange
            var validationService = new ValidationService();
            var winDetectionService = new WinDetectionService();
            var gameService = new GameService(validationService, winDetectionService);
            gameService.StartGame("Player1", "Player2");
            gameService.MakeMove(0, 0);
            gameService.MakeMove(1, 1);
            gameService.MakeMove(2, 2); // This should create a win

            // Act
            gameService.ResetGame();

            // Assert
            var gameState = gameService.GetGameState();
            Assert.Equal(GameStatus.NotStarted, gameState.Status);
            Assert.Null(gameState.Winner);
            Assert.Null(gameState.EndTime);
        }

        [Fact]
        public void GameService_ResetGame_ShouldAllowMultipleResets()
        {
            // Arrange
            var validationService = new ValidationService();
            var winDetectionService = new WinDetectionService();
            var gameService = new GameService(validationService, winDetectionService);

            // Act & Assert - Multiple resets should work
            gameService.StartGame("Player1", "Player2");
            gameService.ResetGame();
            gameService.StartGame("Player3", "Player4");
            gameService.ResetGame();
            gameService.StartGame("Player5", "Player6");

            // Assert
            var gameState = gameService.GetGameState();
            Assert.Equal("Player5", gameState.CurrentPlayer.Name);
            Assert.Equal('X', gameState.CurrentPlayer.Symbol);
        }
    }
}
