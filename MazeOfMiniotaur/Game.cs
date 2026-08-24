using System;
using System.Collections.Generic;
using System.Text;

namespace MazeOfMiniotaur
{
    internal class Game
    {
        string heroName;

        public Game(string heroName)
        {
            this.heroName = heroName;
        }
        public void Start()
        {
            Explore();

        }

        void Explore()
        {
            Console.WriteLine($"Welcome to the Maze of the Minotaur, {heroName}!");
            while (true)
            {
                Render();
                HandleInput();
            }
        }

        static void Render()
        {
            Console.SetCursorPosition(0, 1);

            for (int y = 0; y < LevelGenerator.Height; y++)
            {
                for (int x = 0; x < LevelGenerator.Width; x++)
                {
                    if (x == LevelGenerator.playerX && y == LevelGenerator.playerY)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write("@");
                    }
                    else if (!LevelGenerator.revealed[x, y])
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write("?");
                    }
                    else if (LevelGenerator.walls[x, y])
                    {
                        Console.ForegroundColor = ConsoleColor.Gray;
                        Console.Write("#");
                    }
                    else
                    {
                        Console.Write(".");
                    }
                }
                Console.WriteLine();
            }
            Console.ResetColor();
        }

        static void HandleInput()
        {
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);

            int newX = LevelGenerator.playerX;
            int newY = LevelGenerator.playerY;

            switch (keyInfo.Key)
            {
                case ConsoleKey.UpArrow: newY--; break;
                case ConsoleKey.DownArrow: newY++; break;
                case ConsoleKey.LeftArrow: newX--; break;
                case ConsoleKey.RightArrow: newX++; break;
            }

            // Kollisionshantering: Gå bara om nästa ruta INTE är en vägg
            if (!LevelGenerator.walls[newX, newY])
            {
                LevelGenerator.playerX = newX;
                LevelGenerator.playerY = newY;
                LevelGenerator.RevealAroundPlayer();
            }
        }
    }
}
