namespace lesson8;

class Program
{
    static void Main()
    {
        // Game game = new Game();
        // game.Start();
        Menu menu = new Menu();
        menu.Start();
    }
}





class Menu
{
    string SelectGame()
    {

        string[] Options =
        {
            "Go to finish",
        };

        string selectedGame = "";

        int selectedOption = 0;

        bool IsSelecting = true;

        while (IsSelecting)
        {
            System.Console.WriteLine("Виберіть гру:");

            for (int i = 0; i < Options.Length; i++)
            {
                if (i == selectedOption)
                {
                    System.Console.WriteLine(">" + Options[i]);
                }
                else
                {
                    System.Console.WriteLine(Options[i]);
                }
            }
            ConsoleKeyInfo letter = Console.ReadKey(true);

            switch (letter.Key)
            {
                case ConsoleKey.W:
                    if (selectedOption > 0)
                    {
                        selectedOption--;

                    }
                    Console.Clear();
                    break;

                case ConsoleKey.S:
                    if (selectedOption < Options.Length - 1)
                    {
                        selectedOption++;

                    }
                    Console.Clear();
                    break;
                case ConsoleKey.Enter:
                    IsSelecting = false;
                    selectedGame = Options[selectedOption];
                    break;
            }
        }



        return selectedGame;
    }

    public void Start()
    {
        string SelectedGame = SelectGame();

        switch (SelectedGame)
        {
            case "Go to finish":
                Game game = new Game();
                game.Start();
                break;
        }

    }
}


class Game
{
    Player player = new Player(1, 1);

    Enemy enemy = new Enemy(1, 2);

    bool IsGame { get; set; }

    char[,,] maps =
    {
        {
            {'#','#','#','#','#','#'},
            {'#',' ','#','=',' ','#'},
            {'#',' ','#','#',' ','#'},
            {'#',' ',' ',' ',' ','#'},
            {'#','#','#','#','#','#'}
        },
        {
            {'#','#','#','#','#','#'},
            {'#',' ',' ','#','=','#'},
            {'#',' ',' ',' ',' ','#'},
            {'#',' ','#','#',' ','#'},
            {'#','#','#','#','#','#'}
        }
    };

    // char[,] map1 = {
    //     {'#','#','#','#','#','#'},
    //     {'#',' ','#','=',' ','#'},
    //     {'#',' ','#','#',' ','#'},
    //     {'#',' ',' ',' ',' ','#'},
    //     {'#','#','#','#','#','#'}
    // };

    // char[,] map2 = {
    //     {'#','#','#','#','#','#'},
    //     {'#',' ',' ','#',' ','#'},
    //     {'#',' ','#',' ',' ','#'},
    //     {'#',' ','#','#',' ','#'},
    //     {'#','#','#','#','#','#'}
    // };


    void ShowMap(int x, int y, char[,] map)
    {
        for (int i = 0; i <= 4; i++)
        {
            for (int j = 0; j <= 5; j++)
            {
                if (i == y && j == x)
                {
                    Console.Write("@");
                }
                else
                {
                    Console.Write(map[i, j]);
                }
            }

            Console.WriteLine();
        }
    }

    public void Start()
    {

        char[,] SelectedMap = selectMap();


        IsGame = true;
        while (IsGame)
        {
            player.Move();
            Console.Clear();
            CheckCollision(player.NextX, player.NextY, SelectedMap);
        }
    }


    char[,] selectMap()
    {
        int rows = maps.GetLength(1);
        int cols = maps.GetLength(2);

        char[,] SelectedMap = new char[rows,cols];
        int selectedOption = 0;

        bool IsSelecting = true;

        while (IsSelecting)
        {
            System.Console.WriteLine("Виберіть Мапу:");

            for (int i = 0; i < maps.GetLength(0); i++)
            {
                if (i == selectedOption)
                {
                    System.Console.WriteLine(">" + "Мапа " + $"{i + 1}");
                    for (int j = 0; j < rows; j++)
                    {
                        for (int k = 0; k < cols; k++)
                        {
                            Console.Write(maps[i, j, k]);
                        }

                        Console.WriteLine();
                    }
                }
                else
                {
                    System.Console.WriteLine("Мапа " + $"{i + 1}");
                }
            }
            ConsoleKeyInfo letter = Console.ReadKey(true);

            switch (letter.Key)
            {
                case ConsoleKey.W:
                    if (selectedOption > 0)
                    {
                        selectedOption--;

                    }
                    Console.Clear();
                    break;

                case ConsoleKey.S:
                    if (selectedOption < maps.Length - 1)
                    {
                        selectedOption++;


                    }
                    Console.Clear();
                    break;
                case ConsoleKey.Enter:
                    IsSelecting = false;
                    for (int j = 0; j < rows; j++)
                    {
                        for (int k = 0; k < cols; k++)
                        {
                            SelectedMap[j, k] = maps[selectedOption, j, k];
                        }
                    }
                    break;
            }
        }

        return SelectedMap;
        
    }

    void CheckCollision(int x, int y, char[,] map)
    {
        char MoveCordsResult = map[y, x];

        if (MoveCordsResult == ' ')
        {
            player.X = player.NextX;
            player.Y = player.NextY;

        }
        else if (MoveCordsResult == '=')
        {
            System.Console.WriteLine(123);
            player.X = player.NextX;
            player.Y = player.NextY;
            Console.Clear();
            System.Console.WriteLine("Гру закінченно!!!");
            IsGame = false;
        }
        else
        {
            System.Console.WriteLine("Навірний Хід");
            player.NextX = player.X;
            player.NextY = player.Y;

        }
        ShowMap(player.X, player.Y, map);
    }
}
class GameObject
{
    public int X, Y;

    char sumbol;

    public virtual void Move() 
    {

    }



    public GameObject(int x, int y, char sumbol)
    {
        X = x;
        Y = y;
        this.sumbol = sumbol;
    }
}

class Player: GameObject
{
    public int NextX, NextY;
    public Player(int x, int y) : base(x, y, '@')
    {
        NextX = x;
        NextY = y;
    }

    public override void Move()
    {
        System.Console.WriteLine("Хід:");
        ConsoleKeyInfo letter = Console.ReadKey(true);

        switch (letter.Key)
        {
            case ConsoleKey.A:
                NextX = NextX - 1;
                break;

            case ConsoleKey.W:
                NextY = NextY - 1;
                break;

            case ConsoleKey.S:
                NextY = NextY + 1;
                break;

            case ConsoleKey.D:
                NextX = NextX + 1;
                break;

        }
    }
}

class Enemy: GameObject
{
    public Enemy(int x, int y) : base(x, y, '!')
    {
        
    }

}
