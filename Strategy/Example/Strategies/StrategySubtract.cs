using System;
using System.Collections.Generic;
using System.Text;

namespace desing_patters.Strategy.Example.Strategies
{
    public class StrategySubtract : IStrategy
    {
        public string execute(int a, int b)
        {
            return $"Ejecución de la estrategia de resta: {a - b}";
        }
    }
}
