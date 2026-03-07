using System;
using System.Collections.Generic;
using System.Text;
using desing_patters.Strategy.Example.Strategies;

namespace desing_patters.Strategy.Example
{
    public class Context
    {
        /// Propiedad para asignar la estrategia que decidirá
        /// el algorimo strategico a ejecutar
        private IStrategy _strategy;

        public Context()
        { }

        /// Usualmente se realiza un setter para asignar la estrategia a ejecutar
        public void setStrategy(IStrategy strategy)
        {
            this._strategy = strategy; 
        }


        public string executeStrategy(int a, int b)
        {
            return this._strategy.execute(a, b);
        }
    }
}
