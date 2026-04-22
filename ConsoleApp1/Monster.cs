namespace ConsoleApp1
{
    public class Monster : ICharacter
    {
        private readonly GameSettings _settings;

        public Monster(string name, int health)
        {
            Name = name;
            Health = health;
            MaxHealth = health;
            _settings = GameSettings.Instance;
        }

        public string Name { get; }
        public int Health { get; private set; }
        public int MaxHealth { get; }
        public bool IsDead => Health <= 0;
        public void Attack(ICharacter target)
        {
            if (IsDead)
            {
                return;
            }

            int damage = Random.Shared.Next(
                _settings.MonsterMinDamage,
                _settings.MonsterMaxDamage + 1);

            target.TakeDamage(damage);
            Console.WriteLine($"{Name} attacks {target.Name} and deals {damage} damage.");
        }

        public void TakeDamage(int damage)
        {
            if (damage < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(damage));
            }

            Health = Math.Max(0, Health - damage);
        }

        public void Heal(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }

            Health = Math.Min(MaxHealth, Health + amount);
        }
    }
}
