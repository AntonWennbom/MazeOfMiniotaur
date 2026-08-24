namespace MazeOfMiniotaur
{
    internal class Game
    {
        public Game(string heroName, Level level)
        {
            this.heroName = heroName;
            currentLevel = level;
            revealed = new bool[level.Width, level.Height];
        }

        private int playerX = 1;
        private int playerY = 1;
        private bool[,] revealed;

        string heroName;
        Level currentLevel;

        bool levelFinished = false;

        public void Start()
        {
            SetStartPosition((int)currentLevel.PlayerStartPosition.X, (int)currentLevel.PlayerStartPosition.Y);
            RevealAroundPlayer();
            Explore();
        }

        void Explore()
        {
            Console.WriteLine($"Welcome to the Maze of the Minotaur, {heroName}! - - - {currentLevel.LevelName}");
            while (!levelFinished)
            {
                Render();
                HandleInput();
            }
        }

        private void SetStartPosition(int x, int y)
        {
            playerX = x;
            playerY = y;
        }

        void Render()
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

        void HandleInput()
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

            if(currentLevel.stairs[newX, newY])
            {
                Console.Clear();
                Console.WriteLine("You found the stairs to the next level!");
                Console.ReadKey();
                levelFinished = true;
                return;
            }

            // Kollisionshantering: Gå bara om nästa ruta INTE är en vägg
            if (!currentLevel.walls[newX, newY])
            {
                playerX = newX;
                playerY = newY;
                RevealAroundPlayer();
            }      
        }

        private void RevealAroundPlayer()
        {
            // Lås upp kartan i en liten radie runt spelaren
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
