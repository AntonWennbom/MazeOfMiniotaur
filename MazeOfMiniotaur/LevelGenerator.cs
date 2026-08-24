using System;
using System.Collections.Generic;
using System.Text;

namespace MazeOfMiniotaur
{
    public class LevelGenerator
    { 
        public Level GenerateLevel(int Width, int Height)
        {
            var walls = new bool[Width, Height];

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

            return new Level(Width, Height, walls);
        }  
    }
}
