namespace MazeOfMiniotaur
{
    public class Die
    {
        public Die(DieType type)
        {
            Type = type;
        }
        public DieType Type { get; set; }
        public int Roll()
        {
            switch (Type)
            {
                case DieType.D4:
                    return Random.Shared.Next(1, 5);
                case DieType.D6:
                    return Random.Shared.Next(1, 7);
                case DieType.D8:
                    return Random.Shared.Next(1, 9);
                case DieType.D10:
                    return Random.Shared.Next(1, 11);
                case DieType.D12:
                    return Random.Shared.Next(1, 13);
                case DieType.D20:
                    return Random.Shared.Next(1, 21);
                default:
                    return 0;
            }
        }
    }

    public enum DieType
    {
        D4,
        D6,
        D8,
        D10,
        D12,
        D20
    }
}
