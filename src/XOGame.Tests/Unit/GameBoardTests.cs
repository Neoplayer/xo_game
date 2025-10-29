using System;
using XOGame.Models;
using Xunit;

namespace XOGame.Tests.Unit
{
    public class GameBoardTests
    {
        [Fact]
        public void GameBoard_Constructor_ShouldInitializeEmptyBoard()
        {
            // Arrange & Act
            var board = new GameBoard();

            // Assert
            Assert.Equal(3, board.Size);
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Assert.Equal(' ', board.GetSymbol(i, j));
                }
            }
        }

        [Fact]
        public void GameBoard_IsEmpty_EmptyPosition_ShouldReturnTrue()
        {
            // Arrange
            var board = new GameBoard();

            // Act & Assert
            Assert.True(board.IsEmpty(0, 0));
            Assert.True(board.IsEmpty(1, 1));
            Assert.True(board.IsEmpty(2, 2));
        }

        [Fact]
        public void GameBoard_PlaceMove_ValidMove_ShouldPlaceSymbol()
        {
            // Arrange
            var board = new GameBoard();

            // Act
            board.PlaceMove(0, 0, 'X');

            // Assert
            Assert.Equal('X', board.GetSymbol(0, 0));
            Assert.False(board.IsEmpty(0, 0));
        }

        [Fact]
        public void GameBoard_IsFull_EmptyBoard_ShouldReturnFalse()
        {
            // Arrange
            var board = new GameBoard();

            // Act & Assert
            Assert.False(board.IsFull());
        }

        [Fact]
        public void GameBoard_IsFull_FilledBoard_ShouldReturnTrue()
        {
            // Arrange
            var board = new GameBoard();
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    board.PlaceMove(i, j, 'X');
                }
            }

            // Act & Assert
            Assert.True(board.IsFull());
        }

        [Fact]
        public void GameBoard_Clear_ShouldResetAllPositions()
        {
            // Arrange
            var board = new GameBoard();
            board.PlaceMove(0, 0, 'X');
            board.PlaceMove(1, 1, 'O');

            // Act
            board.Clear();

            // Assert
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Assert.Equal(' ', board.GetSymbol(i, j));
                    Assert.True(board.IsEmpty(i, j));
                }
            }
        }
    }
}
