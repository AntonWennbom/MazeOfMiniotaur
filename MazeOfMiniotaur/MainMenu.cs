using MazeOfMiniotaur.LevelData;
using MazeOfMiniotaur.Models;
using MazeOfMiniotaur.Utils;

namespace MazeOfMiniotaur
{
    internal class MainMenu
    {
        private int _windowCenter => Math.Max(0, Console.WindowHeight / 2);
        private Player player = new("");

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
                    LayoutUtils.WriteCenteredBlock(UiComponetns.GameOverScreen, _windowCenter);
                    Console.ReadKey();
                    break;
                }
                levelIndex++;
                if (levelIndex < 0 || levelIndex >= new Levels().LevelSettingsList.Count)
                {
                    Console.Clear();
                    LayoutUtils.WriteCenteredBlock(UiComponetns.GameCompleted, _windowCenter);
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
            player = new Player(heroName);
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
            LayoutUtils.WriteCenteredBlock(UiComponetns.CreditsScreen, _windowCenter);
            Console.ReadKey();
        }

        private void ExitGame()
        {
            Console.Clear();
            LayoutUtils.WriteCenteredBlock(UiComponetns.ExitGameScreen, _windowCenter);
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
