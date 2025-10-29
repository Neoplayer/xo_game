using System;
using System.Diagnostics;
using XOGame.Models;
using XOGame.Services;
using Xunit;

namespace XOGame.Tests.Performance
{
    public class InputValidationTests
    {
        private readonly ValidationService _validationService;

        public InputValidationTests()
        {
            _validationService = new ValidationService();
        }

        [Fact]
        public void ValidationService_ValidateMove_Performance_ShouldBeUnder1ms()
        {
            // Arrange
            var board = new GameBoard();
            var stopwatch = new Stopwatch();

            // Act
            stopwatch.Start();
            var result = _validationService.ValidateMove(1, 1, board);
            stopwatch.Stop();

            // Assert
            Assert.True(stopwatch.ElapsedMilliseconds < 1,
                $"ValidateMove took {stopwatch.ElapsedMilliseconds}ms, expected <1ms");
            Assert.True(result.IsValid);
        }

        [Fact]
        public void ValidationService_IsValidCoordinate_Performance_ShouldBeUnder1ms()
        {
            // Arrange
            var stopwatch = new Stopwatch();

            // Act
            stopwatch.Start();
            var isValid = _validationService.IsValidCoordinate(1, 1);
            stopwatch.Stop();

            // Assert
            Assert.True(stopwatch.ElapsedMilliseconds < 1,
                $"IsValidCoordinate took {stopwatch.ElapsedMilliseconds}ms, expected <1ms");
            Assert.True(isValid);
        }

        [Fact]
        public void ValidationService_IsPositionEmpty_Performance_ShouldBeUnder1ms()
        {
            // Arrange
            var board = new GameBoard();
            var stopwatch = new Stopwatch();

            // Act
            stopwatch.Start();
            var isEmpty = _validationService.IsPositionEmpty(1, 1, board);
            stopwatch.Stop();

            // Assert
            Assert.True(stopwatch.ElapsedMilliseconds < 1,
                $"IsPositionEmpty took {stopwatch.ElapsedMilliseconds}ms, expected <1ms");
            Assert.True(isEmpty);
        }

        [Fact]
        public void ValidationService_IsGameInPlayingState_Performance_ShouldBeUnder1ms()
        {
            // Arrange
            var gameState = new GameState();
            gameState.Status = GameStatus.Playing;
            var stopwatch = new Stopwatch();

            // Act
            stopwatch.Start();
            var isPlaying = _validationService.IsGameInPlayingState(gameState);
            stopwatch.Stop();

            // Assert
            Assert.True(stopwatch.ElapsedMilliseconds < 1,
                $"IsGameInPlayingState took {stopwatch.ElapsedMilliseconds}ms, expected <1ms");
            Assert.True(isPlaying);
        }

        [Fact]
        public void ValidationService_MultipleValidations_Performance_ShouldBeUnder100ms()
        {
            // Arrange
            var board = new GameBoard();
            var stopwatch = new Stopwatch();

            // Act
            stopwatch.Start();
            for (int i = 0; i < 1000; i++)
            {
                for (int row = 0; row < 3; row++)
                {
                    for (int col = 0; col < 3; col++)
                    {
                        _validationService.ValidateMove(row, col, board);
                    }
                }
            }
            stopwatch.Stop();

            // Assert
            Assert.True(stopwatch.ElapsedMilliseconds < 100,
                $"1000 validation cycles took {stopwatch.ElapsedMilliseconds}ms, expected <100ms");
        }
    }
}
