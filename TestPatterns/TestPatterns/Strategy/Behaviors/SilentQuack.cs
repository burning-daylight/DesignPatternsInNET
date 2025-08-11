using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestPatterns.Strategy.Behaviors
{
    internal class SilentQuack : IQuackable
    {
        public void Quack()
        {
            Console.WriteLine("No quack");
        }
    }
}
