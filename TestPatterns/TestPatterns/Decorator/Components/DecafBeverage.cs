using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestPatterns.Decorator
{
    internal class DecafBeverage : Beverage
    {
        public DecafBeverage()
        {
            description = "Decaffenated Coffee";
        }

        public override double Cost()
        {
            return 1.05;
        }
    }
}
