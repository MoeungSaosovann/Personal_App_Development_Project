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
    public class OrderItemService
    {
        clsGlobal global = new clsGlobal();

        public List<OrderItem> GetAll()
        {
            List<OrderItem> orders = new List<OrderItem>();

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "sales.OrderItem_GetAll";
                cmd.Connection = global.connection();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    OrderItem orderItem = new OrderItem();

                    orderItem.OrderItemId = Convert.ToInt32(dr["order_item_id"]);
                    orderItem.OrderId = Convert.ToInt32(dr["order_id"]);
                    orderItem.ProductName = dr["vin"].ToString();
                    orderItem.EngineNumber = dr["engine_number"].ToString();
                    orderItem.Color = dr["color"].ToString();
                    orderItem.Quantity = Convert.ToInt32(dr["quantity"]);
                    orderItem.ListPrice = Convert.ToDecimal(dr["staff_name"]);

                    orders.Add(orderItem);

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

        public bool Insert(OrderItem orderItem)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "sales.OrderItem_Insert";
                cmd.Connection = global.connection();

                cmd.Parameters.Add("@order_id", System.Data.SqlDbType.Int).Value = orderItem.OrderId;
                cmd.Parameters.Add("@Vehicle_id", System.Data.SqlDbType.Int).Value = orderItem.VehicleId;
                cmd.Parameters.Add("@quantity", System.Data.SqlDbType.Int).Value = orderItem.Quantity;
                cmd.Parameters.Add("@list_price", System.Data.SqlDbType.Decimal).Value = orderItem.ListPrice;
                cmd.Parameters.Add("@discount", System.Data.SqlDbType.Decimal).Value = orderItem.Discount;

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

        public bool Update(OrderItem orderItem)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "sales.Update";
                cmd.Connection = global.connection();

                cmd.Parameters.Add("@order_item_id",System.Data.SqlDbType.Int).Value=orderItem.OrderItemId;
                cmd.Parameters.Add("@order_id", System.Data.SqlDbType.Int).Value = orderItem.OrderId;
                cmd.Parameters.Add("@Vehicle_id", System.Data.SqlDbType.Int).Value = orderItem.VehicleId;
                cmd.Parameters.Add("@quantity", System.Data.SqlDbType.Int).Value = orderItem.Quantity;
                cmd.Parameters.Add("@list_price", System.Data.SqlDbType.Decimal).Value = orderItem.ListPrice;
                cmd.Parameters.Add("@discount", System.Data.SqlDbType.Decimal).Value = orderItem.Discount;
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

        public bool Delete(int orderItemId)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "sales.OrderItem_Detele";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@order_item_id", System.Data.SqlDbType.Int).Value = orderItemId;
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
