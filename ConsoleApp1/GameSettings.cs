namespace ConsoleApp1
{
    public sealed class GameSettings
    {
        private static readonly GameSettings _instance = new GameSettings();

        private GameSettings()
        {
        }

        public static GameSettings Instance => _instance;
        public int ArcherHealth => 100;
        public int ArcherArrows => 10;
        public int HealerHealth => 80;
        public int HealAmount => 25;
        public int MonsterHealth => 250;
        public int PreciseDamage => 20;
        public int PreciseHitChance => 85;
        public int VagueDamage => 35;
        public int VagueHitChance => 55;
        public int RapidDamage => 12;
        public int RapidHitChance => 95;
        public int MonsterMinDamage => 10;
        public int MonsterMaxDamage => 45;
    }
}
