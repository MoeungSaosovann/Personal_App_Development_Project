using carDealer_Management_System.Model;
using System;
using System.Collections.Generic;
using System.Data;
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

        public List<Vehicle> GetAll()
        {
            List<Vehicle> vehicles = new List<Vehicle>();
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
                    vehicle.ProductId = Convert.ToInt32(dr["product_id"]);
                    vehicle.SupplierId = Convert.ToInt32(dr["supplier_id"]);
                    vehicle.StoreId = Convert.ToInt32(dr["store_id"]);
                    vehicle.ProductName = dr["product_name"].ToString();
                    vehicle.SupplierName = dr["supplier_name"].ToString();
                    vehicle.StoreName = dr["store_name"].ToString();
                    vehicle.VIN = dr["vin"].ToString().Trim();
                    vehicle.EngineNum = dr["engine_number"].ToString();
                    vehicle.Color = dr["color"].ToString();
                    vehicle.PurchasePrice = Convert.ToDecimal(dr["purchase_price"]);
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
        public List<Vehicle> GetByStoreAndProduct(int storeId, int productId)
        {
            List<Vehicle> vehicles = new List<Vehicle>();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.Vehicle_GetByStoreAndProduct";
                cmd.Connection = global.connection();

                cmd.Parameters.Add("@store_id", SqlDbType.Int).Value = storeId;
                cmd.Parameters.Add("@product_id", SqlDbType.Int).Value = productId;

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Vehicle vehicle = new Vehicle();
                    vehicle.ProductId = Convert.ToInt32(dr["product_id"]);
                    vehicle.ProductName = dr["product_name"].ToString();
                    vehicle.VehicleId = Convert.ToInt32(dr["vehicle_id"]);
                    vehicle.VIN = dr["vin"].ToString();
                    vehicle.EngineNum = dr["engine_number"].ToString();
                    vehicle.Color = dr["color"].ToString();
                    vehicle.PurchasePrice = Convert.ToDecimal(dr["purchase_price"]);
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

        public bool Insert(Vehicle vehicle)
        {
            bool result = false;

            try
            {
                SqlCommand cmd = new SqlCommand();

                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "production.Vehicle_Insert";
                cmd.Connection = global.connection();

                cmd.Parameters.Add("@product_id", System.Data.SqlDbType.Int).Value = vehicle.ProductId;
                cmd.Parameters.Add("@supplier_id", System.Data.SqlDbType.Int).Value = vehicle.SupplierId;
                cmd.Parameters.Add("@store_id", System.Data.SqlDbType.Int).Value = vehicle.StoreId;
                cmd.Parameters.Add("@vin", System.Data.SqlDbType.VarChar, 50).Value = vehicle.VIN;
                cmd.Parameters.Add("@engine_number", System.Data.SqlDbType.VarChar, 50).Value = vehicle.EngineNum;
                cmd.Parameters.Add("@color", System.Data.SqlDbType.NVarChar, 30).Value =vehicle.Color;
                cmd.Parameters.Add("@purchase_price", System.Data.SqlDbType.Decimal).Value = vehicle.PurchasePrice;
                cmd.Parameters.Add("@vehicle_status", System.Data.SqlDbType.VarChar, 20).Value = vehicle.VehicleStatus;
                cmd.ExecuteNonQuery();

                cmd.Dispose();

                result = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return result;
        }
        public bool Update(Vehicle vehicle)
        {
            bool result = false;

            try
            {
                SqlCommand cmd = new SqlCommand();

                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "production.Vehicle_Update";
                cmd.Connection = global.connection();

                cmd.Parameters.Add("@vehicle_id", System.Data.SqlDbType.Int).Value = vehicle.VehicleId;
                cmd.Parameters.Add("@product_id", System.Data.SqlDbType.Int).Value = vehicle.ProductId;
                cmd.Parameters.Add("@supplier_id", System.Data.SqlDbType.Int).Value = vehicle.SupplierId;
                cmd.Parameters.Add("@store_id", System.Data.SqlDbType.Int).Value = vehicle.StoreId;
                cmd.Parameters.Add("@vin", System.Data.SqlDbType.VarChar, 50).Value = vehicle.VIN;
                cmd.Parameters.Add("@engine_number", System.Data.SqlDbType.VarChar, 50).Value = vehicle.EngineNum;
                cmd.Parameters.Add("@color", System.Data.SqlDbType.NVarChar, 30).Value =vehicle.Color;
                cmd.Parameters.Add("@purchase_price", System.Data.SqlDbType.Decimal).Value = vehicle.PurchasePrice;
                cmd.Parameters.Add("@vehicle_status", System.Data.SqlDbType.VarChar, 20).Value = vehicle.VehicleStatus;
                cmd.ExecuteNonQuery();
                cmd.Dispose();

                result = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return result;
        }
        public bool Delete(int VehicleId)
        {
            bool result = false;

            try
            {
                SqlCommand cmd = new SqlCommand();

                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "production.Vehicle_Delete";
                cmd.Connection = global.connection();

                cmd.Parameters.Add("@vehicle_id", System.Data.SqlDbType.Int).Value = VehicleId;

                cmd.ExecuteNonQuery();
                cmd.Dispose();

                result = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return result;
        }
    }
}
