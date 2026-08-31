using MazeOfMiniotaur.LevelData;
using MazeOfMiniotaur.Models;
using MazeOfMiniotaur.Utils;

namespace MazeOfMiniotaur
{
    internal class MainMenu
    {
        private int _windowCenter => Math.Max(0, Console.WindowHeight / 2);
        private Player player = new Player();

        public void StartGame()
        {
            while (true)
            {
                Console.Clear();
                Console.CursorVisible = false;
                PrintTitleScreen();
                LayoutUtils.WriteCenteredBlock(UiComponetns.MainMenuOptionsScreen, _windowCenter);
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
        }

        private void HandleGame()
        {
            var levelIndex = 0;
            HandleNewGame();
            while (true)
            {
                if (player.IsDead)
                {
                    Console.Clear();
                    LayoutUtils.PrintCenteredBlock(UiComponetns.GameOverScreen);
                    Console.ReadKey();
                    break;
                }
                levelIndex++;
                if (levelIndex < 0 || levelIndex >= new Levels().LevelSettingsList.Count)
                {
                    Console.Clear();
                    LayoutUtils.PrintCenteredBlock(UiComponetns.GameCompleted);
                    Console.ReadKey();
                    break;
                }
                else
                {
                    LoadNewLevel(levelIndex);
                }
            }
        }

        private void HandleNewGame()
        {
            Console.Clear();
            LayoutUtils.WriteCenteredBlock(UiComponetns.StartNewGameScreen, _windowCenter);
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

        private void LoadNewLevel(int Index)
        {
            var level = new LevelGenerator().GenerateLevel(new Levels().LevelSettingsList[Index]);
            Game game = new Game(level, player);
            Console.Clear();
            game.Start();
        }

        private void ShowCreditsScreen()
        {
            Console.Clear();
            PrintTitleScreen();
            LayoutUtils.PrintCenteredBlock(UiComponetns.CreditsScreen);
            Console.ReadKey();
        }

        private void ExitGame()
        {
            Console.Clear();
            LayoutUtils.PrintCenteredBlock(UiComponetns.ExitGameScreen);
            Environment.Exit(0);
        }

        private void PrintTitleScreen()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            LayoutUtils.WriteCenteredBlock(UiComponetns.TitleScreenAscii, 1);
            Console.ForegroundColor = ConsoleColor.White;
        }
    }
}
