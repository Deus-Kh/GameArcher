namespace ConsoleApp1
{
    public class Archer : ICharacter, IAttacker
    {
        public Archer(string name, int health, int arrows)
        {
            Name = name;
            Health = health;
            MaxHealth = health;
            Arrows = arrows;
        }

        public string Name { get; }
        public int Health { get; private set; }
        public int MaxHealth { get; }
        public int Arrows { get; private set; }
        public bool IsDead => Health <= 0;
        public void Attack(ICharacter target, IAttackStrategy strategy)
        {
            if (IsDead)
            {
                Console.WriteLine($"{Name} cannot attack because they are defeated.");
                return;
            }

            if (Arrows <= 0)
            {
                Console.WriteLine($"{Name} has no arrows left.");
                return;
            }

            Arrows--;
            strategy.Execute(this, target);
            Console.WriteLine($"{Name} has {Arrows} arrows left.");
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
