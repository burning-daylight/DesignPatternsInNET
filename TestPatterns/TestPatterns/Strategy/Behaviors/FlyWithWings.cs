using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestPatterns.Strategy.Behaviors
{
    internal class FlyWithWings : IFlyable
    {
        public void Fly()
        {
            Console.WriteLine("Fly with wings");
        }
    }
}
