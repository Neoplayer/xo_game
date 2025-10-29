using System;
using XOGame.Models;
using XOGame.Services;
using Xunit;

namespace XOGame.Tests.Unit
{
    public class MultipleGamesTests
    {
        [Fact]
        public void GameService_MultipleGames_ShouldWorkIndependently()
        {
            // Arrange
            var validationService = new ValidationService();
            var winDetectionService = new WinDetectionService();
            var gameService = new GameService(validationService, winDetectionService);

            // Act & Assert - First game
            gameService.StartGame("Player1", "Player2");
            var game1State = gameService.GetGameState();
            Assert.Equal("Player1", game1State.CurrentPlayer.Name);

            // Reset and start second game
            gameService.ResetGame();
            gameService.StartGame("Player3", "Player4");
            var game2State = gameService.GetGameState();
            Assert.Equal("Player3", game2State.CurrentPlayer.Name);

            // Reset and start third game
            gameService.ResetGame();
            gameService.StartGame("Player5", "Player6");
            var game3State = gameService.GetGameState();
            Assert.Equal("Player5", game3State.CurrentPlayer.Name);
        }

        [Fact]
        public void GameService_MultipleGames_ShouldMaintainSeparateGameStates()
        {
            // Arrange
            var validationService = new ValidationService();
            var winDetectionService = new WinDetectionService();
            var gameService = new GameService(validationService, winDetectionService);

            // Act - First game
            gameService.StartGame("Player1", "Player2");
            gameService.MakeMove(0, 0);
            gameService.MakeMove(1, 1);
            var game1Moves = gameService.GetGameState().Moves.Count;

            // Reset and start second game
            gameService.ResetGame();
            gameService.StartGame("Player3", "Player4");
            gameService.MakeMove(2, 2);
            var game2Moves = gameService.GetGameState().Moves.Count;

            // Assert
            Assert.Equal(2, game1Moves);
            Assert.Equal(1, game2Moves);
        }

        [Fact]
        public void GameService_MultipleGames_ShouldAllowDifferentPlayerNames()
        {
            // Arrange
            var validationService = new ValidationService();
            var winDetectionService = new WinDetectionService();
            var gameService = new GameService(validationService, winDetectionService);

            // Act & Assert - First game
            gameService.StartGame("Alice", "Bob");
            var game1State = gameService.GetGameState();
            Assert.Equal("Alice", game1State.CurrentPlayer.Name);
            Assert.Equal('X', game1State.CurrentPlayer.Symbol);

            // Reset and start second game with different names
            gameService.ResetGame();
            gameService.StartGame("Charlie", "Diana");
            var game2State = gameService.GetGameState();
            Assert.Equal("Charlie", game2State.CurrentPlayer.Name);
            Assert.Equal('X', game2State.CurrentPlayer.Symbol);
        }

        [Fact]
        public void GameService_MultipleGames_ShouldResetBoardCorrectly()
        {
            // Arrange
            var validationService = new ValidationService();
            var winDetectionService = new WinDetectionService();
            var gameService = new GameService(validationService, winDetectionService);

            // Act - First game with moves
            gameService.StartGame("Player1", "Player2");
            gameService.MakeMove(0, 0);
            gameService.MakeMove(1, 1);
            var board1 = gameService.GetBoard();
            Assert.Equal('X', board1.GetSymbol(0, 0));
            Assert.Equal('O', board1.GetSymbol(1, 1));

            // Reset and start second game
            gameService.ResetGame();
            gameService.StartGame("Player3", "Player4");
            var board2 = gameService.GetBoard();

            // Assert - Board should be empty
            Assert.True(board2.IsEmpty(0, 0));
            Assert.True(board2.IsEmpty(1, 1));
            Assert.True(board2.IsEmpty(2, 2));
        }

        [Fact]
        public void GameService_MultipleGames_ShouldHandleGameCompletionAndRestart()
        {
            // Arrange
            var validationService = new ValidationService();
            var winDetectionService = new WinDetectionService();
            var gameService = new GameService(validationService, winDetectionService);

            // Act - First game to completion
            gameService.StartGame("Player1", "Player2");
            gameService.MakeMove(0, 0); // X
            gameService.MakeMove(1, 0); // O
            gameService.MakeMove(0, 1); // X
            gameService.MakeMove(1, 1); // O
            var result = gameService.MakeMove(0, 2); // X wins

            // Assert first game is complete
            Assert.True(result.IsGameOver);
            Assert.NotNull(result.Winner);

            // Reset and start new game
            gameService.ResetGame();
            gameService.StartGame("Player3", "Player4");
            var newGameState = gameService.GetGameState();

            // Assert new game is ready
            Assert.Equal(GameStatus.Playing, newGameState.Status);
            Assert.Null(newGameState.Winner);
            Assert.Empty(newGameState.Moves);
        }
    }
}
