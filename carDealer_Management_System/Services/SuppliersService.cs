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
    public class SuppliersService
    {
        clsGlobal global = new clsGlobal();
        public List<Supplier> GetAll()
        {
            List<Supplier> Suppliers = new List<Supplier>();

            try
            {
                SqlCommand cmd = new SqlCommand();

                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "production.Suppliers_GetAll";
                cmd.Connection = global.connection();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Supplier supplier = new Supplier();

                    supplier.SupplierId = Convert.ToInt32(dr["supplier_id"]);
                    supplier.SupplierName = dr["supplier_name"].ToString();
                    supplier.Phone = dr["phone"].ToString();
                    supplier.Email = dr["email"].ToString();
                    supplier.City = dr["city"].ToString();

                    Suppliers.Add(supplier);
                }

                dr.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return Suppliers;
        }
        public bool Insert(Supplier suppliers)
        {
            bool result = false;

            try
            {
                SqlCommand cmd = new SqlCommand();

                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "production.Suppliers_Insert";
                cmd.Connection = global.connection();

                cmd.Parameters.Add("@supplier_name", System.Data.SqlDbType.VarChar, 100).Value = suppliers.SupplierName;
                cmd.Parameters.Add("@phone", System.Data.SqlDbType.VarChar, 20).Value = suppliers.Phone;
                cmd.Parameters.Add("@email", System.Data.SqlDbType.VarChar, 100).Value = suppliers.Email;
                cmd.Parameters.Add("@city", System.Data.SqlDbType.VarChar, 100).Value = suppliers.City;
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
        public bool Update(Supplier suppliers)
        {
            bool result = false;

            try
            {
                SqlCommand cmd = new SqlCommand();

                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "production.Suppliers_Update";
                cmd.Connection = global.connection();

                cmd.Parameters.Add("@supplier_id", System.Data.SqlDbType.Int).Value = suppliers.SupplierId;

                cmd.Parameters.Add("@supplier_name", System.Data.SqlDbType.VarChar, 100).Value = suppliers.SupplierName;

                cmd.Parameters.Add("@phone", System.Data.SqlDbType.VarChar, 20).Value = suppliers.Phone;

                cmd.Parameters.Add("@email", System.Data.SqlDbType.VarChar, 100).Value = suppliers.Email;

                cmd.Parameters.Add("@city", System.Data.SqlDbType.VarChar, 100).Value = suppliers.City;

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
        public bool Delete(int SupplierId)
        {
            bool result = false;

            try
            {
                SqlCommand cmd = new SqlCommand();

                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "production.Suppliers_Delete";
                cmd.Connection = global.connection();

                cmd.Parameters.Add("@supplier_id", System.Data.SqlDbType.Int).Value = SupplierId;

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
