using System;
using System.Collections.Generic;
using System.IO;

class Board
{
    private readonly char[] cells = new char[9];
    private static readonly int[,] WinningLines = {
        { 0, 1, 2 }, { 3, 4, 5 }, { 6, 7, 8 },
        { 0, 3, 6 }, { 1, 4, 7 }, { 2, 5, 8 },
        { 0, 4, 8 }, { 2, 4, 6 }
    };

    public string Id { get; private set; }

    public Board(string id)
    {
        Id = id;
    }

    public List<int> EmptyPositions()
    {
        var positions = new List<int>();
        for (int index = 0; index < cells.Length; index++)
        {
            if (cells[index] == '\0')
                positions.Add(index + 1);
        }
        return positions;
    }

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

abstract class Player
{
    public string Id { get; private set; }
    public char Symbol { get; private set; }

    protected Player(string id, char symbol)
    {
        Id = id;
        Symbol = symbol;
    }

    public abstract int ChooseMove(Board board);
}

class HumanPlayer : Player
{
    public HumanPlayer(string id, char symbol) : base(id, symbol) { }

    public override int ChooseMove(Board board)
    {
        while (true)
        {
            Console.Write("Player {0}, choose a square (1-9): ", Symbol);
            string input = Console.ReadLine();
            if (input == null)
                throw new EndOfStreamException();

            int position;
            if (int.TryParse(input, out position))
                return position;

            Console.WriteLine("Enter a number from 1 to 9.");
        }
    }
}

class ComputerPlayer : Player
{
    public ComputerPlayer(string id, char symbol) : base(id, symbol) { }

    public override int ChooseMove(Board board)
    {
        List<int> empty = board.EmptyPositions();
        int position = empty.Contains(5) ? 5 : empty[0];
        Console.WriteLine("Computer {0} chooses {1}.", Symbol, position);
        return position;
    }
}

class Game
{
    private readonly Board board;
    private readonly Player[] players;
    public string Id { get; private set; }

    public Game(string id, Player first, Player second)
    {
        Id = id;
        board = new Board(id + "-board");
        players = new Player[] { first, second };
    }

    public void Play()
    {
        int current = 0;
        Console.WriteLine("Game {0} | Board {1}", Id, board.Id);
        while (true)
        {
            board.Display();
            Player player = players[current];
            int position = player.ChooseMove(board);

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
        string mode;
        do
        {
            Console.Write("1. Two players | 2. Play the computer: ");
            string input = Console.ReadLine();
            if (input == null)
                return;
            mode = input.Trim();
        } while (mode != "1" && mode != "2");

        Player opponent = mode == "1"
            ? (Player)new HumanPlayer("P2", 'O')
            : new ComputerPlayer("P2", 'O');
        try
        {
            new Game("G1", new HumanPlayer("P1", 'X'), opponent).Play();
        }
        catch (EndOfStreamException)
        {
        }
    }
}
