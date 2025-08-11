using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestPatterns.Strategy.Behaviors;

namespace TestPatterns.Strategy
{
    internal class MallardDuck : Duck
    {
        public MallardDuck() 
        {
            flyBehavior = new FlyWithWings();
            quackBehavior = new Quack();
        }

        public override void Display()
        {
            Console.WriteLine("I'm Mallard duck");
        }
    }
}
