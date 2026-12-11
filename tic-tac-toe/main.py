WINNING_LINES = (
    (0, 1, 2), (3, 4, 5), (6, 7, 8),
    (0, 3, 6), (1, 4, 7), (2, 5, 8),
    (0, 4, 8), (2, 4, 6),
)


class Board:
    def __init__(self):
        self.cells = [""] * 9

    def display(self):
        for start in range(0, 9, 3):
            print(" | ".join(
                self.cells[index] or str(index + 1)
                for index in range(start, start + 3)
            ))

    def place(self, position, symbol):
        if not 1 <= position <= 9 or self.cells[position - 1]:
            return False
        self.cells[position - 1] = symbol
        return True

    def has_won(self, symbol):
        return any(all(self.cells[index] == symbol for index in line)
                   for line in WINNING_LINES)

    def is_full(self):
        return all(self.cells)


class Player:
    def __init__(self, symbol):
        self.symbol = symbol


class Game:
    def __init__(self):
        self.board = Board()
        self.players = (Player("X"), Player("O"))

    def play(self):
        current = 0
        while True:
            self.board.display()
            player = self.players[current]
            try:
                position = int(input(f"Player {player.symbol}, choose a square (1-9): "))
            except ValueError:
                print("Enter a number from 1 to 9.")
                continue

            if not self.board.place(position, player.symbol):
                print("Choose an empty square from 1 to 9.")
                continue

            if self.board.has_won(player.symbol):
                self.board.display()
                print(f"Player {player.symbol} wins!")
                return

            if self.board.is_full():
                self.board.display()
                print("It's a draw!")
                return

            current = 1 - current


if __name__ == "__main__":
    try:
        Game().play()
    except EOFError:
        pass
