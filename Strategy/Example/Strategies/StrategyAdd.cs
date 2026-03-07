using System;
using System.Collections.Generic;
using System.Text;

namespace desing_patters.Strategy.Example.Strategies
{
    public class StrategyAdd : IStrategy
    {
        public string execute(int a, int b)
        {
            return $"Ejecución de la estrategia de suma: {a + b}";
        }
    }
}
