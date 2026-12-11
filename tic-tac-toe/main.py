from abc import ABC, abstractmethod


WINNING_LINES = (
    (0, 1, 2), (3, 4, 5), (6, 7, 8),
    (0, 3, 6), (1, 4, 7), (2, 5, 8),
    (0, 4, 8), (2, 4, 6),
)


class Board:
    def __init__(self, board_id):
        self._id = board_id
        self._cells = [""] * 9

    @property
    def id(self):
        return self._id

    def empty_positions(self):
        return [index + 1 for index, cell in enumerate(self._cells) if not cell]

    def display(self):
        for start in range(0, 9, 3):
            print(" | ".join(
                self._cells[index] or str(index + 1)
                for index in range(start, start + 3)
            ))

    def place(self, position, symbol):
        if not 1 <= position <= 9 or self._cells[position - 1]:
            return False
        self._cells[position - 1] = symbol
        return True

    def has_won(self, symbol):
        return any(all(self._cells[index] == symbol for index in line)
                   for line in WINNING_LINES)

    def is_full(self):
        return all(self._cells)


class Player(ABC):
    def __init__(self, player_id, symbol):
        self._id = player_id
        self._symbol = symbol

    @property
    def id(self):
        return self._id

    @property
    def symbol(self):
        return self._symbol

    @abstractmethod
    def choose_move(self, board):
        pass


class HumanPlayer(Player):
    def choose_move(self, board):
        while True:
            try:
                return int(input(f"Player {self.symbol}, choose a square (1-9): "))
            except ValueError:
                print("Enter a number from 1 to 9.")


class ComputerPlayer(Player):
    def choose_move(self, board):
        empty = board.empty_positions()
        position = 5 if 5 in empty else empty[0]
        print(f"Computer {self.symbol} chooses {position}.")
        return position


class Game:
    def __init__(self, game_id, first, second):
        self._id = game_id
        self._board = Board(f"{game_id}-board")
        self._players = (first, second)

    @property
    def id(self):
        return self._id

    def play(self):
        current = 0
        print(f"Game {self.id} | Board {self._board.id}")
        while True:
            self._board.display()
            player = self._players[current]
            position = player.choose_move(self._board)

            if not self._board.place(position, player.symbol):
                print("Choose an empty square from 1 to 9.")
                continue

            if self._board.has_won(player.symbol):
                self._board.display()
                print(f"Player {player.symbol} wins!")
                return

            if self._board.is_full():
                self._board.display()
                print("It's a draw!")
                return

            current = 1 - current


if __name__ == "__main__":
    try:
        mode = ""
        while mode not in ("1", "2"):
            mode = input("1. Two players | 2. Play the computer: ").strip()
        opponent = HumanPlayer("P2", "O") if mode == "1" else ComputerPlayer("P2", "O")
        Game("G1", HumanPlayer("P1", "X"), opponent).play()
    except EOFError:
        pass
