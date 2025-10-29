# Data Model: Console Tic-Tac-Toe Game

**Feature**: Console Tic-Tac-Toe Game  
**Date**: 2025-01-27  
**Phase**: 1 - Design & Contracts

## Entity Definitions

### GameBoard

**Purpose**: Represents the 3x3 playing field for the Tic-Tac-Toe game

**Properties**:
- `char[,] Board` (3x3 array): The game grid with 'X', 'O', or ' ' (empty)
- `int Size` (readonly): Always 3 for standard Tic-Tac-Toe

**Methods**:
- `bool IsEmpty(int row, int col)`: Check if position is available
- `void PlaceMove(int row, int col, char symbol)`: Place a move on the board
- `char GetSymbol(int row, int col)`: Get symbol at position
- `bool IsFull()`: Check if board is completely filled
- `void Clear()`: Reset board to empty state

**Validation Rules**:
- Row and column must be between 0-2 (0-indexed)
- Symbol must be 'X' or 'O'
- Cannot place move on occupied cell

**State Transitions**:
- Empty → Occupied (when valid move placed)
- Occupied → Occupied (invalid move, no change)

### Player

**Purpose**: Represents a game participant with symbol and turn status

**Properties**:
- `char Symbol` (readonly): 'X' or 'O'
- `string Name` (readonly): Player identifier
- `bool IsActive` (readonly): Whether it's this player's turn

**Methods**:
- `Player(char symbol, string name)`: Constructor
- `void SetActive(bool isActive)`: Set turn status

**Validation Rules**:
- Symbol must be 'X' or 'O'
- Name cannot be null or empty
- Only one player can be active at a time

**State Transitions**:
- Inactive → Active (when turn starts)
- Active → Inactive (when turn ends)

### Move

**Purpose**: Represents a player's action with coordinates and validation

**Properties**:
- `int Row` (readonly): Row coordinate (0-2)
- `int Column` (readonly): Column coordinate (0-2)
- `char Symbol` (readonly): Player symbol making the move
- `DateTime Timestamp` (readonly): When move was made

**Methods**:
- `Move(int row, int col, char symbol)`: Constructor
- `bool IsValid()`: Check if move coordinates are valid
- `string ToString()`: Format move as "Row:Col" for display

**Validation Rules**:
- Row and column must be between 0-2
- Symbol must be 'X' or 'O'
- Timestamp must be current or past time

**State Transitions**:
- Created → Validated (when coordinates checked)
- Validated → Applied (when placed on board)

### GameState

**Purpose**: Tracks current game status and active player

**Properties**:
- `GameStatus Status` (readonly): Current game state
- `Player CurrentPlayer` (readonly): Active player
- `Player? Winner` (readonly): Winner if game is won
- `List<Move> Moves` (readonly): History of all moves
- `DateTime StartTime` (readonly): When game started
- `DateTime? EndTime` (readonly): When game ended

**Methods**:
- `void StartGame()`: Initialize new game
- `void EndGame(GameStatus status, Player? winner)`: End game with result
- `void SwitchPlayer()`: Change active player
- `void AddMove(Move move)`: Record a move
- `bool IsGameOver()`: Check if game has ended
- `TimeSpan GetDuration()`: Calculate game duration

**Validation Rules**:
- Game can only start once
- Only one player can be active at a time
- Game must have valid status (Playing, Won, Draw)
- Moves must be added in chronological order

**State Transitions**:
- NotStarted → Playing (when game starts)
- Playing → Won (when win condition met)
- Playing → Draw (when board full, no winner)
- Won/Draw → NotStarted (when new game starts)

## Enums

### GameStatus

```csharp
public enum GameStatus
{
    NotStarted,
    Playing,
    Won,
    Draw
}
```

## Relationships

### GameBoard ↔ Move
- **One-to-Many**: GameBoard contains multiple Moves
- **Constraint**: Move coordinates must be valid for GameBoard
- **Cascade**: When GameBoard is cleared, all Moves are invalidated

### GameState ↔ Player
- **One-to-Two**: GameState has exactly two Players
- **Constraint**: Only one Player can be active at a time
- **Cascade**: When GameState changes, Player states update

### GameState ↔ Move
- **One-to-Many**: GameState tracks all Moves
- **Constraint**: Moves must be added in chronological order
- **Cascade**: When GameState ends, no new Moves can be added

### Player ↔ Move
- **One-to-Many**: Player makes multiple Moves
- **Constraint**: Move.Symbol must match Player.Symbol
- **Cascade**: When Player is removed, their Moves remain in history

## Data Validation Rules

### Input Validation
- Row/column coordinates must be 0-2 (0-indexed) or 1-3 (1-indexed for user input)
- Player symbols must be 'X' or 'O' only
- Player names cannot be null, empty, or whitespace-only
- Move timestamps must be current or past time

### Business Logic Validation
- Cannot place move on occupied cell
- Cannot place move when game is not in Playing state
- Cannot switch players when game is not in Playing state
- Cannot end game when no moves have been made
- Cannot have more than 9 moves in a game

### State Consistency Validation
- GameState.Status must match actual game conditions
- CurrentPlayer must be one of the two game players
- Winner must be null when Status is not Won
- EndTime must be null when Status is Playing or NotStarted
- Moves list must be in chronological order

## Performance Considerations

### Memory Optimization
- Use `struct` for Move to reduce allocations
- Use `char[,]` array for GameBoard for fast access
- Use `List<Move>` with initial capacity for move history
- Cache win condition patterns to avoid recalculation

### Access Patterns
- Board access is O(1) with array indexing
- Win condition checking is O(1) with cached patterns
- Move history access is O(n) where n is number of moves
- Player switching is O(1) with direct reference

### Thread Safety
- All entities are designed for single-threaded console application
- No concurrent access patterns required
- State changes are atomic within game logic
