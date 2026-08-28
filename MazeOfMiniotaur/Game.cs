using MazeOfMiniotaur.LevelData;
using MazeOfMiniotaur.Models;

namespace MazeOfMiniotaur
{
    internal class Game(Level level, Player player)
    {
        private int playerX;
        private int playerY;
        private readonly bool[,] revealed = new bool[level.Width, level.Height];
        private readonly Level currentLevel = level;
        private readonly Player player = player;
        private bool levelFinished = false;
        private readonly int combatDelay = 300;
        private readonly int explorationDelay = 16;
        private readonly int moveCooldown = 120;
        private const int mapStartY = 1;
        private const int revealRadius = 1;
        private long nextMoveTick;
        private int movementX;
        private int movementY;
        private bool hasMovementInput;

        internal void Start()
        {
            if(currentLevel.LevelIndex == 0)
            {
                Intro.ShowIntro();
            }
            Console.Clear();
            SetStartPosition((int)currentLevel.PlayerStartPosition.X, (int)currentLevel.PlayerStartPosition.Y);
            RevealAroundPlayer();
            Explore();
        }

        private void SetStartPosition(int x, int y)
        {
            playerX = x;
            playerY = y;
        }

        private void Explore()
        {
            bool needsFullRender = true;
            Console.CursorVisible = false;

            while (!levelFinished)
            {
                if(player.IsDead)
                {
                    break;
                }

                if (needsFullRender)
                {
                    Console.Clear();
                    Render();
                    RenderPlayerUI();
                    needsFullRender = false;
                }

                ReadLatestMovementInput();

                long now = Environment.TickCount64;
                if (hasMovementInput && now >= nextMoveTick)
                {
                    int oldX = playerX;
                    int oldY = playerY;
                    bool stateChanged = TryMovePlayer(movementX, movementY);
                    bool moved = oldX != playerX || oldY != playerY;

                    if (moved)
                    {
                        RenderMovementArea(oldX, oldY, playerX, playerY);
                    }
                    else if (stateChanged)
                    {
                        needsFullRender = true;
                    }

                    nextMoveTick = now + moveCooldown;
                    hasMovementInput = false;
                }

                Thread.Sleep(explorationDelay);
            }

            Console.CursorVisible = true;
        }

        private void ReadLatestMovementInput()
        {
            bool gotDirectionalInput = false;
            int latestX = 0;
            int latestY = 0;

            while (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true);
                if (TryGetMovementVector(key.Key, out int dirX, out int dirY))
                {
                    gotDirectionalInput = true;
                    latestX = dirX;
                    latestY = dirY;
                }
            }

            if (!gotDirectionalInput)
            {
                return;
            }

            hasMovementInput = true;
            movementX = latestX;
            movementY = latestY;
        }

        private static bool TryGetMovementVector(ConsoleKey key, out int dirX, out int dirY)
        {
            dirX = 0;
            dirY = 0;

            switch (key)
            {
                case ConsoleKey.UpArrow:
                    dirY = -1;
                    return true;
                case ConsoleKey.DownArrow:
                    dirY = 1;
                    return true;
                case ConsoleKey.LeftArrow:
                    dirX = -1;
                    return true;
                case ConsoleKey.RightArrow:
                    dirX = 1;
                    return true;
                default:
                    return false;
            }
        }

        private void RenderPlayerUI()
        {
            int uiTop = currentLevel.Height + 2;
            WriteCenteredBlock(UiComponetns.PlayerUi(player), uiTop);
        }

        private void Render()
        {
            for (int y = 0; y < currentLevel.Height; y++)
            {
                for (int x = 0; x < currentLevel.Width; x++)
                {
                    DrawMapTile(x, y);
                }
            }

            Console.ResetColor();
        }

        private void RenderMovementArea(int oldX, int oldY, int newX, int newY)
        {
            int minX = Math.Max(0, Math.Min(oldX, newX) - revealRadius);
            int maxX = Math.Min(currentLevel.Width - 1, Math.Max(oldX, newX) + revealRadius);
            int minY = Math.Max(0, Math.Min(oldY, newY) - revealRadius);
            int maxY = Math.Min(currentLevel.Height - 1, Math.Max(oldY, newY) + revealRadius);

            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    DrawMapTile(x, y);
                }
            }

            Console.ResetColor();
        }

        private void DrawMapTile(int x, int y)
        {
            int mapStartX = Math.Max(0, (Console.WindowWidth - currentLevel.Width) / 2);
            Console.SetCursorPosition(mapStartX + x, mapStartY + y);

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

        private bool TryMovePlayer(int dirX, int dirY)
        {
            int newX = playerX + dirX;
            int newY = playerY + dirY;

            if (newX < 0 || newX >= currentLevel.Width || newY < 0 || newY >= currentLevel.Height)
            {
                return false;
            }

            if (currentLevel.stairs[newX, newY])
            {
                Console.Clear();
                int uiTop = currentLevel.Height + 2;
                string message = $"You found the stairs to the next level!";
                WriteCenteredBlock(message, uiTop);
                Console.ReadKey();
                ClearInputBuffer();
                levelFinished = true;
                return true;
            }

            else if (currentLevel.chests[newX, newY])
            {
                HandleChest(newX, newY);
                return true;
            }

            else if (currentLevel.enemies[newX, newY])
            {
                HandleCombat(newX, newY);
                return true;
            }

            else if (!currentLevel.walls[newX, newY])
            {
                playerX = newX;
                playerY = newY;
                RevealAroundPlayer();
                return true;
            }

            return false;
        }

        private static void ClearInputBuffer()
        {
            while (Console.KeyAvailable)
            {
                Console.ReadKey(true);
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
                int uiTop = currentLevel.Height + 2;
                string message = $@" 
{item.Data.AsciiArt}

You found a chest!
Inside was a {player.Weapon.Data.Name}";
           
                WriteCenteredBlock(message, uiTop);

            }
            else
            {
                var xp = Random.Shared.Next(2, 11);
                player.GainXp(xp);
                int uiTop = currentLevel.Height + 2;
                string message = $@"
You found a chest!
Inside was {xp} XP";

                WriteCenteredBlock(message, uiTop);
            }
            currentLevel.chests[newX, newY] = false;
            Console.ReadKey();
            ClearInputBuffer();
            Console.Clear();
        }

        private void HandleCombat(int newX, int newY)
        {
            Console.Clear();
            var enemiesForThisLevel = new EnemyInstance().EnemyList.Where(e => e.Level == currentLevel.EnemyLevel).ToList();
            var enemy = enemiesForThisLevel[Random.Shared.Next(enemiesForThisLevel.Count)];
            RenderCombatFrame(enemy, $"You encountered an {enemy.Name}!", ConsoleColor.Yellow);
            Console.ReadKey();
            ClearInputBuffer();

            while (true)
            {
                var damage = player.AttackTarget(enemy);
                RenderCombatFrame(enemy, $"You attacked the {enemy.Name} for {Math.Max(damage - enemy.Defense, 0)} damage!", ConsoleColor.Green);
                Thread.Sleep(combatDelay);
                Console.ReadKey();
                ClearInputBuffer();

                if (enemy.IsDead)
                {
                    player.GainXp(enemy.Level * 5);
                    RenderCombatFrame(enemy, $"You defeated the {enemy.Name}! You gained {enemy.Level * 5} XP!", ConsoleColor.Green);
                    Console.ReadKey();
                    ClearInputBuffer();
                    currentLevel.enemies[newX, newY] = false;
                    Console.Clear();
                    break;
                }

                var enemyDamage = enemy.AttackTarget(player);
                RenderCombatFrame(enemy, $"The {enemy.Name} attacked you for {Math.Max(enemyDamage - player.Defense, 0)} damage!", ConsoleColor.Red);
                Thread.Sleep(combatDelay);
                Console.ReadKey();
                ClearInputBuffer();

                if (player.IsDead)
                {
                    RenderCombatFrame(enemy, $"You were defeated by the {enemy.Name}!", ConsoleColor.Red);
                    Console.ReadKey();
                    ClearInputBuffer();
                    Console.Clear();
                    break;
                }
            }
        }

        private void RenderCombatFrame(EnemyInstance enemy, string actionText, ConsoleColor actionColor)
        {
            Console.Clear();

            int top = 1;
            top = WriteCenteredBlock(enemy.AscciiArt, top) + 1;
            top = WriteCenteredBlock(UiComponetns.PlayerUi(player), top) + 1;
            top = WriteCenteredBlock(UiComponetns.EnemyUi(enemy), top) + 1;

            WriteCenteredLine(actionText, top, actionColor);
            Console.ResetColor();
        }

        private int WriteCenteredBlock(string block, int topY)
        {
            var lines = block.Replace("\r", string.Empty).Split('\n');
            int start = 0;
            int end = lines.Length - 1;

            while (start <= end && string.IsNullOrWhiteSpace(lines[start]))
            {
                start++;
            }

            while (end >= start && string.IsNullOrWhiteSpace(lines[end]))
            {
                end--;
            }

            if (start > end)
            {
                return topY;
            }

            int consoleWidth = Math.Max(1, Console.WindowWidth);
            int blockWidth = 0;
            for (int i = start; i <= end; i++)
            {
                if (lines[i].Length > blockWidth)
                {
                    blockWidth = lines[i].Length;
                }
            }

            int blockX = Math.Max(0, (consoleWidth - blockWidth) / 2);

            int outputLineIndex = 0;
            for (int i = start; i <= end; i++)
            {
                int y = topY + outputLineIndex;
                if (y >= 0 && y < Console.WindowHeight)
                {
                    string line = lines[i];
                    if (line.Length > consoleWidth)
                    {
                        line = line[..consoleWidth];
                    }

                    ClearConsoleLine(y);
                    Console.SetCursorPosition(blockX, y);
                    Console.Write(line);
                }

                outputLineIndex++;
            }

            return topY + outputLineIndex;
        }

        private static void WriteCenteredLine(string text, int y, ConsoleColor? color = null)
        {
            if (y < 0 || y >= Console.WindowHeight)
            {
                return;
            }

            int consoleWidth = Math.Max(1, Console.WindowWidth);
            string safeText = text;
            if (safeText.Length > consoleWidth)
            {
                safeText = safeText[..consoleWidth];
            }

            int x = Math.Max(0, (consoleWidth - safeText.Length) / 2);
            var previousColor = Console.ForegroundColor;

            if (color.HasValue)
            {
                Console.ForegroundColor = color.Value;
            }

            ClearConsoleLine(y);
            Console.SetCursorPosition(x, y);
            Console.Write(safeText);

            if (color.HasValue)
            {
                Console.ForegroundColor = previousColor;
            }
        }

        private static void ClearConsoleLine(int y)
        {
            if (y < 0 || y >= Console.WindowHeight)
            {
                return;
            }

            Console.SetCursorPosition(0, y);
            Console.Write(new string(' ', Math.Max(1, Console.WindowWidth)));
        }

        private void RevealAroundPlayer()
        {
            for (int y = playerY - revealRadius; y <= playerY + revealRadius; y++)
            {
                for (int x = playerX - revealRadius; x <= playerX + revealRadius; x++)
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
