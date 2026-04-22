using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class VagueAttack : IAttackStrategy
    {
        public void Execute(ICharacter attacker, ICharacter target)
        {
            int chance = Random.Shared.Next(1, 101);
            int hitChance = GameSettings.Instance.VagueHitChance;

            if (chance > hitChance)
            {
                Console.WriteLine($"{attacker.Name} uses vague attack, but misses.");
                return;
            }

            int damage = GameSettings.Instance.VagueDamage;
            target.TakeDamage(damage);
            Console.WriteLine($"{attacker.Name} uses vague attack and deals {damage} damage to {target.Name}.");
        }
    }
}
