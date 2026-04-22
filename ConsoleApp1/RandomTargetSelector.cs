namespace ConsoleApp1
{
    public class RandomTargetSelector : ITargetSelector
    {
        public ICharacter? SelectTarget(IEnumerable<ICharacter> characters)
        {
            List<ICharacter> aliveCharacters = characters.Where(character => !character.IsDead).ToList();
            if (aliveCharacters.Count == 0)
            {
                return null;
            }

            int index = Random.Shared.Next(aliveCharacters.Count);
            return aliveCharacters[index];
        }
    }
}
