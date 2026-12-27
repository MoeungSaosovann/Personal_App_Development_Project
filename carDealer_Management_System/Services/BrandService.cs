using carDealer_Management_System.Forms;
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
    public class BrandService
    {
        clsGlobal global = new clsGlobal();

        public DataTable GetAllBrand()
        {
            DataTable dt = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.GetAllBrands";
                cmd.Connection = global.connection();
                SqlDataReader dr = cmd.ExecuteReader();
                dt.Load(dr);
                dr.Close();
                dr.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return dt;
        }

        public List<BrandModel> GetBrandByStore(int storeId)
        {
            List<BrandModel> brands = new List<BrandModel>();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "production.Brand_GetByStore";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@store_id", SqlDbType.Int).Value = storeId;
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    BrandModel brandModel = new BrandModel();
                    brandModel.BrandId = Convert.ToInt32(dr["brand_id"]);
                    brandModel.BrandName = dr["brand_name"].ToString();
                    brands.Add(brandModel);
                }
                dr.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return brands;
        }

       

        public void Insert(string brandname)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.InsertBrands";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@brandname", SqlDbType.NVarChar, 100).Value = brandname;
                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void Update(int brand_id, string brandname)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.UpdateBrand";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@brand_id", SqlDbType.Int).Value = brand_id;
                cmd.Parameters.Add("@brandname", SqlDbType.NVarChar, 100).Value = brandname;
                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public void Delete(int brand_id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.DeleteBrands";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@brand_id", SqlDbType.Int).Value = brand_id;
                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
