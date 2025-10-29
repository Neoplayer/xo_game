using System;
using XOGame.Models;
using XOGame.Services;
using Xunit;

namespace XOGame.Tests.Unit
{
    public class ValidationServiceTests
    {
        private readonly ValidationService _validationService;
        private readonly GameBoard _board;

        public ValidationServiceTests()
        {
            _validationService = new ValidationService();
            _board = new GameBoard();
        }

        [Fact]
        public void ValidationService_ValidateMove_ValidMove_ShouldReturnSuccess()
        {
            // Arrange
            var board = new GameBoard();

            // Act
            var result = _validationService.ValidateMove(0, 0, board);

            // Assert
            Assert.True(result.IsValid);
            Assert.Empty(result.ErrorMessage);
        }

        [Fact]
        public void ValidationService_ValidateMove_OccupiedPosition_ShouldReturnFailure()
        {
            // Arrange
            var board = new GameBoard();
            board.PlaceMove(0, 0, 'X');

            // Act
            var result = _validationService.ValidateMove(0, 0, board);

            // Assert
            Assert.False(result.IsValid);
            Assert.Contains("Position is already occupied", result.ErrorMessage);
        }

        [Theory]
        [InlineData(-1, 0)]
        [InlineData(0, -1)]
        [InlineData(3, 0)]
        [InlineData(0, 3)]
        [InlineData(-1, -1)]
        [InlineData(3, 3)]
        public void ValidationService_ValidateMove_InvalidCoordinates_ShouldReturnFailure(int row, int col)
        {
            // Arrange
            var board = new GameBoard();

            // Act
            var result = _validationService.ValidateMove(row, col, board);

            // Assert
            Assert.False(result.IsValid);
            Assert.Contains("Invalid coordinates", result.ErrorMessage);
        }

        [Fact]
        public void ValidationService_IsValidCoordinate_ValidCoordinates_ShouldReturnTrue()
        {
            // Act & Assert
            Assert.True(_validationService.IsValidCoordinate(0, 0));
            Assert.True(_validationService.IsValidCoordinate(1, 1));
            Assert.True(_validationService.IsValidCoordinate(2, 2));
        }

        [Theory]
        [InlineData(-1, 0)]
        [InlineData(0, -1)]
        [InlineData(3, 0)]
        [InlineData(0, 3)]
        public void ValidationService_IsValidCoordinate_InvalidCoordinates_ShouldReturnFalse(int row, int col)
        {
            // Act & Assert
            Assert.False(_validationService.IsValidCoordinate(row, col));
        }

        [Fact]
        public void ValidationService_IsPositionEmpty_EmptyPosition_ShouldReturnTrue()
        {
            // Arrange
            var board = new GameBoard();

            // Act & Assert
            Assert.True(_validationService.IsPositionEmpty(0, 0, board));
        }

        [Fact]
        public void ValidationService_IsPositionEmpty_OccupiedPosition_ShouldReturnFalse()
        {
            // Arrange
            var board = new GameBoard();
            board.PlaceMove(0, 0, 'X');

            // Act & Assert
            Assert.False(_validationService.IsPositionEmpty(0, 0, board));
        }

        [Fact]
        public void ValidationService_IsGameInPlayingState_PlayingState_ShouldReturnTrue()
        {
            // Arrange
            var gameState = new GameState();
            gameState.Status = GameStatus.Playing;

            // Act & Assert
            Assert.True(_validationService.IsGameInPlayingState(gameState));
        }

        [Theory]
        [InlineData(GameStatus.NotStarted)]
        [InlineData(GameStatus.Won)]
        [InlineData(GameStatus.Draw)]
        public void ValidationService_IsGameInPlayingState_NonPlayingState_ShouldReturnFalse(GameStatus status)
        {
            // Arrange
            var gameState = new GameState();
            gameState.Status = status;

            // Act & Assert
            Assert.False(_validationService.IsGameInPlayingState(gameState));
        }
    }
}
