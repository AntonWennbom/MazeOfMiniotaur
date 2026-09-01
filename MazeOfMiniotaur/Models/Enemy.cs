namespace MazeOfMiniotaur.Models;

public class EnemyInstance : Character
{
    public string AsciiArt { get; set; } = @"
         ,     ,
        (\____/)
         (_oo_)
           (O)
         __||__ ";

    public EnemyInstance Clone() => new()
    {
        Name = Name,
        Level = Level,
        Xp = Xp,
        MaxHp = MaxHp,
        CurrentHp = MaxHp, // always spawn at full health
        Attack = Attack,
        Defense = Defense,
        AttackDie = new Die(AttackDie.Type),
        AsciiArt = AsciiArt
    };
}
