namespace MazeOfMiniotaur.Models;

public class EnemyInstance : Entity
{
    public string AsciiArt { get; set; } = @"
         ,     ,
        (\____/)
         (_oo_)
           (O)
         __||__ ";


    public List<EnemyInstance> EnemyList => GenerateEnemies();

    private List<EnemyInstance> GenerateEnemies()
    {
        var enemies = new List<EnemyInstance>
    {
        new EnemyInstance { Level = 1, Name = "Rat", MaxHp = 15, CurrentHp = 15, Attack = 3, Defense = 1, AttackDie = new Die(DieType.D4), AsciiArt = UiComponetns.EnemyRatAsciiArt },
        new EnemyInstance { Level = 1, Name = "Bat", MaxHp = 15, CurrentHp = 15, Attack = 1, Defense = 0, AttackDie = new Die(DieType.D4), AsciiArt = UiComponetns.EnemyBatAsciiArt },
        new EnemyInstance { Level = 1, Name = "Viper", MaxHp = 10, CurrentHp = 10, Attack = 4, Defense = 1, AttackDie = new Die(DieType.D6), AsciiArt = UiComponetns.EnemyViperAsciiArt },

        new EnemyInstance { Level = 2, Name = "Harpy", MaxHp = 30, CurrentHp = 30, Attack = 2, Defense = 1, AttackDie = new Die(DieType.D6), AsciiArt = UiComponetns.EnemyHarpyAsciiArt },
        new EnemyInstance { Level = 2, Name = "Wolf", MaxHp = 25, CurrentHp = 25, Attack = 4, Defense = 3, AttackDie = new Die(DieType.D6), AsciiArt = UiComponetns.EnemyWolfAsciiArt },
        new EnemyInstance { Level = 2, Name = "Hydra", MaxHp = 30, CurrentHp = 30, Attack = 6, Defense = 2, AttackDie = new Die(DieType.D6), AsciiArt = UiComponetns.EnemyHydraAsciiArt },

        new EnemyInstance { Level = 3, Name = "Cerberos", MaxHp = 15, CurrentHp = 15, Attack = 4, Defense = 2, AttackDie = new Die(DieType.D10), AsciiArt = UiComponetns.EnemyCerberosAsciiArt },
        new EnemyInstance { Level = 3, Name = "Wolf", MaxHp = 25, CurrentHp = 25, Attack = 4, Defense = 3, AttackDie = new Die(DieType.D8), AsciiArt = UiComponetns.EnemyWolfAsciiArt },
        new EnemyInstance { Level = 3, Name = "Medusa", MaxHp = 60, CurrentHp = 60, Attack = 2, Defense = 3, AttackDie = new Die(DieType.D12), AsciiArt = UiComponetns.EnemyMedusaAsciiArt },

        new EnemyInstance { Level = 4, Name = "Minotaur", MaxHp = 100, CurrentHp = 100, Attack = 3, Defense = 4, AttackDie = new Die(DieType.D20), AsciiArt = UiComponetns.EnemyMinotaurAsciiArt }
    };
        return enemies;
    }
}
