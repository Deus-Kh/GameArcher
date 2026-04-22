namespace ConsoleApp1
{
    public class RapidAttack : IAttackStrategy
    {
        public void Execute(ICharacter attacker, ICharacter target)
        {
            int chance = Random.Shared.Next(1, 101);
            int hitChance = GameSettings.Instance.RapidHitChance;

            if (chance > hitChance)
            {
                Console.WriteLine($"{attacker.Name} uses rapid attack, but misses.");
                return;
            }

            int damage = GameSettings.Instance.RapidDamage;
            target.TakeDamage(damage);
            Console.WriteLine($"{attacker.Name} uses rapid attack and deals {damage} damage to {target.Name}.");
        }
    }
}
