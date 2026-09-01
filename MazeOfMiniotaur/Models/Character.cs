namespace MazeOfMiniotaur.Models;

public abstract class Character
{
    public string Name { get; set; } = "";
    public int Level { get; set; }
    public int Xp { get; set; }
    public int MaxHp { get; set; }
    public int CurrentHp { get; set; }
    public int Attack { get; set; }
    public int Defense { get; set; }
    public bool IsDead => CurrentHp <= 0;   
    public Die AttackDie { get; set; } = new Die(DieType.D4);

    virtual public void TakeDamage(int damage)
    {
        int effectiveDamage = Math.Max(damage - Defense, 0);
        CurrentHp -= effectiveDamage;
        if (CurrentHp <= 0)
        {
            CurrentHp = 0;
        }
    }

    virtual public int AttackTarget(Character target)
    {
        var damage = AttackDie.Roll() + Attack;
        target.TakeDamage(damage);
        return damage;
    }
}
