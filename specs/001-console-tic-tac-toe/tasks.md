# Tasks: Console Tic-Tac-Toe Game

**Input**: Design documents from `/specs/001-console-tic-tac-toe/`
**Prerequisites**: plan.md (required), spec.md (required for user stories), research.md, data-model.md, contracts/

**Tests**: Tests are MANDATORY - TDD approach is required with 90%+ coverage

**Organization**: Tasks are grouped by user story to enable independent implementation and testing of each story.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (e.g., US1, US2, US3)
- Include exact file paths in descriptions

## Path Conventions

- **Single project**: `src/`, `tests/` at repository root
- Paths shown below assume single project structure per plan.md

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Project initialization and basic structure

- [x] T001 Create solution structure per implementation plan in src/
- [x] T002 Initialize .NET 9.0 console project with XUnit testing framework
- [x] T003 [P] Configure EditorConfig for C# code style and formatting
- [x] T004 [P] Setup dependency injection container with Microsoft.Extensions.DependencyInjection
- [x] T005 [P] Create project structure with Models/, Services/, Contracts/ folders
- [x] T006 [P] Configure performance testing with Stopwatch and benchmarking

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Core infrastructure that MUST be complete before ANY user story can be implemented

**⚠️ CRITICAL**: No user story work can begin until this phase is complete

- [x] T007 Create base models (GameBoard, Player, Move, GameState) in src/XOGame/Models/
- [x] T008 [P] Implement contract interfaces (IConsole, IGameService, IValidationService, IDisplayService) in src/XOGame/Contracts/
- [x] T009 [P] Setup console abstraction for testability in src/XOGame/Services/ConsoleWrapper.cs
- [x] T010 Create base test infrastructure with XUnit in src/XOGame.Tests/
- [x] T011 [P] Configure performance benchmarking framework for <1ms unit tests
- [x] T012 Setup error handling and logging infrastructure
- [x] T013 Configure environment and dependency injection in Program.cs

**Checkpoint**: Foundation ready - user story implementation can now begin in parallel

---

## Phase 3: User Story 1 - Play Complete Tic-Tac-Toe Game (Priority: P1) 🎯 MVP

**Goal**: Two players can play a complete game of Tic-Tac-Toe from start to finish, with one player winning or the game ending in a draw.

**Independent Test**: Can be fully tested by having two players complete a full game session and delivers the core entertainment value of the Tic-Tac-Toe game.

### Tests for User Story 1 (MANDATORY - TDD approach) ⚠️

> **CRITICAL: Write these tests FIRST, ensure they FAIL before implementation. TDD is NON-NEGOTIABLE.**

- [x] T014 [P] [US1] Unit test for GameBoard model in src/XOGame.Tests/Unit/GameBoardTests.cs (MUST execute <1ms)
- [x] T015 [P] [US1] Unit test for Player model in src/XOGame.Tests/Unit/PlayerTests.cs (MUST execute <1ms)
- [x] T016 [P] [US1] Unit test for Move model in src/XOGame.Tests/Unit/MoveTests.cs (MUST execute <1ms)
- [x] T017 [P] [US1] Unit test for GameState model in src/XOGame.Tests/Unit/GameStateTests.cs (MUST execute <1ms)
- [x] T018 [P] [US1] Performance benchmark for game initialization in src/XOGame.Tests/Performance/GameInitializationTests.cs
- [x] T019 [P] [US1] Performance benchmark for move processing in src/XOGame.Tests/Performance/MoveProcessingTests.cs
- [x] T020 [P] [US1] Performance benchmark for win detection in src/XOGame.Tests/Performance/WinDetectionTests.cs
- [x] T021 [P] [US1] Integration test for complete game flow in src/XOGame.Tests/Integration/GameFlowTests.cs

### Implementation for User Story 1

- [x] T022 [P] [US1] Implement GameBoard model in src/XOGame/Models/GameBoard.cs
- [x] T023 [P] [US1] Implement Player model in src/XOGame/Models/Player.cs
- [x] T024 [P] [US1] Implement Move model in src/XOGame/Models/Move.cs
- [x] T025 [P] [US1] Implement GameState model in src/XOGame/Models/GameState.cs
- [x] T026 [US1] Implement GameService in src/XOGame/Services/GameService.cs (depends on T022-T025)
- [x] T027 [US1] Implement win condition detection logic in GameService
- [x] T028 [US1] Implement draw condition detection logic in GameService
- [x] T029 [US1] Add game state management and player switching
- [x] T030 [US1] Performance optimization for <100ms move validation
- [x] T031 [US1] Performance optimization for <50ms win detection

**Checkpoint**: At this point, User Story 1 should be fully functional and testable independently

---

## Phase 4: User Story 2 - Interactive Move Input (Priority: P1)

**Goal**: Players can input their moves through the console interface by specifying row and column coordinates.

**Independent Test**: Can be fully tested by having a player make valid and invalid moves and observing the system's response to each input type.

### Tests for User Story 2 (MANDATORY - TDD approach) ⚠️

> **CRITICAL: Write these tests FIRST, ensure they FAIL before implementation. TDD is NON-NEGOTIABLE.**

- [x] T032 [P] [US2] Unit test for ValidationService in src/XOGame.Tests/Unit/ValidationServiceTests.cs (MUST execute <1ms)
- [x] T033 [P] [US2] Unit test for coordinate validation in src/XOGame.Tests/Unit/CoordinateValidationTests.cs (MUST execute <1ms)
- [x] T034 [P] [US2] Unit test for move validation in src/XOGame.Tests/Unit/MoveValidationTests.cs (MUST execute <1ms)
- [x] T035 [P] [US2] Performance benchmark for input validation in src/XOGame.Tests/Performance/InputValidationTests.cs
- [x] T036 [P] [US2] Integration test for user input scenarios in src/XOGame.Tests/Integration/InputScenariosTests.cs

### Implementation for User Story 2

- [x] T037 [P] [US2] Implement ValidationService in src/XOGame/Services/ValidationService.cs
- [x] T038 [US2] Implement coordinate range validation (1-3 for user input, 0-2 for internal)
- [x] T039 [US2] Implement occupied cell validation
- [x] T040 [US2] Implement game state validation for move attempts
- [x] T041 [US2] Add comprehensive error handling for invalid input
- [x] T042 [US2] Performance optimization for <100ms validation response

**Checkpoint**: At this point, User Stories 1 AND 2 should both work independently

---

## Phase 5: User Story 3 - Visual Game Board Display (Priority: P2)

**Goal**: Players can see the current state of the game board displayed in the console with clear visual representation of moves.

**Independent Test**: Can be fully tested by displaying various board states and verifying the visual representation accurately reflects the game state.

### Tests for User Story 3 (MANDATORY - TDD approach) ⚠️

> **CRITICAL: Write these tests FIRST, ensure they FAIL before implementation. TDD is NON-NEGOTIABLE.**

- [x] T043 [P] [US3] Unit test for DisplayService in src/XOGame.Tests/Unit/DisplayServiceTests.cs (MUST execute <1ms)
- [x] T044 [P] [US3] Unit test for board display formatting in src/XOGame.Tests/Unit/BoardDisplayTests.cs (MUST execute <1ms)
- [x] T045 [P] [US3] Performance benchmark for console display in src/XOGame.Tests/Performance/DisplayPerformanceTests.cs
- [x] T046 [P] [US3] Integration test for display scenarios in src/XOGame.Tests/Integration/DisplayScenariosTests.cs

### Implementation for User Story 3

- [x] T047 [P] [US3] Implement DisplayService in src/XOGame/Services/DisplayService.cs
- [x] T048 [US3] Implement board display with 3x3 grid formatting
- [x] T049 [US3] Implement current player turn display
- [x] T050 [US3] Implement game result display (winner/draw)
- [x] T051 [US3] Add console color formatting for better UX
- [x] T052 [US3] Performance optimization for <200ms display updates

**Checkpoint**: All user stories should now be independently functional

---

## Phase 6: User Story 4 - Game Restart and Multiple Rounds (Priority: P3)

**Goal**: Players can play multiple games in a session and restart after each game ends.

**Independent Test**: Can be fully tested by completing a game and verifying the restart functionality works correctly.

### Tests for User Story 4 (MANDATORY - TDD approach) ⚠️

> **CRITICAL: Write these tests FIRST, ensure they FAIL before implementation. TDD is NON-NEGOTIABLE.**

- [x] T053 [P] [US4] Unit test for game restart functionality in src/XOGame.Tests/Unit/GameRestartTests.cs (MUST execute <1ms)
- [x] T054 [P] [US4] Unit test for multiple game sessions in src/XOGame.Tests/Unit/MultipleGamesTests.cs (MUST execute <1ms)
- [x] T055 [P] [US4] Integration test for restart scenarios in src/XOGame.Tests/Integration/RestartScenariosTests.cs

### Implementation for User Story 4

- [x] T056 [P] [US4] Implement game restart logic in GameService
- [x] T057 [US4] Implement play again prompt in DisplayService
- [x] T058 [US4] Implement graceful exit functionality
- [x] T059 [US4] Add session management for multiple games
- [x] T060 [US4] Performance optimization for restart operations

**Checkpoint**: All user stories should now be independently functional

---

## Phase 7: Polish & Cross-Cutting Concerns

**Purpose**: Improvements that affect multiple user stories

- [x] T061 [P] Documentation updates in docs/
- [x] T062 Code cleanup and refactoring (SOLID principles)
- [x] T063 [P] Performance optimization across all stories
- [x] T064 [P] Performance benchmarking and profiling
- [x] T065 [P] Unit test coverage verification (≥90%)
- [x] T066 [P] Performance regression testing
- [x] T067 Security hardening
- [x] T068 Run quickstart.md validation
- [x] T069 Code quality review and technical debt elimination
- [x] T070 [P] Final integration testing of complete game flow
- [x] T071 [P] Performance validation against all requirements (<1ms tests, <100ms validation, <50ms win detection, <200ms display)

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies - can start immediately
- **Foundational (Phase 2)**: Depends on Setup completion - BLOCKS all user stories
- **User Stories (Phase 3+)**: All depend on Foundational phase completion
  - User stories can then proceed in parallel (if staffed)
  - Or sequentially in priority order (P1 → P2 → P3)
- **Polish (Final Phase)**: Depends on all desired user stories being complete

### User Story Dependencies

- **User Story 1 (P1)**: Can start after Foundational (Phase 2) - No dependencies on other stories
- **User Story 2 (P1)**: Can start after Foundational (Phase 2) - May integrate with US1 but should be independently testable
- **User Story 3 (P2)**: Can start after Foundational (Phase 2) - May integrate with US1/US2 but should be independently testable
- **User Story 4 (P3)**: Can start after Foundational (Phase 2) - May integrate with previous stories but should be independently testable

### Within Each User Story

- Tests (if included) MUST be written and FAIL before implementation
- Models before services
- Services before endpoints
- Core implementation before integration
- Story complete before moving to next priority

### Parallel Opportunities

- All Setup tasks marked [P] can run in parallel
- All Foundational tasks marked [P] can run in parallel (within Phase 2)
- Once Foundational phase completes, all user stories can start in parallel (if team capacity allows)
- All tests for a user story marked [P] can run in parallel
- Models within a story marked [P] can run in parallel
- Different user stories can be worked on in parallel by different team members

---

## Parallel Example: User Story 1

```bash
# Launch all tests for User Story 1 together:
Task: "Unit test for GameBoard model in src/XOGame.Tests/Unit/GameBoardTests.cs"
Task: "Unit test for Player model in src/XOGame.Tests/Unit/PlayerTests.cs"
Task: "Unit test for Move model in src/XOGame.Tests/Unit/MoveTests.cs"
Task: "Unit test for GameState model in src/XOGame.Tests/Unit/GameStateTests.cs"

# Launch all models for User Story 1 together:
Task: "Implement GameBoard model in src/XOGame/Models/GameBoard.cs"
Task: "Implement Player model in src/XOGame/Models/Player.cs"
Task: "Implement Move model in src/XOGame/Models/Move.cs"
Task: "Implement GameState model in src/XOGame/Models/GameState.cs"
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1: Setup
2. Complete Phase 2: Foundational (CRITICAL - blocks all stories)
3. Complete Phase 3: User Story 1
4. **STOP and VALIDATE**: Test User Story 1 independently
5. Deploy/demo if ready

### Incremental Delivery

1. Complete Setup + Foundational → Foundation ready
2. Add User Story 1 → Test independently → Deploy/Demo (MVP!)
3. Add User Story 2 → Test independently → Deploy/Demo
4. Add User Story 3 → Test independently → Deploy/Demo
5. Add User Story 4 → Test independently → Deploy/Demo
6. Each story adds value without breaking previous stories

### Parallel Team Strategy

With multiple developers:

1. Team completes Setup + Foundational together
2. Once Foundational is done:
   - Developer A: User Story 1
   - Developer B: User Story 2
   - Developer C: User Story 3
   - Developer D: User Story 4
3. Stories complete and integrate independently

---

## Notes

- [P] tasks = different files, no dependencies
- [Story] label maps task to specific user story for traceability
- Each user story should be independently completable and testable
- **TDD MANDATORY**: Write tests FIRST, ensure they FAIL, then implement
- **Performance Critical**: All unit tests MUST execute <1ms each
- **Coverage Required**: Unit test coverage MUST be ≥90%
- Commit after each task or logical group
- Stop at any checkpoint to validate story independently
- Performance benchmarks MUST be included for critical paths
- Avoid: vague tasks, same file conflicts, cross-story dependencies that break independence
- Regular refactoring and performance optimization is mandatory
