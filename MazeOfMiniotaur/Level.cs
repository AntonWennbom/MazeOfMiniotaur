using System;
using System.Collections.Generic;
using System.Text;

namespace MazeOfMiniotaur
{
    public class Level
    {
        public Level(int width,  int height, bool[,] walls)
        {
            Width = width;
            Height = height;
            this.walls = walls;
        }

        // Kartans storlek
        public int Width;
        public int Height;
        // Kartdata: true = vägg, false = gång
        public bool[,] walls;
    }
}
