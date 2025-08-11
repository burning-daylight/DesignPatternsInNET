using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestPatterns.Decorator
{
    internal abstract class CondimentDecorator : Beverage
    {
        protected Beverage beverage;

        public virtual new string GetDescription()
        {
            return $"{beverage.GetDescription()}, {description}";
        }
    }
}