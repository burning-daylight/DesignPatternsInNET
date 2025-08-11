using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestPatterns.Singleton
{
    internal class SingletonLazy
    {
        private static Lazy<SingletonLazy> instance = new Lazy<SingletonLazy>(() => new SingletonLazy());
        public static SingletonLazy Instance => instance.Value;

        private SingletonLazy() { }

        public void Print() => Console.WriteLine("I'm lazy singleton");
    }
}
