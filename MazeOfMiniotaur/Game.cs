using MazeOfMiniotaur.LevelData;
using MazeOfMiniotaur.Models;
using MazeOfMiniotaur.Utils;

namespace MazeOfMiniotaur;

internal class Game(Level level, Player player)
{
    private int _playerX;
    private int _playerY;
    private readonly bool[,] _revealed = new bool[level.Width, level.Height];
    private readonly Level _currentLevel = level;
    private readonly Player _player = player;
    private bool _levelFinished = false;
    private readonly int _chestDelay = 1000;
    private readonly int _combatDelay = 500;
    private readonly int _explorationDelay = 16;
    private readonly int _moveCooldown = 120;
    private const int _mapStartY = 1;
    private const int _revealRadius = 1;
    private long _nextMoveTick;
    private int _movementX;
    private int _movementY;
    private bool _hasMovementInput;
    private List<EnemyInstance> EnemiesForThisLevel => [.. EnemyFactory.GetEnemiesForLevel(_currentLevel.EnemyLevel)];

    internal void Start()
    {
        if (_currentLevel.LevelIndex == 0)
        {
            Intro.ShowIntro();
        }
        Console.Clear();
        SetStartPosition((int)_currentLevel.PlayerStartPosition.X, (int)_currentLevel.PlayerStartPosition.Y);
        RevealAroundPlayer();
        Explore();
    }

    private void SetStartPosition(int x, int y)
    {
        _playerX = x;
        _playerY = y;
    }

    private void Explore()
    {
        bool needsFullRender = true;
        Console.CursorVisible = false;

        while (!_levelFinished)
        {
            if (_player.IsDead)
            {
                break;
            }

            if (needsFullRender)
            {
                Console.Clear();
                Render();
                RenderPlayerUI();
                PrintInstructions();
                needsFullRender = false;
            }

            ReadLatestMovementInput();

            long now = Environment.TickCount64;
            if (_hasMovementInput && now >= _nextMoveTick)
            {
                int oldX = _playerX;
                int oldY = _playerY;
                bool stateChanged = TryMovePlayer(_movementX, _movementY);
                bool moved = oldX != _playerX || oldY != _playerY;

                if (moved)
                {
                    RenderMovementArea(oldX, oldY, _playerX, _playerY);
                }
                else if (stateChanged)
                {
                    needsFullRender = true;
                }

                _nextMoveTick = now + _moveCooldown;
                _hasMovementInput = false;
            }

            Thread.Sleep(_explorationDelay);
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

        _hasMovementInput = true;
        _movementX = latestX;
        _movementY = latestY;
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
        int uiTop = _currentLevel.Height + 2;
        LayoutUtils.WriteCenteredBlock(UiComponetns.PlayerUi(_player), uiTop);
    }

    private void Render()
    {
        for (int y = 0; y < _currentLevel.Height; y++)
        {
            for (int x = 0; x < _currentLevel.Width; x++)
            {
                DrawMapTile(x, y);
            }
        }

        PrintInstructions();
        Console.ResetColor();
    }

    private void RenderMovementArea(int oldX, int oldY, int newX, int newY)
    {
        int minX = Math.Max(0, Math.Min(oldX, newX) - _revealRadius);
        int maxX = Math.Min(_currentLevel.Width - 1, Math.Max(oldX, newX) + _revealRadius);
        int minY = Math.Max(0, Math.Min(oldY, newY) - _revealRadius);
        int maxY = Math.Min(_currentLevel.Height - 1, Math.Max(oldY, newY) + _revealRadius);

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
        int mapStartX = Math.Max(0, (Console.WindowWidth - _currentLevel.Width) / 2);
        Console.SetCursorPosition(mapStartX + x, _mapStartY + y);

        if (x == _playerX && y == _playerY)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("@");
        }
        else if (!_revealed[x, y])
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("?");
        }
        else
        {
            switch (_currentLevel.mapTileTypes[x, y])
            {
                case MapTileType.PlayerStart:
                case MapTileType.Empty:
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write(".");
                    break;
                case MapTileType.Wall:
                    Console.ForegroundColor = ConsoleColor.Gray;
                    Console.Write("#");
                    break;
                case MapTileType.Enemy:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("M");
                    break;
                case MapTileType.Chest:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write("C");
                    break;
                case MapTileType.Stairs:
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write("T");
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write(".");
                    break;
            }
        }
    }

    private bool TryMovePlayer(int dirX, int dirY)
    {
        int newX = _playerX + dirX;
        int newY = _playerY + dirY;

        if (newX < 0 || newX >= _currentLevel.Width || newY < 0 || newY >= _currentLevel.Height)
        {
            return false;
        }

        switch (_currentLevel.mapTileTypes[newX, newY])
        {
            case MapTileType.Wall:
                return false;

            case MapTileType.Empty:
            case MapTileType.PlayerStart:
                _playerX = newX;
                _playerY = newY;
                RevealAroundPlayer();
                return true;

            case MapTileType.Enemy:
                HandleCombat(newX, newY);
                return true;

            case MapTileType.Chest:
                HandleChest(newX, newY);
                return true;

            case MapTileType.Stairs:
                Console.Clear();
                int uiTop = _currentLevel.Height + 2;
                LayoutUtils.WriteCenteredBlock("You found the stairs to the next level!", uiTop);
                Console.ReadKey();
                ClearInputBuffer();
                _levelFinished = true;
                return true;

            default:
                return false;
        }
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
        int nextId = _player.Weapon.Data.Id + 1;

        if (nextId < list.Count)
        {
            Weapon item = list[nextId];
            _player.Weapon = item;
            int uiTop = _currentLevel.Height + 2;
            LayoutUtils.WriteCenteredBlock(UiComponetns.OpenWeaponChest(_player, item), uiTop);

        }
        else
        {
            var minXpGain = 2;
            var maxXpGain = 11;
            var xp = Random.Shared.Next(minXpGain, maxXpGain + 1);
            _player.GainXp(xp);
            int uiTop = _currentLevel.Height + 2;
            LayoutUtils.WriteCenteredBlock(UiComponetns.OpenXpChest(xp), uiTop);
        }
        _currentLevel.mapTileTypes[newX, newY] = MapTileType.Empty;
        Thread.Sleep(_chestDelay);
        Console.ReadKey();
        ClearInputBuffer();
        Console.Clear();
    }

    private void HandleCombat(int newX, int newY)
    {
        Console.Clear();
        var enemy = EnemiesForThisLevel[Random.Shared.Next(EnemiesForThisLevel.Count)];
        RenderCombatFrame(enemy, $"You encountered an {enemy.Name}!", ConsoleColor.Yellow);
        Console.ReadKey();
        ClearInputBuffer();

        while (true)
        {
            var damage = _player.AttackTarget(enemy);
            RenderCombatFrame(enemy, $"You attacked the {enemy.Name} for {Math.Max(damage - enemy.Defense, 0)} damage!", ConsoleColor.Green);
            Thread.Sleep(_combatDelay);
            Console.ReadKey();
            ClearInputBuffer();

            if (enemy.IsDead)
            {
                var leveledUp = _player.GainXp(enemy.Xp);
                RenderCombatFrame(enemy, $"You defeated the {enemy.Name}! You gained {enemy.Xp} XP!", ConsoleColor.Green);
                Thread.Sleep(_combatDelay);
                Console.ReadKey();
                if (leveledUp)
                {
                    RenderCombatFrame(enemy, $"Level Up => {_player.Level}", ConsoleColor.Green);
                    Console.Beep();
                    Thread.Sleep(_combatDelay);
                    Console.ReadKey();
                }
                ClearInputBuffer();
                _currentLevel.mapTileTypes[newX, newY] = MapTileType.Empty;
                Console.Clear();
                break;
            }

            var enemyDamage = enemy.AttackTarget(_player);
            RenderCombatFrame(enemy, $"The {enemy.Name} attacked you for {Math.Max(enemyDamage - _player.Defense, 0)} damage!", ConsoleColor.Red);
            Thread.Sleep(_combatDelay);
            Console.ReadKey();
            ClearInputBuffer();

            if (_player.IsDead)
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
        top = LayoutUtils.WriteCenteredBlock(enemy.AsciiArt, top) + 1;
        top = LayoutUtils.WriteCenteredBlock(UiComponetns.PlayerUi(_player), top) + 1;
        top = LayoutUtils.WriteCenteredBlock(UiComponetns.EnemyUi(enemy), top) + 1;

        LayoutUtils.WriteCenteredLine(actionText, top, actionColor);
        PrintInstructions();
        Console.ResetColor();
    }

    private void RevealAroundPlayer()
    {
        for (int y = _playerY - _revealRadius; y <= _playerY + _revealRadius; y++)
        {
            for (int x = _playerX - _revealRadius; x <= _playerX + _revealRadius; x++)
            {
                if (x >= 0 && x < _currentLevel.Width && y >= 0 && y < _currentLevel.Height)
                {
                    _revealed[x, y] = true;
                }
            }
        }
    }

    private static void PrintInstructions()
    {
        const int left = 4;
        const int top = 0;

        Console.ForegroundColor = ConsoleColor.DarkGray;

        var lines = UiComponetns.Instructions.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < lines.Length; i++)
        {
            Console.SetCursorPosition(left, top + i);
            Console.Write(lines[i].TrimEnd('\r'));
        }

        Console.ResetColor();
    }
}
