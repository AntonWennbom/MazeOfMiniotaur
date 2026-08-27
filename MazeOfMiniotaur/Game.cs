using MazeOfMiniotaur.LevelData;
using MazeOfMiniotaur.Models;

namespace MazeOfMiniotaur
{
    internal class Game
    {
        public Game(Level level, Player player)
        {
            currentLevel = level;
            this.player = player;
            revealed = new bool[level.Width, level.Height];
        }

        private int playerX;
        private int playerY;
        private bool[,] revealed;
        private Level currentLevel;
        private Player player;
        private EnemyInstance enemyInstance;
        private bool levelFinished = false;

        internal void Start()
        {
            enemyInstance = new EnemyInstance();
            SetStartPosition((int)currentLevel.PlayerStartPosition.X, (int)currentLevel.PlayerStartPosition.Y);
            RevealAroundPlayer();
            Explore();
        }

        private void Explore()
        {
            while (!levelFinished)
            {
                if (player.IsDead)
                {
                    break;
                }
                Render();
                RenderPlayerUI();
                HandleInput();
            }
        }

        private void SetStartPosition(int x, int y)
        {
            playerX = x;
            playerY = y;
        }

        private void RenderPlayerUI()
        {
            Console.SetCursorPosition(0, currentLevel.Height + 1);
            Console.WriteLine(UiComponetns.PlayerUi(player));
        }

        private void Render()
        {
            Console.SetCursorPosition(0, 1);

            for (int y = 0; y < currentLevel.Height; y++)
            {
                for (int x = 0; x < currentLevel.Width; x++)
                {
                    if (x == playerX && y == playerY)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write("@");
                    }
                    else if (!revealed[x, y])
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write("?");
                    }
                    else if (currentLevel.walls[x, y])
                    {
                        Console.ForegroundColor = ConsoleColor.Gray;
                        Console.Write("#");
                    }
                    else if (currentLevel.enemies[x, y])
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write("M");
                    }
                    else if (currentLevel.chests[x, y])
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.Write("C");
                    }
                    else if (currentLevel.stairs[x, y])
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.Write("T");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write(".");
                    }
                }
                Console.WriteLine();
            }
            Console.ResetColor();
        }

        private void HandleInput()
        {
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);

            int newX = playerX;
            int newY = playerY;

            switch (keyInfo.Key)
            {
                case ConsoleKey.UpArrow: newY--; break;
                case ConsoleKey.DownArrow: newY++; break;
                case ConsoleKey.LeftArrow: newX--; break;
                case ConsoleKey.RightArrow: newX++; break;
            }

            if (currentLevel.stairs[newX, newY])
            {
                Console.Clear();
                Console.WriteLine("You found the stairs to the next level!");
                Console.ReadKey();
                levelFinished = true;
                return;
            }

            if (currentLevel.chests[newX, newY])
            {
                HandleChest(newX, newY);
            }

            if (currentLevel.enemies[newX, newY])
            {
                HandleCombat(newX, newY);
            }

            if (!currentLevel.walls[newX, newY])
            {
                playerX = newX;
                playerY = newY;
                RevealAroundPlayer();
            }
        }

        private void HandleChest(int newX, int newY)
        {
            Console.Clear();
            var weapon = new Weapon();
            var list = weapon.WeaponList;
            int nextId = player.Weapon.Data.Id + 1;

            if (nextId < list.Count)
            {
                Weapon item = list[nextId];
                player.Weapon = item;
                Console.WriteLine("You found a chest!");
                Console.WriteLine($"Inside was a {player.Weapon.Data.Name}");
            }
            else
            {
                var xp = Random.Shared.Next(2, 11);
                player.GainXp(xp);
                Console.WriteLine("You found a chest!");
                Console.WriteLine($"Inside was a {xp} XP");
            }
            currentLevel.chests[newX, newY] = false;
            Console.ReadKey();
            Console.Clear();
        }

        private void HandleCombat(int newX, int newY)
        {
            Console.Clear();
            var enemiesForThisLevel = enemyInstance.EnemyList.Where(e => e.Level == currentLevel.EnemyLevel).ToList();
            var enemy = enemiesForThisLevel[Random.Shared.Next(enemiesForThisLevel.Count)];
            Console.WriteLine($"You encountered an {enemy.Name}!");
            while (true)
            {
                Console.Clear();                
                Console.WriteLine(enemy.AscciiArt);
                var damage = player.AttackTarget(enemy);
                UpdateBattleUI(enemy);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"You attacked the {enemy.Name} for {Math.Max(damage - enemy.Defense, 0)} damage!");
                Console.ResetColor();
                Thread.Sleep(200);
                Console.ReadKey();

                if (enemy.IsDead)
                {
                    Console.WriteLine($"You defeated the {enemy.Name}!");
                    player.GainXp(enemy.Level * 5);
                    Console.WriteLine($"You gained {enemy.Level * 5} XP!");
                    Console.ReadKey();
                    currentLevel.enemies[newX, newY] = false;
                    Console.Clear();
                    break;
                }

                Console.Clear();
                Console.WriteLine(enemy.AscciiArt);
                var enemyDamage = enemy.AttackTarget(player);
                UpdateBattleUI(enemy);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"The {enemy.Name} attacked you for {Math.Max(enemyDamage - player.Defense, 0)} damage!");
                Console.ResetColor();
                Thread.Sleep(200);
                Console.ReadKey();

                if (player.IsDead)
                {
                    Console.WriteLine($"You were defeated by the {enemy.Name}!");
                    Console.ReadKey();
                    Console.Clear();
                    break;
                }
            }
        }

        private void UpdateBattleUI(EnemyInstance enemy)
        {
            Console.SetCursorPosition(0, currentLevel.Height + 1);
            Console.WriteLine(UiComponetns.PlayerUi(player));
            Console.WriteLine(UiComponetns.EnemyUi(enemy));
            Console.WriteLine();
        }

        private void RevealAroundPlayer()
        {
            int radius = 1;
            for (int y = playerY - radius; y <= playerY + radius; y++)
            {
                for (int x = playerX - radius; x <= playerX + radius; x++)
                {
                    if (x >= 0 && x < currentLevel.Width && y >= 0 && y < currentLevel.Height)
                    {
                        revealed[x, y] = true;
                    }
                }
            }
        }
    }
}
