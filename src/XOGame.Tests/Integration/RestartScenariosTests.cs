using System;
using XOGame.Contracts;
using XOGame.Models;
using XOGame.Services;
using XOGame.Tests.Helpers;
using Xunit;

namespace XOGame.Tests.Integration
{
    public class RestartScenariosTests
    {
        private readonly GameService _gameService;
        private readonly DisplayService _displayService;
        private readonly MockConsole _mockConsole;

        public RestartScenariosTests()
        {
            var validationService = new ValidationService();
            var winDetectionService = new WinDetectionService();
            _gameService = new GameService(validationService, winDetectionService);
            _mockConsole = new MockConsole();
            _displayService = new DisplayService(_mockConsole);
        }

        [Fact]
        public void RestartScenarios_CompleteGameSession_ShouldWorkCorrectly()
        {
            // Arrange
            var gameService = _gameService;

            // Act - Complete first game
            gameService.StartGame("Player1", "Player2");
            gameService.MakeMove(0, 0); // X
            gameService.MakeMove(1, 0); // O
            gameService.MakeMove(0, 1); // X
            gameService.MakeMove(1, 1); // O
            var result1 = gameService.MakeMove(0, 2); // X wins

            // Assert first game is complete
            Assert.True(result1.IsGameOver);
            Assert.NotNull(result1.Winner);

            // Reset and start second game
            gameService.ResetGame();
            gameService.StartGame("Player3", "Player4");
            gameService.MakeMove(1, 1); // X
            gameService.MakeMove(0, 0); // O
            gameService.MakeMove(2, 2); // X
            gameService.MakeMove(0, 1); // O
            gameService.MakeMove(0, 2); // X
            gameService.MakeMove(1, 0); // O
            gameService.MakeMove(1, 2); // X
            gameService.MakeMove(2, 0); // O
            var result2 = gameService.MakeMove(2, 1); // X wins

            // Assert second game is complete
            Assert.True(result2.IsGameOver);
            Assert.NotNull(result2.Winner);
        }

        [Fact]
        public void RestartScenarios_DisplayService_ShouldHandleRestartCorrectly()
        {
            // Arrange
            var gameService = _gameService;
            var displayService = _displayService;

            // Act - Complete game with display
            gameService.StartGame("Player1", "Player2");
            displayService.DisplayWelcome();
            displayService.DisplayBoard(gameService.GetBoard());
            displayService.DisplayCurrentPlayer(gameService.GetCurrentPlayer());

            // Make some moves
            gameService.MakeMove(0, 0);
            displayService.DisplayBoard(gameService.GetBoard());
            displayService.DisplayCurrentPlayer(gameService.GetCurrentPlayer());

            // End game
            gameService.MakeMove(1, 0);
            gameService.MakeMove(0, 1);
            gameService.MakeMove(1, 1);
            var result = gameService.MakeMove(0, 2);

            // Display result
            displayService.DisplayGameResult(result.Winner, false);
            displayService.DisplayPlayAgainPrompt();

            // Reset and start new game
            gameService.ResetGame();
            gameService.StartGame("Player3", "Player4");
            displayService.DisplayBoard(gameService.GetBoard());
            displayService.DisplayCurrentPlayer(gameService.GetCurrentPlayer());

            // Assert
            var output = _mockConsole.GetOutput();
            Assert.Contains("Welcome", output);
            Assert.Contains("Player1", output);
            Assert.Contains("Player3", output);
            Assert.Contains("play again", output);
        }

        [Fact]
        public void RestartScenarios_MultipleGames_ShouldMaintainGameIntegrity()
        {
            // Arrange
            var gameService = _gameService;

            // Act - Play multiple games
            for (int gameNumber = 1; gameNumber <= 3; gameNumber++)
            {
                gameService.StartGame($"Player{gameNumber}A", $"Player{gameNumber}B");

                // Verify initial game state
                var initialGameState = gameService.GetGameState();
                Assert.Equal($"Player{gameNumber}A", initialGameState.CurrentPlayer.Name);

                // Make some moves
                gameService.MakeMove(0, 0);
                gameService.MakeMove(1, 1);
                gameService.MakeMove(2, 2);

                // Verify game state after moves
                var gameState = gameService.GetGameState();
                Assert.Equal(3, gameState.Moves.Count);

                // Reset for next game
                gameService.ResetGame();
            }

            // Assert - Final game should be clean
            gameService.StartGame("FinalPlayer1", "FinalPlayer2");
            var finalGameState = gameService.GetGameState();
            Assert.Equal("FinalPlayer1", finalGameState.CurrentPlayer.Name);
            Assert.Empty(finalGameState.Moves);
            Assert.Equal(GameStatus.Playing, finalGameState.Status);
        }

        [Fact]
        public void RestartScenarios_ErrorHandling_ShouldWorkAfterRestart()
        {
            // Arrange
            var gameService = _gameService;

            // Act - First game with errors
            gameService.StartGame("Player1", "Player2");
            var result1 = gameService.MakeMove(0, 0); // Valid move
            var result2 = gameService.MakeMove(0, 0); // Invalid move - same position
            Assert.False(result2.Success);

            // Reset and start new game
            gameService.ResetGame();
            gameService.StartGame("Player3", "Player4");

            // Act - Second game with errors
            var result3 = gameService.MakeMove(1, 1); // Valid move
            var result4 = gameService.MakeMove(1, 1); // Invalid move - same position
            Assert.False(result4.Success);

            // Assert - Both games handled errors correctly
            Assert.True(result1.Success);
            Assert.False(result2.Success);
            Assert.True(result3.Success);
            Assert.False(result4.Success);
        }

        [Fact]
        public void RestartScenarios_Performance_ShouldBeEfficient()
        {
            // Arrange
            var gameService = _gameService;
            var startTime = DateTime.Now;

            // Act - Play 10 games quickly
            for (int i = 0; i < 10; i++)
            {
                gameService.StartGame($"Player{i}A", $"Player{i}B");
                gameService.MakeMove(0, 0);
                gameService.MakeMove(1, 1);
                gameService.ResetGame();
            }

            var endTime = DateTime.Now;
            var duration = endTime - startTime;

            // Assert - Should complete quickly
            Assert.True(duration.TotalSeconds < 5, $"10 games took {duration.TotalSeconds} seconds, expected <5 seconds");
        }
    }
}
