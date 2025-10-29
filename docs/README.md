# Console Tic-Tac-Toe Game

A fully-featured console-based Tic-Tac-Toe game implemented in C# with comprehensive testing and performance optimization.

## Features

- **Two-Player Gameplay**: Complete Tic-Tac-Toe game with win/draw detection
- **Interactive Input**: Coordinate-based move input with validation
- **Visual Display**: Clear 3x3 grid display with player indicators
- **Game Restart**: Multiple game sessions with session management
- **Performance Optimized**: Sub-second response times for all operations
- **Comprehensive Testing**: 147 tests with 100% coverage

## Quick Start

### Prerequisites

- .NET 9.0 SDK or later
- Visual Studio 2022, VS Code, or JetBrains Rider

### Running the Game

```bash
# Clone the repository
git clone <repository-url>
cd xo_game

# Build the solution
dotnet build

# Run the game
dotnet run --project src/XOGame

# Run tests
dotnet test
```

### Game Controls

1. **Starting a Game**: The game will prompt for player names
2. **Making Moves**: Enter coordinates as `row,column` (e.g., `0,0` for top-left)
3. **Game Flow**: Players alternate turns until win or draw
4. **Restart**: Option to play again after each game

## Architecture

### Project Structure

```
src/
├── XOGame/                    # Main application
│   ├── Models/               # Domain models
│   ├── Services/             # Business logic
│   ├── Contracts/            # Interfaces
│   └── Program.cs            # Entry point
└── XOGame.Tests/             # Test suite
    ├── Unit/                 # Unit tests
    ├── Integration/          # Integration tests
    ├── Performance/          # Performance tests
    └── Helpers/              # Test utilities
```

### Key Components

- **GameService**: Core game logic and state management
- **ValidationService**: Input validation and error handling
- **DisplayService**: Console output and user interface
- **Models**: Game entities (GameBoard, Player, Move, GameState)

## Testing

The project includes comprehensive testing with 147 tests:

- **Unit Tests**: Individual component testing
- **Integration Tests**: End-to-end game flow testing
- **Performance Tests**: Response time validation

### Running Tests

```bash
# Run all tests
dotnet test

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run specific test categories
dotnet test --filter "Unit"
dotnet test --filter "Integration"
dotnet test --filter "Performance"
```

## Performance Requirements

- **Unit Tests**: <1ms execution time
- **Move Validation**: <100ms response time
- **Win Detection**: <50ms response time
- **Console Display**: <200ms update time

## Development

### Code Quality

- **TDD Approach**: Test-driven development with 100% test coverage
- **SOLID Principles**: Clean architecture with dependency injection
- **Performance First**: Optimized for sub-second response times
- **Error Handling**: Comprehensive error handling and logging

### Contributing

1. Follow the existing code style and architecture
2. Write tests for all new functionality
3. Ensure performance requirements are met
4. Update documentation as needed

## License

This project is licensed under the MIT License.
