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
    public class StoreService
    {
        clsGlobal global = new clsGlobal();

        public List<Store> GetAll()
        {
            List<Store> Stores = new List<Store>();

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "sales.Stores_GetAll";
                cmd.Connection = global.connection();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Store store = new Store();
                    store.StoreId = Convert.ToInt32(dr["store_id"]);
                    store.StoreName = dr["store_name"].ToString();
                    store.Phone = Convert.ToInt32(dr["phone"]);
                    store.City = dr["city"].ToString();

                    Stores.Add(store);

                }
                dr.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return Stores;
        }

        public bool Insert(Store stores)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "sales.Stores_Insert";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@store_name", System.Data.SqlDbType.NVarChar, 150).Value = stores.StoreName;
                cmd.Parameters.Add("@phone", System.Data.SqlDbType.VarChar, 150).Value = stores.Phone;
                cmd.Parameters.Add("@city", System.Data.SqlDbType.NVarChar, 150).Value = stores.City;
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

        public bool Update(Store stores)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "sales.Stores_Update";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@store_id", System.Data.SqlDbType.Int).Value = stores.StoreId;
                cmd.Parameters.Add("@store_name", System.Data.SqlDbType.NVarChar, 150).Value = stores.StoreName;
                cmd.Parameters.Add("@phone", System.Data.SqlDbType.VarChar, 20).Value = stores.Phone;
                cmd.Parameters.Add("@city", System.Data.SqlDbType.NVarChar, 150).Value = stores.City;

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

        public bool Delete(int StoreId)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "sales.Stores_Delete";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@store_id", System.Data.SqlDbType.Int).Value = StoreId;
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
