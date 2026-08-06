using System;
using System.Collections.Generic;
using System.Text;

namespace Task_2.SalesDatabase.Models
{
    internal class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = null!;
        public double Quantity { get; set; } 
        public decimal Price { get; set; }
        public string? Description { get; set; } 

     
        public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    }
}
