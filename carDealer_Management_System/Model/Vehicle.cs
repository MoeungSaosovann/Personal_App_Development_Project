using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace carDealer_Management_System.Model
{
    public class Vehicle
    {
        public int VehicleId { get; set; }

        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public int StoreId { get; set; }
        public string StoreName { get; set; }

        public string VIN { get; set; }
        public string EngineNum { get; set; }
        public string Color { get; set; }
        public Decimal PurchasePrice { get; set; }
        public string VehicleStatus { get; set; }
    }
}
