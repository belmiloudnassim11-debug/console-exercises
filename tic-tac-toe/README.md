# Assignment 2 – Topic 16 – Tic-Tac-Toe

Two players share the console and take turns placing X and O on a 3×3 board. Enter a square number from 1 to 9. A player wins with three marks in a row, column, or diagonal. If every square is filled without a winner, the game ends in a draw. An invalid move leaves the turn with the same player.

| Class | Responsibility |
| --- | --- |
| Board | Stores the squares, validates placements, and checks for winning lines or a full board |
| Player | Stores the player's symbol |
| Game | Alternates turns and reports the result |

## Run from the repository root

- Python 3 — `python tic-tac-toe/main.py`
- C# with the .NET 8 SDK — `dotnet run --project tic-tac-toe/csharp`

## Try it

Enter each number on its own line.

| Moves | Result |
| --- | --- |
| 1, 4, 2, 5, 3 | X wins with the top row |
| 1, 2, 3, 5, 4, 8 | O wins with the middle column |
| 1, 2, 3, 5, 4, 6, 8, 7, 9 | Draw |
