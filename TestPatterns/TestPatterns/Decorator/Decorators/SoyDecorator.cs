using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestPatterns.Decorator.Decorators
{
    internal class SoyDecorator : CondimentDecorator
    {
        public SoyDecorator(Beverage beverage)
        {
            this.beverage = beverage;
            cost = 0.3;
            description = ", Soy";
        }

        public override double Cost()
        {
            return beverage.Cost() + cost;
        }

        public override string GetDescription()
        {
            return $"{beverage.GetDescription()} {description}";
        }
    }
}
