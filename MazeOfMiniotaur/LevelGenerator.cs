using System;
using System.Collections.Generic;
using System.Text;

namespace MazeOfMiniotaur
{
    public class LevelGenerator
    {

        // Kartans storlek
        public const int Width = 15;
        public const int Height = 10;

        // Spelarens position
        public static int playerX = 1;
        public static int playerY = 1;

        // Kartdata: true = vägg, false = gång
        public static bool[,] walls = new bool[Width, Height];
        // Fog of war: true = utforskad, false = dold
        public static bool[,] revealed = new bool[Width, Height];

        public static void GenerateLevel()
        {
            // Här kan du implementera mer avancerad nivågenerering om du vill
            GenerateSimpleMap();
            RevealAroundPlayer();
        }

     
        static void GenerateSimpleMap()
        {
            // 1. Fyll kanter med väggar och insidan med tomma ytor
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (x == 0 || x == Width - 1 || y == 0 || y == Height - 1)
                        walls[x, y] = true; // Yttervägg
                    else
                        walls[x, y] = false;
                }
            }

            // 2. Lägg till några enkla innerväggar
            walls[5, 3] = true;
            walls[5, 4] = true;
            walls[5, 5] = true;
            walls[8, 2] = true;
            walls[8, 3] = true;
        }

        public static void RevealAroundPlayer()
        {
            // Lås upp kartan i en liten radie runt spelaren
            int radius = 1;
            for (int y = playerY - radius; y <= playerY + radius; y++)
            {
                for (int x = playerX - radius; x <= playerX + radius; x++)
                {
                    if (x >= 0 && x < Width && y >= 0 && y < Height)
                    {
                        revealed[x, y] = true;
                    }
                }
            }
        }

        
    }
}
