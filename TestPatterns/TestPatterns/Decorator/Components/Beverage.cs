using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestPatterns.Decorator
{
    internal abstract class Beverage
    {
        protected string description = "Unknown beverage";
        protected double cost = 0;

        public virtual string GetDescription() => description;
        public abstract double Cost();
    }
}
