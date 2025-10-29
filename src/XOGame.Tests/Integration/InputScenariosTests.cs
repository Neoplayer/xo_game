using System;
using XOGame.Models;
using XOGame.Services;
using Xunit;

namespace XOGame.Tests.Integration
{
    public class InputScenariosTests
    {
        private readonly ValidationService _validationService;

        public InputScenariosTests()
        {
            _validationService = new ValidationService();
        }

        [Fact]
        public void InputScenarios_CompleteGameValidation_ShouldWorkCorrectly()
        {
            // Arrange
            var board = new GameBoard();
            var gameState = new GameState();
            gameState.Status = GameStatus.Playing;

            // Act & Assert - Simulate a complete game with validation
            // Move 1: X plays center
            var result1 = _validationService.ValidateMove(1, 1, board);
            Assert.True(result1.IsValid);
            Assert.True(_validationService.IsGameInPlayingState(gameState));
            board.PlaceMove(1, 1, 'X'); // Actually place the move

            // Move 2: O plays corner
            var result2 = _validationService.ValidateMove(0, 0, board);
            Assert.True(result2.IsValid);
            board.PlaceMove(0, 0, 'O'); // Actually place the move

            // Move 3: X tries to play same position (should fail)
            var result3 = _validationService.ValidateMove(0, 0, board);
            Assert.False(result3.IsValid);

            // Move 4: X plays different position
            var result4 = _validationService.ValidateMove(2, 2, board);
            Assert.True(result4.IsValid);
        }

        [Fact]
        public void InputScenarios_InvalidInputHandling_ShouldProvideClearErrors()
        {
            // Arrange
            var board = new GameBoard();

            // Act & Assert - Test various invalid inputs
            var result1 = _validationService.ValidateMove(-1, 0, board);
            Assert.False(result1.IsValid);
            Assert.Contains("Invalid coordinates", result1.ErrorMessage);

            var result2 = _validationService.ValidateMove(0, 3, board);
            Assert.False(result2.IsValid);
            Assert.Contains("Invalid coordinates", result2.ErrorMessage);

            var result3 = _validationService.ValidateMove(3, 3, board);
            Assert.False(result3.IsValid);
            Assert.Contains("Invalid coordinates", result3.ErrorMessage);
        }

        [Fact]
        public void InputScenarios_OccupiedPositionHandling_ShouldProvideClearErrors()
        {
            // Arrange
            var board = new GameBoard();
            board.PlaceMove(1, 1, 'X');

            // Act & Assert
            var result = _validationService.ValidateMove(1, 1, board);
            Assert.False(result.IsValid);
            Assert.Contains("Position is already occupied", result.ErrorMessage);
        }

        [Fact]
        public void InputScenarios_GameStateValidation_ShouldWorkCorrectly()
        {
            // Arrange
            var playingState = new GameState { Status = GameStatus.Playing };
            var wonState = new GameState { Status = GameStatus.Won };
            var drawState = new GameState { Status = GameStatus.Draw };
            var notStartedState = new GameState { Status = GameStatus.NotStarted };

            // Act & Assert
            Assert.True(_validationService.IsGameInPlayingState(playingState));
            Assert.False(_validationService.IsGameInPlayingState(wonState));
            Assert.False(_validationService.IsGameInPlayingState(drawState));
            Assert.False(_validationService.IsGameInPlayingState(notStartedState));
        }

        [Fact]
        public void InputScenarios_CoordinateRangeValidation_ShouldWorkCorrectly()
        {
            // Act & Assert - Test all valid coordinates
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    Assert.True(_validationService.IsValidCoordinate(row, col),
                        $"Coordinate ({row},{col}) should be valid");
                }
            }

            // Test invalid coordinates
            Assert.False(_validationService.IsValidCoordinate(-1, 0));
            Assert.False(_validationService.IsValidCoordinate(0, -1));
            Assert.False(_validationService.IsValidCoordinate(3, 0));
            Assert.False(_validationService.IsValidCoordinate(0, 3));
            Assert.False(_validationService.IsValidCoordinate(-1, -1));
            Assert.False(_validationService.IsValidCoordinate(3, 3));
        }

        [Fact]
        public void InputScenarios_PositionEmptyValidation_ShouldWorkCorrectly()
        {
            // Arrange
            var board = new GameBoard();
            board.PlaceMove(0, 0, 'X');
            board.PlaceMove(1, 1, 'O');

            // Act & Assert - Test empty positions
            Assert.True(_validationService.IsPositionEmpty(0, 1, board));
            Assert.True(_validationService.IsPositionEmpty(2, 2, board));
            Assert.True(_validationService.IsPositionEmpty(1, 0, board));

            // Test occupied positions
            Assert.False(_validationService.IsPositionEmpty(0, 0, board));
            Assert.False(_validationService.IsPositionEmpty(1, 1, board));
        }
    }
}
