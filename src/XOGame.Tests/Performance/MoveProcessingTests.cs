using System;
using System.Diagnostics;
using XOGame.Models;
using Xunit;

namespace XOGame.Tests.Performance
{
    public class MoveProcessingTests
    {
        [Fact]
        public void GameBoard_PlaceMove_Performance_ShouldBeUnder1ms()
        {
            // Arrange
            var board = new GameBoard();
            var stopwatch = new Stopwatch();

            // Act
            stopwatch.Start();
            board.PlaceMove(1, 1, 'X');
            stopwatch.Stop();

            // Assert
            Assert.True(stopwatch.ElapsedMilliseconds < 1,
                $"PlaceMove took {stopwatch.ElapsedMilliseconds}ms, expected <1ms");
        }

        [Fact]
        public void GameBoard_IsEmpty_Performance_ShouldBeUnder1ms()
        {
            // Arrange
            var board = new GameBoard();
            var stopwatch = new Stopwatch();

            // Act
            stopwatch.Start();
            var isEmpty = board.IsEmpty(0, 0);
            stopwatch.Stop();

            // Assert
            Assert.True(stopwatch.ElapsedMilliseconds < 1,
                $"IsEmpty took {stopwatch.ElapsedMilliseconds}ms, expected <1ms");
            Assert.True(isEmpty);
        }

        [Fact]
        public void GameBoard_GetSymbol_Performance_ShouldBeUnder1ms()
        {
            // Arrange
            var board = new GameBoard();
            board.PlaceMove(1, 1, 'X');
            var stopwatch = new Stopwatch();

            // Act
            stopwatch.Start();
            var symbol = board.GetSymbol(1, 1);
            stopwatch.Stop();

            // Assert
            Assert.True(stopwatch.ElapsedMilliseconds < 1,
                $"GetSymbol took {stopwatch.ElapsedMilliseconds}ms, expected <1ms");
            Assert.Equal('X', symbol);
        }
    }
}
