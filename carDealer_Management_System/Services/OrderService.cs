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
    public class OrderService
    {
        clsGlobal global = new clsGlobal();

        public List<Order> GetAll()
        {
            List<Order> orders = new List<Order>();

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "sales.Order_GetAll";
                cmd.Connection = global.connection();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Order order = new Order();

                    order.OrderId = Convert.ToInt32(dr["order_id"]);
                    order.CustomerName = dr["customer_name"].ToString();
                    order.OrderStatus = dr["order_status"].ToString();
                    order.OrderDate = Convert.ToDateTime(dr["order_date"]);
                    order.StoreName = dr["store_name"].ToString();
                    order.StaffName = dr["staff_name"].ToString();

                    orders.Add(order);

                }
                dr.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return orders;
        }

        public bool Insert(Order order)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "sales.Order_Insert";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@customer_id", System.Data.SqlDbType.Int).Value = order.CustomerId;
                cmd.Parameters.Add("@order_status", System.Data.SqlDbType.VarChar, 20).Value = order.OrderStatus;
                cmd.Parameters.Add("@order_date", System.Data.SqlDbType.Date).Value = order.OrderDate;
                cmd.Parameters.Add("@staff_id", System.Data.SqlDbType.Int).Value = order.StaffId;
                cmd.Parameters.Add("@store_id", System.Data.SqlDbType.Int).Value = order.StoreId;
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

        public bool Update(Order order)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "sales.Order_Update";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@order_id", System.Data.SqlDbType.Int).Value = order.OrderId;
                cmd.Parameters.Add("@customer_id", System.Data.SqlDbType.Int).Value = order.CustomerId;
                cmd.Parameters.Add("@order_status", System.Data.SqlDbType.VarChar, 20).Value = order.OrderStatus;
                cmd.Parameters.Add("@order_date", System.Data.SqlDbType.Date).Value = order.OrderDate;
                cmd.Parameters.Add("@staff_id", System.Data.SqlDbType.Int).Value = order.StaffId;
                cmd.Parameters.Add("@store_id", System.Data.SqlDbType.Int).Value = order.StoreId;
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

        public bool Delete(int orderId)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "sales.Order_Detele";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@order_id", System.Data.SqlDbType.Int).Value = orderId;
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
