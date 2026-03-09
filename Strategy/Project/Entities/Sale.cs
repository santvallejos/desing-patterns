using System;
using System.Collections.Generic;
using System.Text;

namespace desing_patters.Strategy.Project.Entities
{
    public class Sale
    {
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public double Price { get; set; }
        public double Total
        { 
            get { return Quantity * Price; }
        }
    }
}
