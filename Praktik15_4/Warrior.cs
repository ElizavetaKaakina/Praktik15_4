using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praktik15_4
{
    internal class Warrior : IAttacker
    {
        public void Attack() => Console.WriteLine("Воин наносит мощный удар!");
    }
}
