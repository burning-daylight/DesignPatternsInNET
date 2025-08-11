using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestPatterns.Decorator
{
    internal class DarkRoastBeverage : Beverage
    {
        public DarkRoastBeverage()
        {
            description = "Dark Roast Coffee";
        }

        public override double Cost()
        {
            return 0.99;
        }
    }
}
