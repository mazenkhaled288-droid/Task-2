using System;
using System.Collections.Generic;
using System.Text;

namespace Task_2.SalesDatabase.Models
{
    internal class Store
    {
        public class Store
        {
            public int StoreId { get; set; }
            public string Name { get; set; } = null!;

            public ICollection<Sale> Sales { get; set; } = new List<Sale>();
        }
    }
}
