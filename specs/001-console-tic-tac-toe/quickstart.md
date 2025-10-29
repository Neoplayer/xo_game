# Quick Start: Console Tic-Tac-Toe Game

**Feature**: Console Tic-Tac-Toe Game  
**Date**: 2025-01-27  
**Phase**: 1 - Design & Contracts

## Prerequisites

- .NET 9.0 SDK or later
- Visual Studio 2022, VS Code, or JetBrains Rider
- Git (for version control)

## Project Setup

### 1. Create Solution Structure

```bash
# Create solution
dotnet new sln -n XOGame

# Create main project with .NET 9.0
dotnet new console -n XOGame -o src/XOGame --framework net9.0

# Create test project with .NET 9.0
dotnet new xunit -n XOGame.Tests -o src/XOGame.Tests --framework net9.0

# Add projects to solution
dotnet sln add src/XOGame/XOGame.csproj
dotnet sln add src/XOGame.Tests/XOGame.Tests.csproj

# Add test project reference
dotnet add src/XOGame.Tests/XOGame.Tests.csproj reference src/XOGame/XOGame.csproj
```

### 2. Install Dependencies

```bash
# Navigate to test project
cd src/XOGame.Tests

# Install XUnit performance testing
dotnet add package Microsoft.Extensions.DependencyInjection
dotnet add package Microsoft.Extensions.Hosting
```

### 3. Configure EditorConfig

Create `.editorconfig` in project root:

```ini
root = true

[*.cs]
indent_style = space
indent_size = 4
end_of_line = crlf
charset = utf-8
trim_trailing_whitespace = true
insert_final_newline = true

# C# formatting rules
csharp_new_line_before_open_brace = all
csharp_new_line_before_else = true
csharp_new_line_before_catch = true
csharp_new_line_before_finally = true
csharp_new_line_before_members_in_object_initializers = true
csharp_new_line_before_members_in_anonymous_types = true
csharp_new_line_between_query_expression_clauses = true
```

## Development Workflow

### 1. TDD Development Cycle

```bash
# Run tests (should fail initially)
dotnet test

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run specific test
dotnet test --filter "GameBoardTests"

# Run performance tests
dotnet test --filter "Performance"
```

### 2. Project Structure

```
src/
├── XOGame/
│   ├── Models/
│   │   ├── GameBoard.cs
│   │   ├── Player.cs
│   │   ├── Move.cs
│   │   └── GameState.cs
│   ├── Services/
│   │   ├── GameService.cs
│   │   ├── ValidationService.cs
│   │   └── DisplayService.cs
│   ├── Contracts/
│   │   ├── IGameService.cs
│   │   ├── IValidationService.cs
│   │   ├── IDisplayService.cs
│   │   └── IConsole.cs
│   ├── Program.cs
│   └── XOGame.csproj
└── XOGame.Tests/
    ├── Unit/
    │   ├── GameBoardTests.cs
    │   ├── GameServiceTests.cs
    │   ├── ValidationServiceTests.cs
    │   └── DisplayServiceTests.cs
    ├── Integration/
    │   └── GameFlowTests.cs
    └── XOGame.Tests.csproj
```

## Implementation Order

### Phase 1: Core Models (TDD)
1. **GameBoard** - 3x3 grid with move placement
2. **Player** - Player entity with symbol and name
3. **Move** - Move entity with coordinates and validation
4. **GameState** - Game state management

### Phase 2: Services (TDD)
1. **ValidationService** - Move validation logic
2. **GameService** - Game flow and win detection
3. **DisplayService** - Console output formatting

### Phase 3: Integration
1. **Program.cs** - Main application entry point
2. **Dependency Injection** - Service composition
3. **Error Handling** - User input validation

## Testing Strategy

### Unit Tests (90%+ Coverage)
- Test each model in isolation
- Test each service method independently
- Mock external dependencies (IConsole)
- Use data-driven tests for edge cases

### Integration Tests
- Test complete game flows
- Test user input scenarios
- Test error handling paths

### Performance Tests
- Validate <1ms unit test execution
- Validate <100ms move validation
- Validate <50ms win detection

## Key Implementation Patterns

### 1. Dependency Injection

```csharp
// Program.cs
var services = new ServiceCollection()
    .AddSingleton<IConsole, ConsoleWrapper>()
    .AddSingleton<IValidationService, ValidationService>()
    .AddSingleton<IGameService, GameService>()
    .AddSingleton<IDisplayService, DisplayService>()
    .BuildServiceProvider();
```

### 2. TDD Test Structure

```csharp
[Fact]
public void GameBoard_PlaceMove_ValidMove_ShouldSucceed()
{
    // Arrange
    var board = new GameBoard();
    
    // Act
    board.PlaceMove(0, 0, 'X');
    
    // Assert
    Assert.Equal('X', board.GetSymbol(0, 0));
}
```

### 3. Performance Testing

```csharp
[Fact]
public void GameService_MakeMove_Performance_ShouldBeUnder100ms()
{
    // Arrange
    var service = new GameService();
    service.StartGame("Player1", "Player2");
    
    // Act & Assert
    var stopwatch = Stopwatch.StartNew();
    var result = service.MakeMove(0, 0);
    stopwatch.Stop();
    
    Assert.True(stopwatch.ElapsedMilliseconds < 100);
}
```

## Running the Application

```bash
# Build and run
dotnet run --project src/XOGame

# Run with specific configuration
dotnet run --project src/XOGame --configuration Release
```

## Expected Game Flow

1. **Welcome Message** - Display game title and instructions
2. **Player Setup** - Get player names
3. **Game Loop** - Alternate moves until win/draw
4. **Result Display** - Show winner or draw
5. **Play Again** - Option to restart or exit

## Performance Benchmarks

- **Application Startup**: <2 seconds
- **Unit Test Suite**: <5 seconds
- **Move Validation**: <100ms
- **Win Detection**: <50ms
- **Console Display**: <200ms
- **Individual Unit Test**: <1ms

## Code Quality Gates

- All tests must pass
- Code coverage ≥90%
- No linting errors
- Performance benchmarks must not regress
- All code must be reviewed

## Next Steps

1. Implement models following TDD
2. Implement services with dependency injection
3. Create integration tests
4. Add performance benchmarks
5. Implement console interface
6. Add error handling and validation
