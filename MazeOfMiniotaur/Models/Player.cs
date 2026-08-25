using System;
using System.Collections.Generic;
using System.Text;

namespace MazeOfMiniotaur.Models
{
    public class Player
    {
        public Player(string heroName)
        {
            Name = heroName;
            CurrentHp = 50;
            Level = 1;
            Xp = 0;
            MaxHp = 50;
            Attack = 2;
            Defense = 1;
        }

        public string Name { get; set; } = "";
        public int CurrentHp { get; set; } = 0;
        public int Level { get; set; } = 1;
        public int Xp { get; set; } = 0;
        public int MaxHp { get; set; } = 50;
        public int Attack { get; set; } = 2;
        public int Defense { get; set; } = 1;
        public bool IsDead { get; set; } = false;
        public Weapon Weapon
        {
            get => _weapon ?? new Weapon(new WeaponData()).WeaponList[0];
            set => _weapon = value;
        }
        private Weapon? _weapon;

        public void LevelUp()
        {
            Level++;
            MaxHp += Random.Shared.Next(1, 11);
            CurrentHp = MaxHp;
            Attack += Random.Shared.Next(1, 3);
            Defense += Random.Shared.Next(1, 3);
        }

        public void TakeDamage(int damage)
        {
            int effectiveDamage = Math.Max(damage - Defense, 0);
            CurrentHp -= effectiveDamage;
            if (CurrentHp < 0)
            {
                CurrentHp = 0;
            }
        }

        public void GainXp(int xp)
        {
            Xp += xp;
            if (Xp >= Level * 20)
            {
                LevelUp();
                Xp = 0;
            }
        }

        public int AttackEnemy(EnemyInstance target)
        {
            var damage = Weapon.Data.AttackDie.Roll() + Attack;
            target.TakeDamage(damage);
            return damage;
        }
    }
}
