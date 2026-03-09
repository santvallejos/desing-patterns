using System;
using System.Collections.Generic;
using System.Text;
using desing_patters.Strategy.Project.Entities;

namespace desing_patters.Strategy.Project.Strategies
{
    public interface IStrategy
    {
        public void process(IEnumerable<Sale> sales);
    }
}
