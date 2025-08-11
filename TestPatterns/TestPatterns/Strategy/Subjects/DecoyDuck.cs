using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestPatterns.Strategy.Behaviors;

namespace TestPatterns.Strategy.Subjects
{
    internal class DecoyDuck : Duck
    {
        public DecoyDuck() 
        {
            flyBehavior = new FlyNoWay();
            quackBehavior = new SilentQuack();
        }

        public override void Display()
        {
            Console.WriteLine("I'm decoy duck");
        }
    }
}
