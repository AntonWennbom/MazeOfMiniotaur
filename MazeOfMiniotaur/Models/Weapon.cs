namespace MazeOfMiniotaur.Models
{
    public class Weapon
    {

        public List<Weapon> WeaponList => GenerateWeapons();
        private List<Weapon> GenerateWeapons()
        {
            var weapons = new List<Weapon>
        {
            new Weapon(){ Data = new WeaponData { Id = 0, Name = "Sword", AttackDie = new Die(DieType.D4 ) }},
            new Weapon(){ Data = new WeaponData { Id = 1, Name = "Axe", AttackDie = new Die(DieType.D6 ) }},
            new Weapon(){ Data = new WeaponData { Id = 2, Name = "Bow", AttackDie = new Die(DieType.D8 ) }},
            new Weapon(){ Data = new WeaponData { Id = 3, Name = "Silver Mace", AttackDie = new Die(DieType.D12 ) }}
        };
            return weapons;
        }

        public WeaponData Data { get; set; }

    }

    public class WeaponData
    {
        public int Id { get; set; } = 0;
        public string Name { get; set; } = "";
        public Die AttackDie { get; set; } = new Die(DieType.D4);
    }
}