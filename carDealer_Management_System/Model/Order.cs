using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace carDealer_Management_System.Model
{
    public class Order
    {
        public int OrderId {  get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string OrderStatus { get; set; }
        public DateTime OrderDate { get; set; }
        public int StaffId { get; set; }
        public string StaffName { get; set; }
        public int StoreId { get; set; }
        public string StoreName { get; set; }
    }
}
