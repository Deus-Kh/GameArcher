using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public interface IAttacker
    {
        void Attack(ICharacter target, IAttackStrategy strategy);
    }
}
