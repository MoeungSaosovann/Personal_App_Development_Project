using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace carDealer_Management_System.Model
{
    public class Stock
    {
        public int StockId { get; set; }
        public int Quantity { get; set; }
        public int StoreId { get; set; }
        public String StoreName { get; set; }
        public int ProductId { get; set; }
        public String ProductName { get; set; }
    }
}
