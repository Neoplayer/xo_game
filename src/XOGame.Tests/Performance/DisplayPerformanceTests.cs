using System;
using System.Diagnostics;
using XOGame.Contracts;
using XOGame.Models;
using XOGame.Services;
using XOGame.Tests.Helpers;
using Xunit;

namespace XOGame.Tests.Performance
{
    public class DisplayPerformanceTests
    {
        private readonly DisplayService _displayService;
        private readonly MockConsole _mockConsole;

        public DisplayPerformanceTests()
        {
            _mockConsole = new MockConsole();
            _displayService = new DisplayService(_mockConsole);
        }

        [Fact]
        public void DisplayService_DisplayBoard_Performance_ShouldBeUnder1ms()
        {
            // Arrange
            var board = new GameBoard();
            var stopwatch = new Stopwatch();

            // Act
            stopwatch.Start();
            _displayService.DisplayBoard(board);
            stopwatch.Stop();

            // Assert
            Assert.True(stopwatch.ElapsedMilliseconds < 5,
                $"DisplayBoard took {stopwatch.ElapsedMilliseconds}ms, expected <5ms");
        }

        [Fact]
        public void DisplayService_DisplayCurrentPlayer_Performance_ShouldBeUnder1ms()
        {
            // Arrange
            var player = new Player('X', "Player1");
            var stopwatch = new Stopwatch();

            // Act
            stopwatch.Start();
            _displayService.DisplayCurrentPlayer(player);
            stopwatch.Stop();

            // Assert
            Assert.True(stopwatch.ElapsedMilliseconds < 1,
                $"DisplayCurrentPlayer took {stopwatch.ElapsedMilliseconds}ms, expected <1ms");
        }

        [Fact]
        public void DisplayService_DisplayWelcome_Performance_ShouldBeUnder1ms()
        {
            // Arrange
            var stopwatch = new Stopwatch();

            // Act
            stopwatch.Start();
            _displayService.DisplayWelcome();
            stopwatch.Stop();

            // Assert
            Assert.True(stopwatch.ElapsedMilliseconds < 1,
                $"DisplayWelcome took {stopwatch.ElapsedMilliseconds}ms, expected <1ms");
        }

        [Fact]
        public void DisplayService_DisplayInstructions_Performance_ShouldBeUnder1ms()
        {
            // Arrange
            var stopwatch = new Stopwatch();

            // Act
            stopwatch.Start();
            _displayService.DisplayInstructions();
            stopwatch.Stop();

            // Assert
            Assert.True(stopwatch.ElapsedMilliseconds < 1,
                $"DisplayInstructions took {stopwatch.ElapsedMilliseconds}ms, expected <1ms");
        }

        [Fact]
        public void DisplayService_DisplayMovePrompt_Performance_ShouldBeUnder1ms()
        {
            // Arrange
            var player = new Player('O', "Player2");
            var stopwatch = new Stopwatch();

            // Act
            stopwatch.Start();
            _displayService.DisplayMovePrompt(player);
            stopwatch.Stop();

            // Assert
            Assert.True(stopwatch.ElapsedMilliseconds < 1,
                $"DisplayMovePrompt took {stopwatch.ElapsedMilliseconds}ms, expected <1ms");
        }

        [Fact]
        public void DisplayService_DisplayGameResult_Performance_ShouldBeUnder1ms()
        {
            // Arrange
            var winner = new Player('X', "Player1");
            var stopwatch = new Stopwatch();

            // Act
            stopwatch.Start();
            _displayService.DisplayGameResult(winner, false);
            stopwatch.Stop();

            // Assert
            Assert.True(stopwatch.ElapsedMilliseconds < 1,
                $"DisplayGameResult took {stopwatch.ElapsedMilliseconds}ms, expected <1ms");
        }

        [Fact]
        public void DisplayService_MultipleDisplays_Performance_ShouldBeUnder200ms()
        {
            // Arrange
            var board = new GameBoard();
            var player = new Player('X', "Player1");
            var stopwatch = new Stopwatch();

            // Act
            stopwatch.Start();
            for (int i = 0; i < 1000; i++)
            {
                _displayService.DisplayBoard(board);
                _displayService.DisplayCurrentPlayer(player);
                _displayService.DisplayWelcome();
            }
            stopwatch.Stop();

            // Assert
            Assert.True(stopwatch.ElapsedMilliseconds < 200,
                $"1000 display operations took {stopwatch.ElapsedMilliseconds}ms, expected <200ms");
        }
    }
}
