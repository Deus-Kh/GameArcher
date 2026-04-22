using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public interface ICharacter
    {
        string Name { get; }
        int Health { get; }
        int MaxHealth { get; }
        bool IsDead { get; }

        void TakeDamage(int damage);
        void Heal(int amount);
    }
}
