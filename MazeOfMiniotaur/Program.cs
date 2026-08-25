using MazeOfMiniotaur;
using MazeOfMiniotaur.LevelData;
using MazeOfMiniotaur.Models;

string heroName = "";
Player player = null;

while (true)
{
    Console.Clear();
    Console.CursorVisible = false;
    PrintTitleScreen();
    Console.WriteLine(UiComponetns.MainMenuOptionsScreen);
    var key = Console.ReadKey(true);

    switch (key.Key)
    {
        case ConsoleKey.D1:
            HandleGame();
            break;

        case ConsoleKey.D2:
            ShowCreditsScreen();
            break;

        case ConsoleKey.D3:
            ExitGame();
            break;

        default:
            break;
    }
}


void HandleGame()
{
    var levelIndex = 0;
    HandleNewGame();
    while (true)
    {
        if (player.IsDead)
        {
            Console.Clear();
            Console.WriteLine("You have died! The Minotaur will continue to plague the Labyrinth. Game Over.");
            Console.ReadKey();
            break;
        }
        levelIndex++;
        if (levelIndex < 0 || levelIndex >= new Levels().LevelSettingsList.Count)
        {
            Console.Clear();
            Console.WriteLine(UiComponetns.GameCompleted);
            Console.ReadKey();
            break;
        }
        else
        {     
            LoadNewLevel(levelIndex);
        }
    }
}


void HandleNewGame()
{
    Console.Clear();
    Console.WriteLine(UiComponetns.StartNewGameScreen);
    heroName = Console.ReadLine()!;
    if (String.IsNullOrEmpty(heroName))
        heroName = "Theseus";
    player = new Player(heroName);
    var level = new LevelGenerator().GenerateLevel(new Levels().LevelSettingsList[0]);
    Game game = new Game(heroName, level, player);
    Console.Clear();
    game.Start();
}

void LoadNewLevel(int Index)
{
    var level = new LevelGenerator().GenerateLevel(new Levels().LevelSettingsList[Index]);
    Game game = new Game(heroName, level, player!);
    Console.Clear();
    game.Start();
}

static void ShowCreditsScreen()
{
    Console.Clear();
    PrintTitleScreen();
    Console.WriteLine(UiComponetns.CreditsScreen);
    Console.ReadKey();
}

static void ExitGame()
{
    Console.Clear();
    Console.WriteLine(UiComponetns.ExitGameScreen);
    Environment.Exit(0);
}

static void PrintTitleScreen()
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(UiComponetns.TitleScreenAscii);
    Console.ForegroundColor = ConsoleColor.White;
}