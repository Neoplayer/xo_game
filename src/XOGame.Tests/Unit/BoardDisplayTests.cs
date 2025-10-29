using System;
using XOGame.Contracts;
using XOGame.Models;
using XOGame.Services;
using XOGame.Tests.Helpers;
using Xunit;

namespace XOGame.Tests.Unit
{
    public class BoardDisplayTests
    {
        private readonly DisplayService _displayService;
        private readonly MockConsole _mockConsole;

        public BoardDisplayTests()
        {
            _mockConsole = new MockConsole();
            _displayService = new DisplayService(_mockConsole);
        }

        [Fact]
        public void BoardDisplay_EmptyBoard_ShouldShowEmptyGrid()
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
        public void BoardDisplay_SingleMove_ShouldShowCorrectSymbol()
        {
            // Arrange
            var board = new GameBoard();
            board.PlaceMove(1, 1, 'X');

            // Act
            _displayService.DisplayBoard(board);

            // Assert
            var output = _mockConsole.GetOutput();
            Assert.Contains("   |   |   ", output); // First row
            Assert.Contains("   | X |   ", output); // Second row with X in center
            Assert.Contains("   |   |   ", output); // Third row
        }

        [Fact]
        public void BoardDisplay_MultipleMoves_ShouldShowAllSymbols()
        {
            // Arrange
            var board = new GameBoard();
            board.PlaceMove(0, 0, 'X');
            board.PlaceMove(0, 1, 'O');
            board.PlaceMove(1, 1, 'X');
            board.PlaceMove(2, 2, 'O');

            // Act
            _displayService.DisplayBoard(board);

            // Assert
            var output = _mockConsole.GetOutput();
            Assert.Contains(" X | O |   ", output); // First row
            Assert.Contains("   | X |   ", output); // Second row
            Assert.Contains("   |   | O ", output); // Third row
        }

        [Fact]
        public void BoardDisplay_FullBoard_ShouldShowCompleteGrid()
        {
            // Arrange
            var board = new GameBoard();
            // Fill the board
            board.PlaceMove(0, 0, 'X');
            board.PlaceMove(0, 1, 'O');
            board.PlaceMove(0, 2, 'X');
            board.PlaceMove(1, 0, 'O');
            board.PlaceMove(1, 1, 'X');
            board.PlaceMove(1, 2, 'O');
            board.PlaceMove(2, 0, 'X');
            board.PlaceMove(2, 1, 'O');
            board.PlaceMove(2, 2, 'X');

            // Act
            _displayService.DisplayBoard(board);

            // Assert
            var output = _mockConsole.GetOutput();
            Assert.Contains(" X | O | X ", output); // First row
            Assert.Contains(" O | X | O ", output); // Second row
            Assert.Contains(" X | O | X ", output); // Third row
        }

        [Fact]
        public void BoardDisplay_WinningPattern_ShouldShowCorrectly()
        {
            // Arrange
            var board = new GameBoard();
            // Create a winning pattern (diagonal)
            board.PlaceMove(0, 0, 'X');
            board.PlaceMove(1, 1, 'X');
            board.PlaceMove(2, 2, 'X');

            // Act
            _displayService.DisplayBoard(board);

            // Assert
            var output = _mockConsole.GetOutput();
            Assert.Contains(" X |   |   ", output); // First row
            Assert.Contains("   | X |   ", output); // Second row
            Assert.Contains("   |   | X ", output); // Third row
        }

        [Fact]
        public void BoardDisplay_Formatting_ShouldHaveCorrectStructure()
        {
            // Arrange
            var board = new GameBoard();

            // Act
            _displayService.DisplayBoard(board);

            // Assert
            var output = _mockConsole.GetOutput();
            // Check for proper grid structure
            Assert.Contains("   |   |   ", output);
            Assert.Contains("-----------", output);
            Assert.Contains("   |   |   ", output);
            Assert.Contains("-----------", output);
            Assert.Contains("   |   |   ", output);
        }
    }
}
