// See https://aka.ms/new-console-template for more information
using TestPatterns.Singleton;
using TestPatterns.Strategy;
using TestPatterns.Strategy.Behaviors;

Console.WriteLine("Hello, World!");

Duck duck = new MallardDuck();
duck.Fly();
duck.Quack();

duck.SetQuackBehavior(new SilentQuack());
duck.SetFlyBehavior(new FlyNoWay());
duck.Fly();
duck.Quack();

Singleton.Instance.Print();
SingletonLazy.Instance.Print();