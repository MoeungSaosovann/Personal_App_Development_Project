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
    public class CategoriesService
    {
        clsGlobal global = new clsGlobal();

        public DataTable GetAllCategories()
        {
            DataTable dt = new DataTable();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.GetAllCategories";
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

        public void Insert(string categories_name)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.InsertCategories";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@categories_name", SqlDbType.NVarChar, 100).Value = categories_name;
                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public void Update(int category_id, string categories_name)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.UpdateCategories";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@categories_id", SqlDbType.Int).Value = category_id;
                cmd.Parameters.Add("@categories_name", SqlDbType.NVarChar, 100).Value = categories_name;
                cmd.ExecuteNonQuery();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public void Delete(int category_id)
        {
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.DeleteCategories";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@categories_id", SqlDbType.Int).Value = category_id;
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
