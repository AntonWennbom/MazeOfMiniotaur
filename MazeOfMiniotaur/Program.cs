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
            Console.Clear();
            Console.WriteLine(UiComponetns.StartNewGameScreen);
            var heroName = Console.ReadLine();
            // Game game = new Game(heroName);
            // game.Start();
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