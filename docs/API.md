# API Documentation

## Core Services

### GameService

The main service for managing game logic and state.

#### Methods

- `StartGame(string player1Name, string player2Name)`: Initialize a new game
- `MakeMove(int row, int col)`: Make a move for the current player
- `GetGameState()`: Get the current game state
- `GetBoard()`: Get the current game board
- `GetCurrentPlayer()`: Get the active player
- `IsGameOver()`: Check if the game has ended
- `GetWinner()`: Get the winner if game is won
- `ResetGame()`: Reset the game to initial state

#### Example Usage

```csharp
var gameService = new GameService();
gameService.StartGame("Player1", "Player2");
var result = gameService.MakeMove(0, 0);
if (result.Success)
{
    Console.WriteLine("Move placed successfully");
}
```

### ValidationService

Service for validating game moves and input.

#### Methods

- `ValidateMove(int row, int col, GameBoard board)`: Validate a move
- `IsValidCoordinate(int row, int col)`: Check if coordinates are valid
- `IsPositionEmpty(int row, int col, GameBoard board)`: Check if position is empty
- `IsGameInPlayingState(GameState gameState)`: Check if game is in playing state

#### Example Usage

```csharp
var validationService = new ValidationService();
var result = validationService.ValidateMove(0, 0, board);
if (result.IsValid)
{
    // Move is valid
}
```

### DisplayService

Service for console display and user interface.

#### Methods

- `DisplayBoard(GameBoard board)`: Display the game board
- `DisplayCurrentPlayer(Player player)`: Display current player
- `DisplayWelcome()`: Display welcome message
- `DisplayInstructions()`: Display game instructions
- `DisplayMovePrompt(Player player)`: Display move prompt
- `DisplayError(string message)`: Display error message
- `DisplaySuccess(string message)`: Display success message
- `DisplayGameResult(Player? winner, bool isDraw)`: Display game result
- `DisplayPlayAgainPrompt()`: Display play again prompt
- `DisplayGoodbye()`: Display goodbye message

#### Example Usage

```csharp
var displayService = new DisplayService(console);
displayService.DisplayWelcome();
displayService.DisplayBoard(board);
displayService.DisplayCurrentPlayer(player);
```

## Models

### GameBoard

Represents the 3x3 game board.

#### Properties

- `Board`: 3x3 char array representing the board
- `Size`: Board size (always 3)

#### Methods

- `IsEmpty(int row, int col)`: Check if position is empty
- `PlaceMove(int row, int col, char symbol)`: Place a move
- `GetSymbol(int row, int col)`: Get symbol at position
- `IsFull()`: Check if board is full
- `Clear()`: Clear the board

### Player

Represents a game player.

#### Properties

- `Symbol`: Player symbol ('X' or 'O')
- `Name`: Player name
- `IsActive`: Whether player is currently active

#### Methods

- `SetActive(bool isActive)`: Set active status

### Move

Represents a game move.

#### Properties

- `Row`: Row coordinate (0-2)
- `Column`: Column coordinate (0-2)
- `Symbol`: Player symbol
- `Timestamp`: When move was made

#### Methods

- `IsValid()`: Check if move coordinates are valid
- `ToString()`: String representation of move

### GameState

Represents the current game state.

#### Properties

- `Status`: Current game status
- `CurrentPlayer`: Active player
- `Winner`: Winner if game is won
- `Moves`: History of all moves
- `StartTime`: When game started
- `EndTime`: When game ended

#### Methods

- `StartGame()`: Initialize new game
- `EndGame(GameStatus status, Player? winner)`: End game with result
- `SwitchPlayer()`: Change active player
- `AddMove(Move move)`: Record a move
- `IsGameOver()`: Check if game has ended
- `GetDuration()`: Calculate game duration

## Enums

### GameStatus

- `NotStarted`: Game not yet started
- `Playing`: Game in progress
- `Won`: Game won by a player
- `Draw`: Game ended in a draw

## Result Classes

### MoveResult

Result of a move attempt.

#### Properties

- `Success`: Whether move was successful
- `Message`: Result message
- `IsGameOver`: Whether game has ended
- `Winner`: Winner if game is won

### ValidationResult

Result of move validation.

#### Properties

- `IsValid`: Whether move is valid
- `ErrorMessage`: Error message if invalid
