using System;
using System.Collections.Generic;
using System.Text;

namespace desing_patters.Strategy.Example.Strategies
{
    public interface IStrategy
    {
        /// Método que se encargará de ejecutar el algoritmo estrategico
        string execute(int a, int b);
    }
}
