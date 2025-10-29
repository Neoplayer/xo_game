using System;
using System.Diagnostics;
using XOGame.Models;
using Xunit;

namespace XOGame.Tests.Performance
{
    public class WinDetectionTests
    {
        [Fact]
        public void GameBoard_WinDetection_Performance_ShouldBeUnder1ms()
        {
            // Arrange
            var board = new GameBoard();
            // Create a winning scenario
            board.PlaceMove(0, 0, 'X');
            board.PlaceMove(0, 1, 'X');
            board.PlaceMove(0, 2, 'X');
            var stopwatch = new Stopwatch();

            // Act
            stopwatch.Start();
            // Simulate win detection logic (checking rows, columns, diagonals)
            bool hasWin = CheckForWin(board, 'X');
            stopwatch.Stop();

            // Assert
            Assert.True(stopwatch.ElapsedMilliseconds < 1,
                $"Win detection took {stopwatch.ElapsedMilliseconds}ms, expected <1ms");
            Assert.True(hasWin);
        }

        private bool CheckForWin(GameBoard board, char symbol)
        {
            // Check rows
            for (int i = 0; i < 3; i++)
            {
                if (board.GetSymbol(i, 0) == symbol &&
                    board.GetSymbol(i, 1) == symbol &&
                    board.GetSymbol(i, 2) == symbol)
                {
                    return true;
                }
            }

            // Check columns
            for (int j = 0; j < 3; j++)
            {
                if (board.GetSymbol(0, j) == symbol &&
                    board.GetSymbol(1, j) == symbol &&
                    board.GetSymbol(2, j) == symbol)
                {
                    return true;
                }
            }

            // Check diagonals
            if (board.GetSymbol(0, 0) == symbol &&
                board.GetSymbol(1, 1) == symbol &&
                board.GetSymbol(2, 2) == symbol)
            {
                return true;
            }

            if (board.GetSymbol(0, 2) == symbol &&
                board.GetSymbol(1, 1) == symbol &&
                board.GetSymbol(2, 0) == symbol)
            {
                return true;
            }

            return false;
        }
    }
}
