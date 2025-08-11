using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestPatterns.Singleton
{
    internal class Singleton
    {
        private static Singleton instance;
        public static Singleton Instance => instance ?? (instance = new Singleton());
        private Singleton() { }

        public void Print() => Console.WriteLine("I'm classic singleton");
    }
}
