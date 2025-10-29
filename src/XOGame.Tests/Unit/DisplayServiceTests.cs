using System;
using System.IO;
using XOGame.Contracts;
using XOGame.Models;
using XOGame.Services;
using XOGame.Tests.Helpers;
using Xunit;

namespace XOGame.Tests.Unit
{
    public class DisplayServiceTests
    {
        private readonly DisplayService _displayService;
        private readonly MockConsole _mockConsole;

        public DisplayServiceTests()
        {
            _mockConsole = new MockConsole();
            _displayService = new DisplayService(_mockConsole);
        }

        [Fact]
        public void DisplayService_DisplayBoard_EmptyBoard_ShouldDisplayCorrectly()
        {
            // Arrange
            var board = new GameBoard();

            // Act
            _displayService.DisplayBoard(board);

            // Assert
            var output = _mockConsole.GetOutput();
            Assert.Contains("   |   |   ", output);
            Assert.Contains("-----------", output);
            Assert.Contains("   |   |   ", output);
            Assert.Contains("-----------", output);
            Assert.Contains("   |   |   ", output);
        }

        [Fact]
        public void DisplayService_DisplayBoard_FilledBoard_ShouldDisplayCorrectly()
        {
            // Arrange
            var board = new GameBoard();
            board.PlaceMove(0, 0, 'X');
            board.PlaceMove(0, 1, 'O');
            board.PlaceMove(1, 1, 'X');

            // Act
            _displayService.DisplayBoard(board);

            // Assert
            var output = _mockConsole.GetOutput();
            Assert.Contains(" X | O |   ", output);
            Assert.Contains("   | X |   ", output);
        }

        [Fact]
        public void DisplayService_DisplayCurrentPlayer_ShouldDisplayPlayerInfo()
        {
            // Arrange
            var player = new Player('X', "Player1");

            // Act
            _displayService.DisplayCurrentPlayer(player);

            // Assert
            var output = _mockConsole.GetOutput();
            Assert.Contains("Player1", output);
            Assert.Contains("X", output);
        }

        [Fact]
        public void DisplayService_DisplayWelcome_ShouldDisplayWelcomeMessage()
        {
            // Act
            _displayService.DisplayWelcome();

            // Assert
            var output = _mockConsole.GetOutput();
            Assert.Contains("Welcome", output);
            Assert.Contains("Tic-Tac-Toe", output);
        }

        [Fact]
        public void DisplayService_DisplayInstructions_ShouldDisplayInstructions()
        {
            // Act
            _displayService.DisplayInstructions();

            // Assert
            var output = _mockConsole.GetOutput();
            Assert.Contains("Instructions", output);
            Assert.Contains("coordinates", output);
        }

        [Fact]
        public void DisplayService_DisplayMovePrompt_ShouldDisplayPrompt()
        {
            // Arrange
            var player = new Player('X', "Player1");

            // Act
            _displayService.DisplayMovePrompt(player);

            // Assert
            var output = _mockConsole.GetOutput();
            Assert.Contains("Player1", output);
            Assert.Contains("move", output);
        }

        [Fact]
        public void DisplayService_DisplayError_ShouldDisplayErrorMessage()
        {
            // Arrange
            var errorMessage = "Invalid move";

            // Act
            _displayService.DisplayError(errorMessage);

            // Assert
            var output = _mockConsole.GetOutput();
            Assert.Contains("Error", output);
            Assert.Contains(errorMessage, output);
        }

        [Fact]
        public void DisplayService_DisplaySuccess_ShouldDisplaySuccessMessage()
        {
            // Arrange
            var successMessage = "Move placed successfully";

            // Act
            _displayService.DisplaySuccess(successMessage);

            // Assert
            var output = _mockConsole.GetOutput();
            Assert.Contains("Success", output);
            Assert.Contains(successMessage, output);
        }

        [Fact]
        public void DisplayService_DisplayGameResult_Winner_ShouldDisplayWinner()
        {
            // Arrange
            var winner = new Player('X', "Player1");

            // Act
            _displayService.DisplayGameResult(winner, false);

            // Assert
            var output = _mockConsole.GetOutput();
            Assert.Contains("Player1", output);
            Assert.Contains("wins", output);
        }

        [Fact]
        public void DisplayService_DisplayGameResult_Draw_ShouldDisplayDraw()
        {
            // Act
            _displayService.DisplayGameResult(null, true);

            // Assert
            var output = _mockConsole.GetOutput();
            Assert.Contains("draw", output);
        }

        [Fact]
        public void DisplayService_DisplayPlayAgainPrompt_ShouldDisplayPrompt()
        {
            // Act
            _displayService.DisplayPlayAgainPrompt();

            // Assert
            var output = _mockConsole.GetOutput();
            Assert.Contains("play again", output);
        }

        [Fact]
        public void DisplayService_DisplayGoodbye_ShouldDisplayGoodbyeMessage()
        {
            // Act
            _displayService.DisplayGoodbye();

            // Assert
            var output = _mockConsole.GetOutput();
            Assert.Contains("Goodbye", output);
        }
    }

}
