namespace MazeOfMiniotaur.Models
{
    public class EnemyInstance : Entity
    {
        public string AscciiArt { get; set; } = @"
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
            new EnemyInstance { Level = 1, Name = "Rat", MaxHp = 15, CurrentHp = 15, Attack = 3, Defense = 1, AttackDie = new Die(DieType.D4), AscciiArt = UiComponetns.EnemyRatAscciArt },
            new EnemyInstance { Level = 1, Name = "Bat", MaxHp = 15, CurrentHp = 15, Attack = 1, Defense = 0, AttackDie = new Die(DieType.D4), AscciiArt = UiComponetns.EnemyBatAscciArt },
            new EnemyInstance { Level = 1, Name = "Viper", MaxHp = 10, CurrentHp = 10, Attack = 4, Defense = 1, AttackDie = new Die(DieType.D6), AscciiArt = UiComponetns.EnemyViperAscciArt },

            new EnemyInstance { Level = 2, Name = "Harpy", MaxHp = 30, CurrentHp = 30, Attack = 2, Defense = 1, AttackDie = new Die(DieType.D6), AscciiArt = UiComponetns.EnemyHarpyAscciArt },
            new EnemyInstance { Level = 2, Name = "Wolf", MaxHp = 25, CurrentHp = 25, Attack = 4, Defense = 3, AttackDie = new Die(DieType.D6), AscciiArt = UiComponetns.EnemyWolfAscciArt },
            new EnemyInstance { Level = 2, Name = "Hydra", MaxHp = 30, CurrentHp = 30, Attack = 6, Defense = 2, AttackDie = new Die(DieType.D6), AscciiArt = UiComponetns.EnemyHydraAscciArt },

            new EnemyInstance { Level = 3, Name = "Cerberos", MaxHp = 15, CurrentHp = 15, Attack = 4, Defense = 2, AttackDie = new Die(DieType.D10), AscciiArt = UiComponetns.EnemyCerberosAscciArt },
            new EnemyInstance { Level = 3, Name = "Wolf", MaxHp = 25, CurrentHp = 25, Attack = 4, Defense = 3, AttackDie = new Die(DieType.D8), AscciiArt = UiComponetns.EnemyWolfAscciArt },
            new EnemyInstance { Level = 3, Name = "Medusa", MaxHp = 60, CurrentHp = 60, Attack = 2, Defense = 3, AttackDie = new Die(DieType.D12), AscciiArt = UiComponetns.EnemyMedusaAscciArt },

            new EnemyInstance { Level = 4, Name = "Minotaur", MaxHp = 100, CurrentHp = 100, Attack = 3, Defense = 4, AttackDie = new Die(DieType.D20), AscciiArt = UiComponetns.EnemyMinotaurAscciArt }
        };
            return enemies;
        }
    }

}
