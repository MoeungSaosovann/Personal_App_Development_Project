using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace carDealer_Management_System.Model
{
    public class Product
    {
        public int ProductId { get; set; }
        public String ProductName { get; set; }
        public int BrandId { get; set; }
        public String BrandName { get; set; }
        public int CategoryId { get; set; }
        public String CategoryName { get; set; }
        public int ModelYear { get; set; }
        public decimal ListPrice { get; set; }
    }
}
