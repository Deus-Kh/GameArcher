namespace ConsoleApp1
{
    public class CharacterFactory : IGameFactory
    {
        private readonly GameSettings _settings;

        public CharacterFactory()
        {
            _settings = GameSettings.Instance;
        }

        public List<Archer> CreateArchers(int count)
        {
            return Enumerable.Range(1, count)
                .Select(index => CreateArcher($"Archer {index}"))
                .ToList();
        }

        public List<Healer> CreateHealers(int count)
        {
            return Enumerable.Range(1, count)
                .Select(index => new Healer($"Healer {index}", _settings.HealerHealth, _settings.HealAmount))
                .ToList();
        }

        public List<Monster> CreateMonsters(int count)
        {
            return Enumerable.Range(1, count)
                .Select(index => new Monster($"Monster {index}", _settings.MonsterHealth))
                .ToList();
        }

        private Archer CreateArcher(string name)
        {
            return new Archer(
                name,
                _settings.ArcherHealth,
                _settings.ArcherArrows);
        }
    }
}
