using System.Numerics;

namespace MazeOfMiniotaur.LevelData
{
    public class Level
    {
        public Level(
           int width,  
            int height, 
            bool[,] walls,
            string levelName,
            int enemyLevel,
            Vector2 playerStartPosition,
            bool[,] enemies,
            bool[,] chests,
            bool[,] stairs,
            int levelIndex)
        {
           Width = width;
            Height = height;
            this.walls = walls;
            LevelName = levelName;
            EnemyLevel = enemyLevel;
            PlayerStartPosition = playerStartPosition;
            this.enemies = enemies;
            this.chests = chests;
            this.stairs = stairs;
            LevelIndex = levelIndex;
        }

        public int Width;
        public int Height;
        public Vector2 PlayerStartPosition;

        public bool[,] walls;
        public bool[,] enemies;
        public bool[,] chests;
        public bool[,] stairs;
        public string LevelName;
        public int EnemyLevel;
        public int LevelIndex;
        
    }
}
