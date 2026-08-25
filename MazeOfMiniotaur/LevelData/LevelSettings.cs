using System.Numerics;

namespace MazeOfMiniotaur.LevelData
{
    public class LevelSettings
    {
        public string LevelName { get; init; } = "";
        public int Width { get; init; }
        public int Height { get; init; }

        public string map { get; init; } = "";

        public int EnemyLevel { get; init; } = 0;
        public int LevelIndex { get; init; } = 0;
    }
}
