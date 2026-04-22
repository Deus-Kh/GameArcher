namespace ConsoleApp1
{
    public interface ITargetSelector
    {
        ICharacter? SelectTarget(IEnumerable<ICharacter> characters);
    }
}
