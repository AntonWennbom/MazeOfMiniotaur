using System.Numerics;

namespace MazeOfMiniotaur.LevelData;

public class Level
{
    public Level(
       int width,  
        int height, 
        string levelName,
        int enemyLevel,
        Vector2 playerStartPosition,
        MapTileType[,] tileType,
        int levelIndex)
    {
       Width = width;
        Height = height;
        LevelName = levelName;
        EnemyLevel = enemyLevel;
        PlayerStartPosition = playerStartPosition;
        mapTileTypes = tileType;
        LevelIndex = levelIndex;
    }

    public int Width;
    public int Height;
    public Vector2 PlayerStartPosition;
    public MapTileType[,] mapTileTypes;
    public string LevelName;
    public int EnemyLevel;
    public int LevelIndex;
    
}

public enum MapTileType
{
    Empty,
    Wall,
    PlayerStart,
    Enemy,
    Chest,
    Stairs
}
