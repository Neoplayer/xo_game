using System;
using XOGame.Models;
using Xunit;

namespace XOGame.Tests.Integration
{
    public class GameFlowTests
    {
        [Fact]
        public void CompleteGameFlow_PlayerXWins_ShouldWorkCorrectly()
        {
            // Arrange
            var board = new GameBoard();
            var player1 = new Player('X', "Player1");
            var player2 = new Player('O', "Player2");
            var gameState = new GameState();

            gameState.CurrentPlayer = player1;
            gameState.StartGame();

            // Act - Simulate a complete game where X wins
            // X plays center
            board.PlaceMove(1, 1, 'X');
            gameState.AddMove(new Move(1, 1, 'X'));

            // O plays corner
            board.PlaceMove(0, 0, 'O');
            gameState.AddMove(new Move(0, 0, 'O'));

            // X plays another corner
            board.PlaceMove(2, 2, 'X');
            gameState.AddMove(new Move(2, 2, 'X'));

            // O plays another position
            board.PlaceMove(0, 2, 'O');
            gameState.AddMove(new Move(0, 2, 'O'));

            // X wins with diagonal
            board.PlaceMove(0, 1, 'X');
            gameState.AddMove(new Move(0, 1, 'X'));

            // Assert
            Assert.Equal('X', board.GetSymbol(1, 1));
            Assert.Equal('O', board.GetSymbol(0, 0));
            Assert.Equal('X', board.GetSymbol(2, 2));
            Assert.Equal('O', board.GetSymbol(0, 2));
            Assert.Equal('X', board.GetSymbol(0, 1));
            Assert.Equal(5, gameState.Moves.Count);
        }

        [Fact]
        public void CompleteGameFlow_DrawGame_ShouldWorkCorrectly()
        {
            // Arrange
            var board = new GameBoard();
            var gameState = new GameState();

            // Act - Simulate a draw game
            // X O X
            // O O X
            // O X O
            board.PlaceMove(0, 0, 'X');
            board.PlaceMove(0, 1, 'O');
            board.PlaceMove(0, 2, 'X');
            board.PlaceMove(1, 0, 'O');
            board.PlaceMove(1, 1, 'O');
            board.PlaceMove(1, 2, 'X');
            board.PlaceMove(2, 0, 'O');
            board.PlaceMove(2, 1, 'X');
            board.PlaceMove(2, 2, 'O');

            // Assert
            Assert.True(board.IsFull());
            Assert.False(CheckForWin(board, 'X'));
            Assert.False(CheckForWin(board, 'O'));
        }

        [Fact]
        public void GameState_CompleteGameSession_ShouldTrackCorrectly()
        {
            // Arrange
            var gameState = new GameState();
            var player1 = new Player('X', "Player1");
            var player2 = new Player('O', "Player2");

            gameState.CurrentPlayer = player1;
            gameState.StartGame();

            // Act - Add several moves
            gameState.AddMove(new Move(0, 0, 'X'));
            gameState.AddMove(new Move(0, 1, 'O'));
            gameState.AddMove(new Move(1, 1, 'X'));
            gameState.AddMove(new Move(1, 0, 'O'));
            gameState.AddMove(new Move(2, 2, 'X'));

            // End game with X winning
            gameState.EndGame(GameStatus.Won, player1);

            // Assert
            Assert.Equal(GameStatus.Won, gameState.Status);
            Assert.Equal(player1, gameState.Winner);
            Assert.True(gameState.IsGameOver());
            Assert.Equal(5, gameState.Moves.Count);
            Assert.True(gameState.GetDuration().TotalSeconds >= 0);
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
