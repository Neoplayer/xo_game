using System;
using XOGame.Models;
using Xunit;

namespace XOGame.Tests.Unit
{
    public class MoveTests
    {
        [Fact]
        public void Move_Constructor_ShouldInitializeCorrectly()
        {
            // Arrange & Act
            var move = new Move(1, 2, 'X');

            // Assert
            Assert.Equal(1, move.Row);
            Assert.Equal(2, move.Column);
            Assert.Equal('X', move.Symbol);
            Assert.True(move.Timestamp <= DateTime.Now);
        }

        [Fact]
        public void Move_IsValid_ValidCoordinates_ShouldReturnTrue()
        {
            // Arrange
            var move = new Move(0, 0, 'X');

            // Act & Assert
            Assert.True(move.IsValid());
        }

        [Theory]
        [InlineData(-1, 0)]
        [InlineData(0, -1)]
        [InlineData(3, 0)]
        [InlineData(0, 3)]
        [InlineData(-1, -1)]
        [InlineData(3, 3)]
        public void Move_IsValid_InvalidCoordinates_ShouldReturnFalse(int row, int col)
        {
            // Arrange
            var move = new Move(row, col, 'X');

            // Act & Assert
            Assert.False(move.IsValid());
        }

        [Fact]
        public void Move_ToString_ShouldReturnFormattedString()
        {
            // Arrange
            var move = new Move(1, 2, 'X');

            // Act
            var result = move.ToString();

            // Assert
            Assert.Equal("1:2", result);
        }
    }
}
