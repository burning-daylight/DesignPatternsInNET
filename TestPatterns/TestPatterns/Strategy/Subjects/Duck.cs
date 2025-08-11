using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestPatterns.Strategy
{
    internal abstract class Duck
    {
        protected IFlyable flyBehavior;
        protected IQuackable quackBehavior;

        public void Fly() => flyBehavior.Fly();
        public void Quack() => quackBehavior.Quack();
        public abstract void Display();
        public void SetFlyBehavior(IFlyable flyBehavior) => this.flyBehavior = flyBehavior;
        public void SetQuackBehavior(IQuackable quackBehavior) => this.quackBehavior = quackBehavior;
    }
}
