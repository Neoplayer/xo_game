using System;
using XOGame.Contracts;
using XOGame.Models;
using XOGame.Services;
using XOGame.Tests.Helpers;
using Xunit;

namespace XOGame.Tests.Integration
{
    public class DisplayScenariosTests
    {
        private readonly DisplayService _displayService;
        private readonly MockConsole _mockConsole;

        public DisplayScenariosTests()
        {
            _mockConsole = new MockConsole();
            _displayService = new DisplayService(_mockConsole);
        }

        [Fact]
        public void DisplayScenarios_CompleteGameDisplay_ShouldWorkCorrectly()
        {
            // Arrange
            var board = new GameBoard();
            var player1 = new Player('X', "Player1");
            var player2 = new Player('O', "Player2");

            // Act - Simulate a complete game display sequence
            _displayService.DisplayWelcome();
            _displayService.DisplayInstructions();
            _displayService.DisplayBoard(board);
            _displayService.DisplayCurrentPlayer(player1);
            _displayService.DisplayMovePrompt(player1);

            // Place some moves
            board.PlaceMove(0, 0, 'X');
            _displayService.DisplayBoard(board);
            _displayService.DisplayCurrentPlayer(player2);
            _displayService.DisplayMovePrompt(player2);

            board.PlaceMove(1, 1, 'O');
            _displayService.DisplayBoard(board);

            // End game
            _displayService.DisplayGameResult(player1, false);
            _displayService.DisplayPlayAgainPrompt();

            // Assert
            var output = _mockConsole.GetOutput();
            Assert.Contains("Welcome", output);
            Assert.Contains("Instructions", output);
            Assert.Contains("Player1", output);
            Assert.Contains("Player2", output);
            Assert.Contains("play again", output);
        }

        [Fact]
        public void DisplayScenarios_ErrorHandling_ShouldDisplayErrorsCorrectly()
        {
            // Act
            _displayService.DisplayError("Invalid move");
            _displayService.DisplayError("Position already occupied");
            _displayService.DisplaySuccess("Move placed successfully");

            // Assert
            var output = _mockConsole.GetOutput();
            Assert.Contains("Error", output);
            Assert.Contains("Invalid move", output);
            Assert.Contains("Position already occupied", output);
            Assert.Contains("Success", output);
            Assert.Contains("Move placed successfully", output);
        }

        [Fact]
        public void DisplayScenarios_GameResultDisplay_ShouldShowCorrectResults()
        {
            // Arrange
            var player1 = new Player('X', "Player1");
            var player2 = new Player('O', "Player2");

            // Act - Test winner display
            _displayService.DisplayGameResult(player1, false);
            _mockConsole.Clear();

            // Test draw display
            _displayService.DisplayGameResult(null, true);

            // Assert
            var output = _mockConsole.GetOutput();
            Assert.Contains("draw", output);
        }

        [Fact]
        public void DisplayScenarios_BoardStateChanges_ShouldUpdateDisplayCorrectly()
        {
            // Arrange
            var board = new GameBoard();

            // Act - Show empty board
            _displayService.DisplayBoard(board);
            var emptyOutput = _mockConsole.GetOutput();
            _mockConsole.Clear();

            // Place a move and show updated board
            board.PlaceMove(1, 1, 'X');
            _displayService.DisplayBoard(board);
            var moveOutput = _mockConsole.GetOutput();
            _mockConsole.Clear();

            // Place another move and show final board
            board.PlaceMove(0, 0, 'O');
            _displayService.DisplayBoard(board);
            var finalOutput = _mockConsole.GetOutput();

            // Assert
            Assert.Contains("   |   |   ", emptyOutput);
            Assert.Contains("   | X |   ", moveOutput);
            Assert.Contains(" O |   |   ", finalOutput);
        }

        [Fact]
        public void DisplayScenarios_PlayerSwitching_ShouldDisplayCorrectPlayer()
        {
            // Arrange
            var player1 = new Player('X', "Player1");
            var player2 = new Player('O', "Player2");

            // Act
            _displayService.DisplayCurrentPlayer(player1);
            var player1Output = _mockConsole.GetOutput();
            _mockConsole.Clear();

            _displayService.DisplayCurrentPlayer(player2);
            var player2Output = _mockConsole.GetOutput();

            // Assert
            Assert.Contains("Player1", player1Output);
            Assert.Contains("X", player1Output);
            Assert.Contains("Player2", player2Output);
            Assert.Contains("O", player2Output);
        }

        [Fact]
        public void DisplayScenarios_GoodbyeMessage_ShouldDisplayCorrectly()
        {
            // Act
            _displayService.DisplayGoodbye();

            // Assert
            var output = _mockConsole.GetOutput();
            Assert.Contains("Goodbye", output);
        }
    }
}
