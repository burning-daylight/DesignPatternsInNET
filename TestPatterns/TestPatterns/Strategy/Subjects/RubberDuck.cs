using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestPatterns.Strategy.Behaviors;

namespace TestPatterns.Strategy.Subjects
{
    internal class RubberDuck : Duck
    {
        public RubberDuck() 
        {
            flyBehavior = new FlyNoWay();
            quackBehavior = new Squick();
        }

        public override void Display()
        {
            Console.WriteLine("I'm rubber duck");
        }
    }
}
