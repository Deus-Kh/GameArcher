namespace ConsoleApp1
{
    public class Healer : ICharacter, IHealer
    {
        private readonly int _healAmount;

        public Healer(string name, int health, int healAmount)
        {
            Name = name;
            Health = health;
            MaxHealth = health;
            _healAmount = healAmount;
        }

        public string Name { get; }
        public int Health { get; private set; }
        public int MaxHealth { get; }
        public bool IsDead => Health <= 0;

        public void HealTarget(ICharacter target)
        {
            if (IsDead)
            {
                Console.WriteLine($"{Name} cannot heal because they are defeated.");
                return;
            }

            if (target.IsDead)
            {
                Console.WriteLine($"{Name} cannot heal {target.Name} because they are defeated.");
                return;
            }

            int healthBeforeHeal = target.Health;
            target.Heal(_healAmount);
            int restoredHealth = target.Health - healthBeforeHeal;

            if (restoredHealth == 0)
            {
                Console.WriteLine($"{Name} tries to heal {target.Name}, but no healing is needed.");
                return;
            }

            Console.WriteLine($"{Name} heals {target.Name} for {restoredHealth} HP.");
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

            if (IsDead)
            {
                return;
            }

            Health = Math.Min(MaxHealth, Health + amount);
        }
    }
}
