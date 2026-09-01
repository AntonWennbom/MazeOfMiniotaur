namespace MazeOfMiniotaur.Models;

internal static class EnemyFactory
{
    private static readonly List<EnemyInstance> _templates = CreateEnemyTemplates();

    public static List<EnemyInstance> GetEnemiesForLevel(int level) =>
        [.. _templates.Where(e => e.Level == level).Select(e => e.Clone())];

    private static List<EnemyInstance> CreateEnemyTemplates() =>
    [
        new EnemyInstance { Level = 1, Xp = 5, Name = "Rat", MaxHp = 15, CurrentHp = 15, Attack = 3, Defense = 1, AttackDie = new Die(DieType.D4), AsciiArt = UiComponetns.EnemyRatAsciiArt },
        new EnemyInstance { Level = 1, Xp = 5, Name = "Bat", MaxHp = 15, CurrentHp = 15, Attack = 1, Defense = 0, AttackDie = new Die(DieType.D4), AsciiArt = UiComponetns.EnemyBatAsciiArt },
        new EnemyInstance { Level = 1, Xp = 6, Name = "Viper", MaxHp = 10, CurrentHp = 10, Attack = 4, Defense = 1, AttackDie = new Die(DieType.D6), AsciiArt = UiComponetns.EnemyViperAsciiArt },

        new EnemyInstance { Level = 2, Xp = 15, Name = "Harpy", MaxHp = 30, CurrentHp = 30, Attack = 2, Defense = 1, AttackDie = new Die(DieType.D6), AsciiArt = UiComponetns.EnemyHarpyAsciiArt },
        new EnemyInstance { Level = 2, Xp = 10, Name = "Wolf", MaxHp = 25, CurrentHp = 25, Attack = 4, Defense = 3, AttackDie = new Die(DieType.D6), AsciiArt = UiComponetns.EnemyWolfAsciiArt },
        new EnemyInstance { Level = 2, Xp = 15, Name = "Hydra", MaxHp = 30, CurrentHp = 30, Attack = 6, Defense = 2, AttackDie = new Die(DieType.D6), AsciiArt = UiComponetns.EnemyHydraAsciiArt },

        new EnemyInstance { Level = 3, Xp = 15, Name = "Cerberos", MaxHp = 15, CurrentHp = 15, Attack = 4, Defense = 2, AttackDie = new Die(DieType.D10), AsciiArt = UiComponetns.EnemyCerberosAsciiArt },
        new EnemyInstance { Level = 3, Xp = 15, Name = "Wolf", MaxHp = 25, CurrentHp = 25, Attack = 4, Defense = 3, AttackDie = new Die(DieType.D8), AsciiArt = UiComponetns.EnemyWolfAsciiArt },
        new EnemyInstance { Level = 3, Xp = 20, Name = "Medusa", MaxHp = 60, CurrentHp = 60, Attack = 2, Defense = 3, AttackDie = new Die(DieType.D12), AsciiArt = UiComponetns.EnemyMedusaAsciiArt },

        new EnemyInstance { Level = 4, Xp = 50, Name = "Minotaur", MaxHp = 100, CurrentHp = 150, Attack = 6, Defense = 6, AttackDie = new Die(DieType.D20), AsciiArt = UiComponetns.EnemyMinotaurAsciiArt }
    ];
}