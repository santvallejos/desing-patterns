using System;
using System.Collections.Generic;
using System.Text;
using desing_patters.Strategy.Example.Strategies;

namespace desing_patters.Strategy.Example
{
    public class ExecuteExample
    {
        public static void Run()
        {
            var context = new Context();
            var a = 10;
            var b = 5;

            Console.WriteLine($"{a} {b}");

            context.setStrategy(new StrategyAdd());
            Console.WriteLine("Suma: " + context.executeStrategy(a, b));

            context.setStrategy(new StrategySubtract());
            Console.WriteLine("Resta: " + context.executeStrategy(a, b));

            context.setStrategy(new StrategyMultiply());
            Console.WriteLine("Multiplicación: " + context.executeStrategy(a, b));
        }
    }
}
