using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;
using desing_patters.Strategy.Project.Entities;
using desing_patters.Strategy.Project.Strategies;

namespace desing_patters.Strategy.Project
{
    public class Context
    {
        private IStrategy? _strategy;

        public Context()
        { }

        public void setStrategy(IStrategy strategy)
        {
            this._strategy = strategy;
        }

        public void execute(IEnumerable<Sale> sales)
        {
            this._strategy!.process(sales);
        }
    }
}
