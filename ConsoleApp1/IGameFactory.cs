namespace ConsoleApp1
{
    public interface IGameFactory
    {
        List<Archer> CreateArchers(int count);
        List<Healer> CreateHealers(int count);
        List<Monster> CreateMonsters(int count);
    }
}
