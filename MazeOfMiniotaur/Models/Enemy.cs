namespace MazeOfMiniotaur.Models
{
    public class EnemyData
    {
        public int Level { get; set; } = 0;
        public string Name { get; set; } = "";
        public int MaxHP { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public Die AttackDie { get; set; } = new Die(DieType.D4);
    }

    public class EnemyInstance
    {
        public Die AttackDie { get; }
        public EnemyData Data { get; }
        public int CurrentHP { get; set; }
        public int Defense { get; set; }
        public int Attack { get; set; }

        public EnemyInstance(EnemyData data)
        {
            Data = data;
            CurrentHP = data.MaxHP;
            Defense = 1;
            AttackDie = data.AttackDie;
        }

        public void TakeDamage(int damage)
        {
            int effectiveDamage = Math.Max(damage - Defense, 0);
            CurrentHP -= effectiveDamage;
            if (CurrentHP < 0)
            {
                CurrentHP = 0;
            }

        }

        public int AttackPlayer(Player target)
        {
            var damage = AttackDie.Roll() + Attack;
            target.TakeDamage(damage);
            return damage;
        }

        public List<EnemyInstance> EnemyList => GenerateEnemies();

        private List<EnemyInstance> GenerateEnemies()
        {
            var enemies = new List<EnemyInstance>
        {
            new EnemyInstance(new EnemyData { Level = 1, Name = "Rat", MaxHP = 15, Attack = 3, Defense = 1, AttackDie = new Die(DieType.D4) }),
            new EnemyInstance(new EnemyData { Level = 1, Name = "Bat", MaxHP = 15, Attack = 1, Defense = 0, AttackDie = new Die(DieType.D4) }),
            new EnemyInstance(new EnemyData { Level = 1, Name = "Viper", MaxHP = 10, Attack = 4, Defense = 1, AttackDie = new Die(DieType.D6) }),

            new EnemyInstance(new EnemyData { Level = 2, Name = "Harpy", MaxHP = 30, Attack = 2, Defense = 1, AttackDie = new Die(DieType.D8) }),
            new EnemyInstance(new EnemyData { Level = 2, Name = "Wolf", MaxHP = 25, Attack = 4, Defense = 1, AttackDie = new Die(DieType.D8) }),
            new EnemyInstance(new EnemyData { Level = 2, Name = "Hydra", MaxHP = 40, Attack = 6, Defense = 1, AttackDie = new Die(DieType.D8) }),

            new EnemyInstance(new EnemyData { Level = 3, Name = "Cerberos", MaxHP = 15, Attack = 2, Defense = 2, AttackDie = new Die(DieType.D10) }),
            new EnemyInstance(new EnemyData { Level = 3, Name = "Wolf", MaxHP = 25, Attack = 4, Defense = 1, AttackDie = new Die(DieType.D8) }),
            new EnemyInstance(new EnemyData { Level = 3, Name = "Medusa", MaxHP = 60, Attack = 2, Defense = 3, AttackDie = new Die(DieType.D12) }),

            new EnemyInstance(new EnemyData { Level = 4, Name = "Minotaur", MaxHP = 70, Attack = 2, Defense = 1, AttackDie = new Die(DieType.D20) })
        };
            return enemies;
        }
    }

}
