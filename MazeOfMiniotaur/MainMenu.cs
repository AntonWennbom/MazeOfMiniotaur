using MazeOfMiniotaur.LevelData;
using MazeOfMiniotaur.Models;

namespace MazeOfMiniotaur
{
    internal class MainMenu
    {
        public void StartGame()
        {
            Player player = new Player();

            while (true)
            {
                Console.Clear();
                Console.CursorVisible = false;
                PrintTitleScreen();
                PrintCenteredBlock(UiComponetns.MainMenuOptionsScreen);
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
                        PrintCenteredBlock(UiComponetns.GameOverScreen);
                        Console.ReadKey();
                        break;
                    }
                    levelIndex++;
                    if (levelIndex < 0 || levelIndex >= new Levels().LevelSettingsList.Count)
                    {
                        Console.Clear();
                        PrintCenteredBlock(UiComponetns.GameCompleted);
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
                PrintCenteredBlock(UiComponetns.StartNewGameScreen, false);
                string heroName = Console.ReadLine()!;
                if (String.IsNullOrEmpty(heroName))
                    heroName = UiComponetns.DefaultName;
                player = player.CreateNewPlayer(heroName);
                player.Weapon = new Weapon().WeaponList[0];
                var level = new LevelGenerator().GenerateLevel(new Levels().LevelSettingsList[0]);
                Game game = new Game(level, player);
                Console.Clear();
                game.Start();
            }

            void LoadNewLevel(int Index)
            {
                var level = new LevelGenerator().GenerateLevel(new Levels().LevelSettingsList[Index]);
                Game game = new Game(level, player);
                Console.Clear();
                game.Start();
            }

            static void ShowCreditsScreen()
            {
                Console.Clear();
                PrintTitleScreen();
                PrintCenteredBlock(UiComponetns.CreditsScreen);
                Console.ReadKey();
            }

            static void ExitGame()
            {
                Console.Clear();
                PrintCenteredBlock(UiComponetns.ExitGameScreen);
                Environment.Exit(0);
            }

            static void PrintTitleScreen()
            {
                Console.ForegroundColor = ConsoleColor.Green;
                PrintCenteredBlock(UiComponetns.TitleScreenAscii);
                Console.ForegroundColor = ConsoleColor.White;
            }

            static void PrintCenteredBlock(string block, bool writeLine = true)
            {
                var lines = block.Replace("\r", string.Empty).Split('\n');
                int width = Console.WindowWidth;

                foreach (var line in lines)
                {
                    int x = Math.Max(0, (width - line.Length) / 2);
                    Console.SetCursorPosition(x, Console.CursorTop);
                    if (writeLine)
                    {
                        Console.WriteLine(line);
                    }
                    else
                    {
                        Console.Write(line);
                    }
                }
            }
        }

    }
}
