using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktik15_4
{
    internal class Mage : IAttacker, IHealer
    {
        public void Attack() => Console.WriteLine("Маг использует огненный шар!");
        public void Heal() => Console.WriteLine("Маг лечит союзников!");
    }
}
