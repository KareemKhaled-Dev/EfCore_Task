using System;
using System.Collections.Generic;
using System.Text;

namespace P02_SalesDatabase.Models
{
    internal class Product
    {
        public int ProductId { get; set; }
        
        public string Name { get; set; }
        public float Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Salary { get; set; }

        public string Description { get; set; }

    }
}
