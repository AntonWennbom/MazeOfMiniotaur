using System.Numerics;

namespace MazeOfMiniotaur.LevelData;

public class LevelGenerator
{
    public Level GenerateLevel(LevelSettings levelSettings)
    {
        var parsedLevel = ParseAsciiMap(levelSettings.map);

        return new Level(
            parsedLevel.Width,
            parsedLevel.Height,
            levelSettings.LevelName,
            levelSettings.EnemyLevel,
            parsedLevel.PlayerStart ?? new Vector2(1, 1),
            parsedLevel.MapTileTypes,
            levelSettings.LevelIndex);
    }


    static ParsedLevel ParseAsciiMap(string ascii)
    {
        var level = new ParsedLevel();
        var lines = ascii.Trim().Split('\n');

        for (int y = 0; y < lines.Length; y++)
        {
            for (int x = 0; x < lines[y].Length; x++)
            {
                char tile = lines[y][x];

                switch (tile)
                {
                    case '#': level.Walls.Add(new Vector2(x, y)); break;
                    case 'M': level.Monsters.Add(new Vector2(x, y)); break;
                    case 'C': level.Chests.Add(new Vector2(x, y)); break;
                    case 'T': level.Stairs = new Vector2(x, y); break;
                    case 'S': level.PlayerStart = new Vector2(x, y); break;
                }
            }
        }

        return level;
    }

    internal class ParsedLevel
    {
        public List<Vector2> Walls { get; } = new();
        public List<Vector2> Monsters { get; } = new();
        public List<Vector2> Chests { get; } = new();
        public Vector2? Stairs { get; set; }
        public Vector2? PlayerStart { get; set; }
        public MapTileType[,] MapTileTypes
        {
            get
            {
                if (Walls.Count == 0) return new MapTileType[0, 0];
                int width = (int)Walls.Max(w => w.X) + 1;
                int height = (int)Walls.Max(w => w.Y) + 1;
                var mapTileTypes = new MapTileType[width, height];
                foreach (var wall in Walls)
                {
                    mapTileTypes[(int)wall.X, (int)wall.Y] = MapTileType.Wall;
                }
                foreach (var monster in Monsters)
                {
                    mapTileTypes[(int)monster.X, (int)monster.Y] = MapTileType.Enemy;
                }
                foreach (var chest in Chests)
                {
                    mapTileTypes[(int)chest.X, (int)chest.Y] = MapTileType.Chest;
                }
                if (Stairs != null)
                {
                    mapTileTypes[(int)Stairs.Value.X, (int)Stairs.Value.Y] = MapTileType.Stairs;
                }
                if (PlayerStart != null)
                {
                    mapTileTypes[(int)PlayerStart.Value.X, (int)PlayerStart.Value.Y] = MapTileType.PlayerStart;
                }

                return mapTileTypes;
            }
        }
       
        public int Height => Walls.Count > 0 ? (int)Walls.Max(w => w.Y) + 1 : 0;
        public int Width => Walls.Count > 0 ? (int)Walls.Max(w => w.X) + 1 : 0;
    }

}
