namespace ConsoleApp1
{
    public interface IInputReader
{
    IAttackStrategy ReadAttackStrategy(IAttackStrategy precise, IAttackStrategy vague, IAttackStrategy rapid);
    Monster ReadMonsterTarget(IReadOnlyList<Monster> aliveMonsters);
}
}