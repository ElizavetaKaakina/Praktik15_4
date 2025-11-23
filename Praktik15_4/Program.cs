using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktik15_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Warrior warrior = new Warrior();
            Mage mage = new Mage();

            IAttacker[] attackers = { warrior, mage };
            foreach (IAttacker attacker in attackers)
            {
                attacker.Attack();
            }

            IHealer[] healers = { mage };
            foreach (IHealer healer in healers)
            {
                healer.Heal();
            }
        }
    }
}
