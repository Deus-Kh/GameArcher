using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class PreciseAttack : IAttackStrategy
    {
        public void Execute(ICharacter attacker, ICharacter target)
        {
            int chance = Random.Shared.Next(1, 101);
            int hitChance = GameSettings.Instance.PreciseHitChance;

            if (chance > hitChance)
            {
                Console.WriteLine($"{attacker.Name} uses precise attack, but misses.");
                return;
            }

            int damage = GameSettings.Instance.PreciseDamage;
            target.TakeDamage(damage);
            Console.WriteLine($"{attacker.Name} uses precise attack and deals {damage} damage to {target.Name}.");
        }
    }
}
