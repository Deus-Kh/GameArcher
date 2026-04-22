namespace ConsoleApp1
{
    public class GameSetup
    {
        public GameSetup(int archerCount, int healerCount, int monsterCount)
        {
            ArcherCount = archerCount;
            HealerCount = healerCount;
            MonsterCount = monsterCount;
        }

        public int ArcherCount { get; }
        public int HealerCount { get; }
        public int MonsterCount { get; }
    }
}
