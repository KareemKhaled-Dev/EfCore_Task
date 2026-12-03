using System;
using System.Collections.Generic;
using System.Text;

namespace P02_SalesDatabase.Models
{
    internal class Customer
    {
        public int CustomerID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string CreaditCardNumber { get; set; }
        public decimal Salary { get; set; }

    }
}
