using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopApp.Core.Models
{
    public class Stock
    {
        public int StockId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; } = 0;
        public DateTime LastUpdated { get; set; } = DateTime.Now;

        public Product? Product { get; set; }
    }
}
