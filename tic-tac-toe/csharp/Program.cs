using System;

class Board
{
    private readonly char[] cells = new char[9];
    private static readonly int[,] WinningLines = {
        { 0, 1, 2 }, { 3, 4, 5 }, { 6, 7, 8 },
        { 0, 3, 6 }, { 1, 4, 7 }, { 2, 5, 8 },
        { 0, 4, 8 }, { 2, 4, 6 }
    };

    public void Display()
    {
        for (int start = 0; start < cells.Length; start += 3)
            Console.WriteLine("{0} | {1} | {2}", Label(start), Label(start + 1), Label(start + 2));
    }

    private char Label(int index)
    {
        return cells[index] == '\0' ? (char)('1' + index) : cells[index];
    }

    public bool Place(int position, char symbol)
    {
        if (position < 1 || position > 9 || cells[position - 1] != '\0')
            return false;
        cells[position - 1] = symbol;
        return true;
    }

    public bool HasWon(char symbol)
    {
        for (int line = 0; line < WinningLines.GetLength(0); line++)
        {
            if (cells[WinningLines[line, 0]] == symbol
                && cells[WinningLines[line, 1]] == symbol
                && cells[WinningLines[line, 2]] == symbol)
                return true;
        }
        return false;
    }

    public bool IsFull()
    {
        return Array.IndexOf(cells, '\0') == -1;
    }
}

class Player
{
    public char Symbol { get; private set; }

    public Player(char symbol)
    {
        Symbol = symbol;
    }
}

class Game
{
    private readonly Board board = new Board();
    private readonly Player[] players = { new Player('X'), new Player('O') };

    public void Play()
    {
        int current = 0;
        while (true)
        {
            board.Display();
            Player player = players[current];
            Console.Write("Player {0}, choose a square (1-9): ", player.Symbol);
            string input = Console.ReadLine();
            if (input == null)
                return;

            int position;
            if (!int.TryParse(input, out position))
            {
                Console.WriteLine("Enter a number from 1 to 9.");
                continue;
            }

            if (!board.Place(position, player.Symbol))
            {
                Console.WriteLine("Choose an empty square from 1 to 9.");
                continue;
            }

            if (board.HasWon(player.Symbol))
            {
                board.Display();
                Console.WriteLine("Player {0} wins!", player.Symbol);
                return;
            }

            if (board.IsFull())
            {
                board.Display();
                Console.WriteLine("It's a draw!");
                return;
            }

            current = 1 - current;
        }
    }

    static void Main()
    {
        new Game().Play();
    }
}
