using System;
using System.Linq;
using XOGame.Contracts;
using XOGame.Models;

namespace XOGame.Services
{
    /// <summary>
    /// Service for managing game logic and state
    /// </summary>
    public class GameService : IGameService
    {
        private readonly IValidationService _validationService;
        private readonly IWinDetectionService _winDetectionService;
        private GameState _gameState;
        private GameBoard _board;
        private Player? _player1;
        private Player? _player2;

        public GameService(IValidationService validationService, IWinDetectionService winDetectionService)
        {
            _validationService = validationService ?? throw new ArgumentNullException(nameof(validationService));
            _winDetectionService = winDetectionService ?? throw new ArgumentNullException(nameof(winDetectionService));
            _gameState = new GameState();
            _board = new GameBoard();
        }

        public GameState StartGame(string player1Name, string player2Name)
        {
            // Create players
            _player1 = new Player('X', player1Name);
            _player2 = new Player('O', player2Name);

            // Initialize game state
            _gameState = new GameState();
            _gameState.CurrentPlayer = _player1;
            _player1.SetActive(true);
            _player2.SetActive(false);
            _gameState.StartGame();

            // Clear board
            _board.Clear();

            return _gameState;
        }

        public MoveResult MakeMove(int row, int col)
        {
            // Validate move using validation service
            var validationResult = _validationService.ValidateMove(row, col, _board);
            if (!validationResult.IsValid)
            {
                return new MoveResult(false, validationResult.ErrorMessage);
            }

            // Place the move
            _board.PlaceMove(row, col, _gameState.CurrentPlayer.Symbol);

            // Create move record
            var move = new Move(row, col, _gameState.CurrentPlayer.Symbol);
            _gameState.AddMove(move);

            // Check for win using win detection service
            if (_winDetectionService.CheckForWin(_board, _gameState.CurrentPlayer.Symbol))
            {
                _gameState.EndGame(GameStatus.Won, _gameState.CurrentPlayer);
                return new MoveResult(true, $"{_gameState.CurrentPlayer.Name} wins!", true, _gameState.CurrentPlayer);
            }

            // Check for draw
            if (_board.IsFull())
            {
                _gameState.EndGame(GameStatus.Draw, null);
                return new MoveResult(true, "Game is a draw!", true, null);
            }

            // Switch players
            SwitchPlayer();

            return new MoveResult(true, "Move placed successfully");
        }

        public GameState GetGameState()
        {
            return _gameState;
        }

        public GameBoard GetBoard()
        {
            return _board;
        }

        public Player GetCurrentPlayer()
        {
            return _gameState.CurrentPlayer;
        }

        public bool IsGameOver()
        {
            return _gameState.IsGameOver();
        }

        public Player? GetWinner()
        {
            return _gameState.Winner;
        }

        public void ResetGame()
        {
            _gameState = new GameState();
            _board.Clear();
        }

        private void SwitchPlayer()
        {
            if (_gameState.CurrentPlayer == _player1)
            {
                _player1?.SetActive(false);
                _player2?.SetActive(true);
                _gameState.CurrentPlayer = _player2!;
            }
            else
            {
                _player2?.SetActive(false);
                _player1?.SetActive(true);
                _gameState.CurrentPlayer = _player1!;
            }
        }

    }
}
