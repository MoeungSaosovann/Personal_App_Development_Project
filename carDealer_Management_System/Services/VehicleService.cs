using carDealer_Management_System.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace carDealer_Management_System.Services
{
    public class VehicleService
    {
        clsGlobal global = new clsGlobal();

        public  List<Vehicle> GetAll()
        {
            List<Vehicle> vehicles = new List<Vehicle> ();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "production.Vehicle_GetAll";
                cmd.Connection = global.connection();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Vehicle vehicle = new Vehicle();
                    vehicle.VehicleId = Convert.ToInt32(dr["vehicle_id"]);
                    vehicle.ProductName = dr["product_name"].ToString();
                    vehicle.SupplierName = dr["supplier_name"].ToString();
                    vehicle.StoreName = dr["store_name"].ToString();
                    vehicle.VIN = dr["vin"].ToString().Trim();
                    vehicle.EngineNum = dr["engine_number"].ToString();
                    vehicle.Color = dr["color"].ToString();
                    vehicle.PurchasePrice = Convert.ToInt32(dr["pruchase_price"]);
                    vehicle.VehicleStatus = dr["vehicle_status"].ToString();
                    vehicles.Add(vehicle);

                }
                dr.Close();
                cmd.Dispose();
            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.Message);
            }
            return vehicles;
    }
}
