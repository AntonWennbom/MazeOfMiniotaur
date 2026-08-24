using MazeOfMiniotaur;


while (true)
{
    Console.Clear();
    Console.CursorVisible = false;
            Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(UiComponetns.TitleScreenAscii);
            Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine(UiComponetns.MainMenuOptionsScreen);
    var key = Console.ReadKey(true);

    switch (key.Key)
    {
        case ConsoleKey.D1:
            HandleNewGame();
            break;

        case ConsoleKey.D2:
            // Load game logic here
            break;

        case ConsoleKey.D3:
            ShowCreditsScreen();
            break;

        case ConsoleKey.D4:
            ExitGame();
            break;
        default:
            break;
    }
}

void HandleNewGame()
{
    Console.Clear();
    Console.WriteLine(UiComponetns.StartNewGameScreen);
    var heroName = Console.ReadLine();
    if (String.IsNullOrEmpty(heroName) )
        heroName = "Theseus";   
    var level = new LevelGenerator().GenerateLevel(30, 20);
    Game game = new Game(heroName, level);
    Console.Clear();
    game.Start();
}

static void ShowCreditsScreen()
{
        Console.Clear();
        Console.WriteLine(UiComponetns.TitleScreenAscii);
        Console.WriteLine(UiComponetns.CreditsScreen);
        Console.ReadKey();
}

static void ExitGame()
{
    Console.Clear();
    Console.WriteLine(UiComponetns.ExitGameScreen);
    Environment.Exit(0);
}