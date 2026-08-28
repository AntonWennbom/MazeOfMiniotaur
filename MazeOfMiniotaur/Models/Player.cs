namespace MazeOfMiniotaur.Models
{
    public class Player() : Entity
    {
        public Player CreateNewPlayer(string heroName)
        {
            Name = heroName;
            CurrentHp = 50;
            Level = 1;
            Xp = 0;
            MaxHp = 50;
            Attack = 3;
            Defense = 2;
            AttackDie = new Die(DieType.D4);
            return this;
        }

        public int Xp { get; set; } = 0;

        public void SetAttackDie(DieType dieType)
        {
            AttackDie = new Die(dieType);
        }

        public Weapon Weapon
        {
            get => _weapon ?? new Weapon().WeaponList[0];
            set
            {
                _weapon = value;
                AttackDie = _weapon.Data.AttackDie;
            }
        }
        private Weapon? _weapon;

        public void LevelUp()
        {
            Level++;
            MaxHp += Random.Shared.Next(5, 16);
            CurrentHp = MaxHp;
            Attack += Random.Shared.Next(1, 4);
            Defense += Random.Shared.Next(1, 3);
            Console.WriteLine($"Level Up => {Level}");
        }

        public void GainXp(int xp)
        {
            Console.WriteLine($"You gained {xp} XP!");
            Xp += xp;
            if (Xp >= Level * 20)
            {
                LevelUp();
                Xp = 0;
            }
        }
    }
}
