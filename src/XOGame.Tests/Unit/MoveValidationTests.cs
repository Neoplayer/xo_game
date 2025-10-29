using System;
using XOGame.Models;
using XOGame.Services;
using Xunit;

namespace XOGame.Tests.Unit
{
    public class MoveValidationTests
    {
        private readonly ValidationService _validationService;

        public MoveValidationTests()
        {
            _validationService = new ValidationService();
        }

        [Fact]
        public void ValidationService_ValidateMove_EmptyBoard_ShouldAllowAnyValidPosition()
        {
            // Arrange
            var board = new GameBoard();

            // Act & Assert - All positions should be valid on empty board
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    var result = _validationService.ValidateMove(i, j, board);
                    Assert.True(result.IsValid, $"Position ({i},{j}) should be valid on empty board");
                }
            }
        }

        [Fact]
        public void ValidationService_ValidateMove_PartiallyFilledBoard_ShouldAllowEmptyPositions()
        {
            // Arrange
            var board = new GameBoard();
            board.PlaceMove(0, 0, 'X');
            board.PlaceMove(1, 1, 'O');

            // Act & Assert - Empty positions should be valid
            var result1 = _validationService.ValidateMove(0, 1, board);
            var result2 = _validationService.ValidateMove(2, 2, board);
            var result3 = _validationService.ValidateMove(1, 0, board);

            Assert.True(result1.IsValid);
            Assert.True(result2.IsValid);
            Assert.True(result3.IsValid);
        }

        [Fact]
        public void ValidationService_ValidateMove_OccupiedPositions_ShouldReject()
        {
            // Arrange
            var board = new GameBoard();
            board.PlaceMove(0, 0, 'X');
            board.PlaceMove(1, 1, 'O');

            // Act & Assert - Occupied positions should be invalid
            var result1 = _validationService.ValidateMove(0, 0, board);
            var result2 = _validationService.ValidateMove(1, 1, board);

            Assert.False(result1.IsValid);
            Assert.False(result2.IsValid);
            Assert.Contains("Position is already occupied", result1.ErrorMessage);
            Assert.Contains("Position is already occupied", result2.ErrorMessage);
        }

        [Fact]
        public void ValidationService_ValidateMove_FullBoard_ShouldRejectAllPositions()
        {
            // Arrange
            var board = new GameBoard();
            // Fill the board
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    board.PlaceMove(i, j, 'X');
                }
            }

            // Act & Assert - All positions should be invalid
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    var result = _validationService.ValidateMove(i, j, board);
                    Assert.False(result.IsValid, $"Position ({i},{j}) should be invalid on full board");
                    Assert.Contains("Position is already occupied", result.ErrorMessage);
                }
            }
        }

        [Theory]
        [InlineData(-1, 0, "Invalid coordinates")]
        [InlineData(0, -1, "Invalid coordinates")]
        [InlineData(3, 0, "Invalid coordinates")]
        [InlineData(0, 3, "Invalid coordinates")]
        [InlineData(-1, -1, "Invalid coordinates")]
        [InlineData(3, 3, "Invalid coordinates")]
        public void ValidationService_ValidateMove_InvalidCoordinates_ShouldReturnAppropriateError(int row, int col, string expectedError)
        {
            // Arrange
            var board = new GameBoard();

            // Act
            var result = _validationService.ValidateMove(row, col, board);

            // Assert
            Assert.False(result.IsValid);
            Assert.Contains(expectedError, result.ErrorMessage);
        }
    }
}
