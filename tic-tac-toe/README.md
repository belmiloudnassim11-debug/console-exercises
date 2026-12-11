# Assignment 2 – Topic 16 – Tic-Tac-Toe

Play a 3×3 console game against a second person or a computer. Choose squares 1–9. Three marks in a line win, and a full board without a winning line is a draw. Invalid moves leave the turn with the same player.

## Classes

| Class | Responsibility | Main properties and methods |
| --- | --- | --- |
| Board | Stores the squares and enforces placement rules | ID, place, display, empty positions, has won, is full |
| Player | Defines the shared player contract | ID, symbol, choose move |
| HumanPlayer | Reads the player's move from the console | Inherited ID and symbol, choose move |
| ComputerPlayer | Picks the center if available or the first open square | Inherited ID and symbol, choose move |
| Game | Coordinates turns and checks the outcome | ID, board, players, play |

## Relationships

- **Composition.** The Game constructor creates its own Board and derives the Board ID from the Game ID.
- **Aggregation through a collection.** Game receives two Player objects through its constructor and keeps them in an ordered collection.
- **Method parameter.** Game passes its Board to each player's move method so a ComputerPlayer can query the available squares.
- **Inheritance.** HumanPlayer and ComputerPlayer are both kinds of Player.

## Four OOP principles

- **Encapsulation.** Board keeps its square storage internal and changes it through validated placement. The list of open positions is computed separately. IDs and symbols are set by constructors and exposed as read-only to callers.
- **Inheritance.** Both concrete player types inherit identifiers and symbols from Player.
- **Polymorphism.** Game calls the same move method on each Player. The human implementation reads input, while the computer uses the board to select a square.
- **Abstraction.** Python uses an abstract base class and C# uses an abstract class. Each requires concrete players to implement the move method.

## Run from the repository root

- Python 3 — `python tic-tac-toe/main.py`
- C# with the .NET 8 SDK — `dotnet run --project tic-tac-toe/csharp`

## Sample runs

Enter the mode and each move on its own line. The programs create sample objects with IDs G1, G1-board, P1 and P2.

| Mode | Moves | Result |
| --- | --- | --- |
| 1 | 1, 4, 2, 5, 3 | X wins with the top row |
| 1 | 1, 2, 3, 5, 4, 6, 8, 7, 9 | Draw |
| 2 | 1, 9, 7, 8 | The computer plays 5, 2 and 3. X wins with the bottom row. |

AI assisted with the class design, implementation and testing.
