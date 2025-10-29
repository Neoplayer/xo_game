using System;
using XOGame.Contracts;
using XOGame.Models;

namespace XOGame.Services
{
    /// <summary>
    /// Controller for managing the complete game flow and user interaction
    /// </summary>
    public class GameController
    {
        private readonly IGameService _gameService;
        private readonly IDisplayService _displayService;
        private readonly IValidationService _validationService;
        private readonly IConsole _console;

        public GameController(
            IGameService gameService,
            IDisplayService displayService,
            IValidationService validationService,
            IConsole console)
        {
            _gameService = gameService ?? throw new ArgumentNullException(nameof(gameService));
            _displayService = displayService ?? throw new ArgumentNullException(nameof(displayService));
            _validationService = validationService ?? throw new ArgumentNullException(nameof(validationService));
            _console = console ?? throw new ArgumentNullException(nameof(console));
        }

        /// <summary>
        /// Runs the complete game session
        /// </summary>
        public void RunGame()
        {
            _displayService.DisplayWelcome();
            _displayService.DisplayInstructions();

            bool playAgain = true;
            while (playAgain)
            {
                PlaySingleGame();
                playAgain = AskToPlayAgain();
            }

            _displayService.DisplayGoodbye();
        }

        /// <summary>
        /// Plays a single game session
        /// </summary>
        private void PlaySingleGame()
        {
            // Get player names
            string player1Name = GetPlayerName("Player 1");
            string player2Name = GetPlayerName("Player 2");

            // Start the game
            _gameService.StartGame(player1Name, player2Name);

            // Game loop
            while (!_gameService.IsGameOver())
            {
                _displayService.DisplayBoard(_gameService.GetBoard());
                _displayService.DisplayCurrentPlayer(_gameService.GetCurrentPlayer());

                bool validMove = false;
                while (!validMove)
                {
                    var move = GetPlayerMove();
                    var result = _gameService.MakeMove(move.Row, move.Column);

                    if (result.Success)
                    {
                        validMove = true;
                        if (!result.IsGameOver)
                        {
                            _displayService.DisplaySuccess("Move placed successfully!");
                        }
                    }
                    else
                    {
                        _displayService.DisplayError(result.Message);
                    }
                }
            }

            // Display final board and result
            _displayService.DisplayBoard(_gameService.GetBoard());
            DisplayGameResult();
        }

        /// <summary>
        /// Gets player name with validation
        /// </summary>
        private string GetPlayerName(string prompt)
        {
            string name;
            do
            {
                _console.Write($"{prompt}, enter your name: ");
                name = _console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrEmpty(name))
                {
                    _displayService.DisplayError("Name cannot be empty. Please enter a valid name.");
                }
            } while (string.IsNullOrEmpty(name));

            return name;
        }

        /// <summary>
        /// Gets a valid move from the current player
        /// </summary>
        private Move GetPlayerMove()
        {
            while (true)
            {
                _displayService.DisplayMovePrompt(_gameService.GetCurrentPlayer());

                string? input = _console.ReadLine();
                if (string.IsNullOrEmpty(input))
                {
                    _displayService.DisplayError("Please enter coordinates (e.g., 0 1 for row 0, column 1).");
                    continue;
                }

                var coordinates = ParseCoordinates(input);
                if (coordinates.HasValue)
                {
                    return new Move(coordinates.Value.row, coordinates.Value.col, _gameService.GetCurrentPlayer().Symbol);
                }

                _displayService.DisplayError("Invalid format. Please enter coordinates as 'row col' (e.g., 0 1).");
            }
        }

        /// <summary>
        /// Parses coordinate input from user
        /// </summary>
        private (int row, int col)? ParseCoordinates(string input)
        {
            var parts = input.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != 2)
                return null;

            if (int.TryParse(parts[0], out int row) && int.TryParse(parts[1], out int col))
            {
                return (row, col);
            }

            return null;
        }

        /// <summary>
        /// Displays the final game result
        /// </summary>
        private void DisplayGameResult()
        {
            var winner = _gameService.GetWinner();
            bool isDraw = winner == null && _gameService.IsGameOver();

            _displayService.DisplayGameResult(winner, isDraw);
        }

        /// <summary>
        /// Asks if the player wants to play again
        /// </summary>
        private bool AskToPlayAgain()
        {
            while (true)
            {
                _displayService.DisplayPlayAgainPrompt();
                string? input = _console.ReadLine()?.Trim().ToLower();

                if (input == "yes" || input == "y")
                    return true;
                if (input == "no" || input == "n")
                    return false;

                _displayService.DisplayError("Please enter 'yes' or 'no'.");
            }
        }
    }
}


