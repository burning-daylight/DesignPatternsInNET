using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestPatterns.Strategy.Behaviors
{
    internal class Squick : IQuackable
    {
        void IQuackable.Quack()
        {
            Console.WriteLine("Squick");
        }
    }
}
