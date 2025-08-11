using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestPatterns.Strategy.Behaviors;

namespace TestPatterns.Strategy.Subjects
{
    internal class RedheadDuck : Duck
    {
        public RedheadDuck() 
        {
            flyBehavior = new FlyWithWings();
            quackBehavior = new Quack();
        }

        public override void Display()
        {
            Console.WriteLine("I'm Redhead duck");
        }
    }
}
