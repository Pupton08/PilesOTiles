//Skeleton Program code for the AQA A Level Paper 1 Summer 2027 examination
//this code should be used in conjunction with the Preliminary Material
//written by the AQA Programmer Team
//developed in the Visual Studio Community Edition programming environment

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class TilesCS
{
    static void Main()
    {
        List<Pile> Board = new List<Pile>();
        List<Player> Players = new List<Player>();
        List<Tile> Discard = new List<Tile>();
        int TurnsSinceMatch = 0;
        int WhoseTurn = 0;
        int MaxScore = 10;
        const string FileExtension = ".txt";
        Console.Write("Enter filename to load or just press Enter to play the default game: ");
        string FileName = Console.ReadLine() + FileExtension;
        bool UseDataFromFile = false;
        if (FileName != FileExtension)
        {
            if (LoadGame(FileName, Board, Players, Discard, ref MaxScore, ref WhoseTurn, ref TurnsSinceMatch) == true)
            {
                UseDataFromFile = true;
            }
            else
            {
                Console.WriteLine("Setting up default game");
                UseDataFromFile = false;
            }
        }
        if (UseDataFromFile == false)
        {
            Players.Add(new Player("Player 1", 0));
            Players.Add(new Player("Player 2", 0));
            for (int Count = 1; Count <= 36; Count++)
            {
                Pile P = new Pile(3, 0);
                P.Add(new Tile('A', 1));
                P.Add(new Tile('B', 2));
                P.Add(new Tile('A', 1));
                Board.Add(P);
            }
        }
        Game ThisGame = new Game(Board, Players, Discard, WhoseTurn, MaxScore, TurnsSinceMatch);
        ThisGame.PlayGame();
        Console.ReadLine();
    }

    static bool LoadGame(string FileName, List<Pile> Board, List<Player> Players, List<Tile> Discard,
        ref int MaxScore, ref int WhoseTurn, ref int TurnsSinceMatch)
    {
        try
        {
            using (StreamReader MyStream = new StreamReader(FileName))
            {
                List<string> Items;
                string LineFromFile;
                int BoardSize, NoOfPlayers;
                LineFromFile = MyStream.ReadLine();
                BoardSize = Convert.ToInt32(LineFromFile);
                for (int i = 1; i <= BoardSize; i++)
                {
                    LineFromFile = MyStream.ReadLine();
                    Items = LineFromFile.Split(',').ToList();
                    int PileSize = Items.Count / 2;
                    Pile P = new Pile(PileSize, Convert.ToInt32(Items[0]));
                    for (int TileNo = Items.Count - 2; TileNo >= 0; TileNo -= 2)
                    {
                        P.Add(new Tile(Items[TileNo][0], Convert.ToInt32(Items[TileNo + 1])));
                    }
                    Board.Add(P);
                }
                LineFromFile = MyStream.ReadLine();
                NoOfPlayers = Convert.ToInt32(LineFromFile);
                for (int i = 1; i <= NoOfPlayers; i++)
                {
                    LineFromFile = MyStream.ReadLine();
                    Items = LineFromFile.Split(',').ToList();
                    Players.Add(new Player(Items[0], Convert.ToInt32(Items[1])));
                }
                LineFromFile = MyStream.ReadLine();
                Items = LineFromFile.Split(',').ToList();
                for (int i = 0; i < Items.Count - 1; i += 2)
                {
                    Discard.Add(new Tile(Items[i][0], Convert.ToInt32(Items[i + 1])));
                }
                LineFromFile = MyStream.ReadLine();
                MaxScore = Convert.ToInt32(LineFromFile);
                LineFromFile = MyStream.ReadLine();
                WhoseTurn = Convert.ToInt32(LineFromFile);
                LineFromFile = MyStream.ReadLine();
                TurnsSinceMatch = Convert.ToInt32(LineFromFile);
            }
        }
        catch
        {
            Console.WriteLine("File not loaded");
            return false;
        }
        return true;
    }
}

class Game
{
    private List<Pile> Board;
    private List<Player> Players;
    private List<Tile> Discard;
    private int WhoseTurn;
    private int MaxScore;
    private int TurnsSinceMatch;
    private bool GameOver;
    private int GridSize;

    public Game(List<Pile> B, List<Player> P, List<Tile> D, int WT, int MS, int TSM)
    {
        Board = B;
        Players = P;
        Discard = D;
        WhoseTurn = WT;
        MaxScore = MS;
        TurnsSinceMatch = TSM;
        GameOver = false;
        GridSize = (int)Math.Sqrt(Board.Count);
    }

    public void PlayGame()
    {
        while (GameOver == false)
        {
            string Choice = "";
            while (Choice != "T")
            {
                DisplayMenu();
                Choice = GetChoice();
                if (Choice == "B")
                {
                    DisplayBoard();
                }
                else if (Choice == "D")
                {
                    DisplayDiscard();   
                }
                else if (Choice == "S")
                {
                    DisplayScores();
                }
            }
            int Pile1 = ChoosePile(1);
            int Pile2;
            do
            {
                Pile2 = ChoosePile(2);
                if (Pile1 == Pile2)
                {
                    System.Console.WriteLine("You have already selected that tile, try again");
                }
            } while (Pile1 == Pile2);
            TurnsSinceMatch++;
            if (Board[Pile1].Empty() == false && Board[Pile2].Empty() == false)
            {
                if (Board[Pile1].GetSymbolOfTopTile() == Board[Pile2].GetSymbolOfTopTile())
                {
                    TurnsSinceMatch = 0;
                    Tile Tile1 = Board[Pile1].Remove();
                    Tile Tile2 = Board[Pile2].Remove();
                    Discard.Add(Tile1);
                    Discard.Add(Tile2);
                    int ScoreIncrease = 0;
                    ScoreIncrease += Tile1.GetPoints() + Tile2.GetPoints();
                    Players[WhoseTurn].ChangeScore(ScoreIncrease);
                    Console.WriteLine($"{Players[WhoseTurn].GetName()}, you had two matching {Tile1.GetSymbol()} tiles; your score has increased by {ScoreIncrease}");
                }
                else
                {
                    Console.WriteLine("You did not find a matching pair.");
                    Console.WriteLine($"The first pile you chose had a {Board[Pile1].GetSymbolOfTopTile()}");
                    Console.WriteLine($"The second pile you chose had a {Board[Pile2].GetSymbolOfTopTile()}");
                }
            }
            else
            {
                Console.WriteLine("You chose an empty pile");
            }

            Console.WriteLine();
            UpdateWhoseTurn();
            GameOver = MaxScoreReached() || NoMoreTilesLeft();
        }
        if (Players[0].GetScore() > Players[1].GetScore())
        {
            Console.WriteLine($"{Players[0].GetName()} has won!");
        }
        else if (Players[1].GetScore() > Players[0].GetScore())
        {
            Console.WriteLine($"{Players[1].GetName()} has won!");
        }
    }

    private void DisplayScores()
    {
        Console.WriteLine();
        foreach (Player P in Players)
        {
            Console.WriteLine($"{P.GetName()}: has a score of {P.GetScore()}");
        }
        Console.WriteLine();
    }

    private void DisplayMenu()
    {
        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine("MENU");
        Console.WriteLine("B. Display the board");
        Console.WriteLine("D. Display the discard");
        Console.WriteLine("T. Take turn");
        Console.WriteLine("S. Display scores");
        Console.WriteLine();
    }

    private string GetChoice()
    {
        string Choice = "";
        Console.Write($"{Players[WhoseTurn].GetName()}, enter your choice: ");
        Choice = Console.ReadLine();
        return Choice;
    }

    private void DisplayBoard()
    {
        for (int y = GridSize; y >= 1; y--)
        {
            Console.Write($"{y}|");
            for (int x = 1; x <= GridSize; x++)
            {
                Console.Write(Board[GetIndex(x, y)].GetNumberOfTiles());
            }
            Console.WriteLine();
        }
        Console.Write("  ");
        for (int x = 1; x <= GridSize; x++)
        {
            Console.Write("-");
        }
        Console.WriteLine();
        Console.Write("  ");
        for (int x = 1; x <= GridSize; x++)
        {
            Console.Write(x);
        }
        Console.WriteLine();
    }

    private void DisplayDiscard()
    {
        Console.WriteLine();
        Console.WriteLine();
        Console.Write("Discard: ");
        if (Discard.Count == 0)
        {
            Console.WriteLine("Empty");
        }
        else
        {
            Console.Write(Discard[0].GetSymbol());
            int Count = 1;
            while (Count < Discard.Count)
            {
                Console.Write($", {Discard[Count].GetSymbol()}");
                Count++;
            }
        }
        Console.WriteLine();
        Console.WriteLine();
    }

    private int ChoosePile(int n)
    {
        int x = 0, y = 0;
        while(x > GridSize || x < 1 || y < 1 || y > GridSize || Board[GetIndex(x,y)].Empty())
        {
            if (n == 1)
            {
                Console.Write("Enter x coord for first pile: ");
            }
            else if (n == 2)
            {
                Console.Write("Enter x coord for second pile: ");
            }
            x = Convert.ToInt32(Console.ReadLine());
            if (n == 1)
            {
                Console.Write("Enter y coord for first pile");
            }
            else if (n == 2)
            {
                Console.Write("Enter y coord for second pile");
            }
            y = Convert.ToInt32(Console.ReadLine());
            System.Console.WriteLine($"You have choosen tile: ({x},{y})");

        }
        return GetIndex(x, y);
    }

    private int GetIndex(int x, int y)
    {
        return x - 1 + ((y - 1) * GridSize);
    }

    private void UpdateWhoseTurn()
    {
        WhoseTurn = (WhoseTurn + 1) % Players.Count;
    }

    private bool NoMoreTilesLeft()
    {
        foreach (Pile P in Board)
        {
            if (P.Empty() == false)
            {
                return false;
            }
        }
        return true;
    }

    private bool MaxScoreReached()
    {
        foreach (Player P in Players)
        {
            if (P.GetScore() >= MaxScore)
            {
                return true;
            }
        }
        return false;
    }
}

class Tile
{
    protected char Symbol;
    protected int Points;

    public Tile(char S, int P)
    {
        Symbol = S;
        Points = P;
    }

    public virtual int GetPoints()
    {
        return Points;
    }

    public virtual char GetSymbol()
    {
        return Symbol;
    }
}

class Player
{
    protected string Name;
    protected int Score;

    public Player(string N, int S)
    {
        Name = N;
        Score = S;
    }

    public virtual int GetScore()
    {
        return Score;
    }

    public virtual string GetName()
    {
        return Name;
    }

    public virtual void ChangeScore(int Change)
    {
        Score += Change;
    }
}

class Pile
{
    protected List<Tile> Tiles;
    protected int Max;
    protected int Bonus;

    public Pile(int M, int B)
    {
        Tiles = new List<Tile>();
        Max = M;
        Bonus = B;
    }

    public virtual void Add(Tile T)
    {
        if (Tiles.Count < Max)
        {
            Tiles.Insert(0, T);
        }
    }

    public virtual char GetSymbolOfTopTile()
    {
        return Tiles[0].GetSymbol();
    }

    public virtual Tile Remove()
    {
        Tile Temp = Tiles[0];
        Tiles.RemoveAt(0);
        return Temp;
    }

    public virtual bool Empty()
    {
        if (Tiles.Count == 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public virtual int GetNumberOfTiles()
    {
        return Tiles.Count;
    }
}
