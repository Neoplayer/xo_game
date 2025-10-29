using System;
using XOGame.Contracts;
using XOGame.Models;

namespace XOGame.Services
{
    /// <summary>
    /// Service for displaying game information to the console
    /// </summary>
    public class DisplayService : IDisplayService
    {
        private readonly IConsole _console;

        public DisplayService(IConsole console)
        {
            _console = console;
        }

        public void DisplayBoard(GameBoard board)
        {
            _console.WriteLine();
            _console.WriteLine("Current Board:");
            _console.WriteLine();

            for (int i = 0; i < 3; i++)
            {
                _console.WriteLine($" {GetSymbolDisplay(board.GetSymbol(i, 0))} | {GetSymbolDisplay(board.GetSymbol(i, 1))} | {GetSymbolDisplay(board.GetSymbol(i, 2))} ");
                if (i < 2)
                {
                    _console.WriteLine("-----------");
                }
            }

            _console.WriteLine();
        }

        public void DisplayCurrentPlayer(Player player)
        {
            _console.WriteLine($"Current Player: {player.Name} ({player.Symbol})");
        }

        public void DisplayWelcome()
        {
            _console.WriteLine("Welcome to Tic-Tac-Toe!");
            _console.WriteLine("========================");
            _console.WriteLine();
        }

        public void DisplayInstructions()
        {
            _console.WriteLine("Instructions:");
            _console.WriteLine("- Players take turns placing their symbol (X or O)");
            _console.WriteLine("- Enter coordinates as row,column (e.g., 0,0 for top-left)");
            _console.WriteLine("- First player to get 3 in a row (horizontal, vertical, or diagonal) wins");
            _console.WriteLine("- If all positions are filled with no winner, it's a draw");
            _console.WriteLine();
        }

        public void DisplayMovePrompt(Player player)
        {
            _console.WriteLine($"{player.Name}, enter your move (row,column): ");
        }

        public void DisplayError(string message)
        {
            _console.SetForegroundColor(ConsoleColor.Red);
            _console.WriteLine($"Error: {message}");
            _console.ResetColor();
        }

        public void DisplaySuccess(string message)
        {
            _console.SetForegroundColor(ConsoleColor.Green);
            _console.WriteLine($"Success: {message}");
            _console.ResetColor();
        }

        public void DisplayGameResult(Player? winner, bool isDraw)
        {
            _console.WriteLine();
            _console.WriteLine("========================");

            if (isDraw)
            {
                _console.WriteLine("Game Over: It's a draw!");
            }
            else if (winner != null)
            {
                _console.WriteLine($"Game Over: {winner.Name} ({winner.Symbol}) wins!");
            }

            _console.WriteLine("========================");
            _console.WriteLine();
        }

        public void DisplayPlayAgainPrompt()
        {
            _console.WriteLine("Would you like to play again? (y/n): ");
        }

        public void DisplayGoodbye()
        {
            _console.WriteLine();
            _console.WriteLine("Thank you for playing Tic-Tac-Toe!");
            _console.WriteLine("Goodbye!");
        }

        private string GetSymbolDisplay(char symbol)
        {
            return symbol == ' ' ? " " : symbol.ToString();
        }
    }
}
