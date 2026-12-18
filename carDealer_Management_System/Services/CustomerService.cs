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
    public class CustomerService
    {
        clsGlobal global = new clsGlobal();

        public List<Customer> GetAll()
        {
            List<Customer> customers = new List<Customer>();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "sales.Customers_GetAll";
                cmd.Connection = global.connection();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Customer customer = new Customer();
                    customer.CustomerId = Convert.ToInt32(dr["customer_id"]);
                    customer.FirstName = dr["first_name"].ToString();
                    customer.LastName = dr["last_name"].ToString();
                    customer.Phone = dr["phone"].ToString();
                    customer.Email = dr["email"].ToString();
                    customer.City = dr["city"].ToString();
                    customer.CustomerName = dr["customer_name"].ToString();
                    customers.Add(customer);

                }
                dr.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return customers;
        }
        public bool Insert(Customer customer)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "sales.Customers_Insert";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@first_name", System.Data.SqlDbType.NVarChar, 120).Value = customer.FirstName;
                cmd.Parameters.Add("@last_name", System.Data.SqlDbType.NVarChar, 120).Value = customer.LastName;
                cmd.Parameters.Add("@phone", System.Data.SqlDbType.VarChar, 50).Value = customer.Phone;
                cmd.Parameters.Add("@email", System.Data.SqlDbType.VarChar, 100).Value = customer.Email;
                cmd.Parameters.Add("@city", System.Data.SqlDbType.NVarChar, 100).Value = customer.City;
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

        public bool Update(Customer customer)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "sales.Customers_Update";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@customer_id", System.Data.SqlDbType.Int).Value = customer.CustomerId;
                cmd.Parameters.Add("@first_name", System.Data.SqlDbType.NVarChar, 50).Value = customer.FirstName;
                cmd.Parameters.Add("@last_name", System.Data.SqlDbType.NVarChar, 50).Value = customer.LastName;
                cmd.Parameters.Add("@phone", System.Data.SqlDbType.VarChar, 50).Value = customer.Phone;
                cmd.Parameters.Add("@email", System.Data.SqlDbType.VarChar, 100).Value = customer.Email;
                cmd.Parameters.Add("@city", System.Data.SqlDbType.NVarChar, 100).Value = customer.City;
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

        public bool Delete(int CustomerId)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "sales.Customers_Detele";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@customer_id", System.Data.SqlDbType.Int).Value = CustomerId;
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
