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
        public int SaveOrder(Order order, Customer customer, List<OrderItem> orderItems)
        {
            SqlConnection con = global.connection();
            SqlTransaction tran = null;

            try
            {
                tran = con.BeginTransaction();
                if (orderItems == null || orderItems.Count == 0)
                {
                    throw new Exception("Card is empty.");
                }
                // Insert Customer
                if (customer != null)
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "sales.Customer_Insert";
                    cmd.Connection = con;
                    cmd.Transaction = tran;

                    cmd.Parameters.Add("@first_name", SqlDbType.NVarChar, 50).Value = customer.FirstName;
                    cmd.Parameters.Add("@last_name", SqlDbType.NVarChar, 50).Value = customer.LastName;
                    cmd.Parameters.Add("@phone", SqlDbType.VarChar, 20).Value = customer.Phone;
                    cmd.Parameters.Add("@email", SqlDbType.VarChar, 100).Value = customer.Email;
                    cmd.Parameters.Add("@city", SqlDbType.NVarChar, 100).Value = customer.City;

                    order.CustomerId = Convert.ToInt32(cmd.ExecuteScalar());

                    cmd.Dispose();
                }
                //Insert Order
                SqlCommand cmdOrder = new SqlCommand();
                cmdOrder.CommandType = CommandType.StoredProcedure;
                cmdOrder.CommandText = "sales.Order_Insert";
                cmdOrder.Connection = con;
                cmdOrder.Transaction = tran;

                cmdOrder.Parameters.Add("@customer_id", SqlDbType.Int).Value = order.CustomerId;

                cmdOrder.Parameters.Add("@order_status", SqlDbType.VarChar, 20).Value = order.OrderStatus;
                cmdOrder.Parameters.Add("@order_date", SqlDbType.Date).Value = order.OrderDate;
                cmdOrder.Parameters.Add("@staff_id", SqlDbType.Int).Value = order.StaffId;
                cmdOrder.Parameters.Add("@store_id", SqlDbType.Int).Value = order.StoreId;

                int orderId = Convert.ToInt32(cmdOrder.ExecuteScalar());
                cmdOrder.Dispose();

                //Insert Order Item
                int orderItemId = 0;

                foreach (OrderItem item in orderItems)
                {
                    orderItemId = orderItemId + 1;

                    SqlCommand cmdOrderItem = new SqlCommand();
                    cmdOrderItem.CommandType = CommandType.StoredProcedure;
                    cmdOrderItem.CommandText = "sales.OrderItem_Insert";
                    cmdOrderItem.Connection = con;
                    cmdOrderItem.Transaction = tran;

                    cmdOrderItem.Parameters.Add("@order_item_id", SqlDbType.Int).Value = orderItemId;
                    cmdOrderItem.Parameters.Add("@order_id", SqlDbType.Int).Value = orderId;
                    cmdOrderItem.Parameters.Add("@vehicle_id", SqlDbType.Int).Value = item.VehicleId;
                    cmdOrderItem.Parameters.Add("@quantity", SqlDbType.Int).Value = item.Quantity;
                    SqlParameter list_price = cmdOrderItem.Parameters.Add("@list_price", SqlDbType.Int);
                    list_price.Value = item.ListPrice;
                    list_price.Precision = 12;
                    list_price.Scale = 2;

                    SqlParameter discount = cmdOrderItem.Parameters.Add("@discount", SqlDbType.Int);
                    discount.Value = item.Discount;
                    discount.Precision = 12;
                    discount.Scale = 2;

                    cmdOrderItem.ExecuteNonQuery();
                    cmdOrderItem.Dispose();

                    if (item.VehicleId > 0)
                    {
                        SqlCommand cmdVehicle = new SqlCommand();
                        cmdVehicle.CommandType = CommandType.StoredProcedure;
                        cmdVehicle.CommandText = "production.Vehicle_UpdateStatus";
                        cmdVehicle.Connection = con;
                        cmdVehicle.Transaction = tran;

                        cmdVehicle.Parameters.Add("@vehicle_id", SqlDbType.Int).Value = item.VehicleId;
                        cmdVehicle.Parameters.Add("@store_id", SqlDbType.Int).Value = order.StoreId;

                        int affected = cmdVehicle.ExecuteNonQuery();

                        if (affected != 1)
                        {
                            throw new Exception("Vehicle is not available.");
                        }

                    }

                    SqlCommand cmdStock = new SqlCommand();
                    cmdStock.CommandType = CommandType.StoredProcedure;
                    cmdStock.CommandText = "production.Stock_UpdateStock";
                    cmdStock.Connection = con;
                    cmdStock.Transaction = tran;
                    cmdStock.Parameters.Add("@quantity", SqlDbType.Int).Value = item.Quantity;
                    cmdStock.Parameters.Add("@vehicle_id", SqlDbType.Int).Value = item.VehicleId;
                    cmdStock.Parameters.Add("@store_id", SqlDbType.Int).Value = order.StoreId;

                    int stockAffected = cmdStock.ExecuteNonQuery();

                    if (stockAffected != 1)
                    {
                        throw new Exception("Stock is not found.");
                    }

                }
                tran.Commit();
                return orderId;

            }
            catch (Exception ex)
            {

                tran.Rollback();
                throw ex;
            }
            finally
            {
                tran.Dispose();
                con.Close();
                con.Dispose();
            }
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
