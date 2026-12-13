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
    public class StockService
    {
        clsGlobal global = new clsGlobal();

        public List<Stock> GetAll()
        {
            List<Stock> stocks = new List<Stock>();

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "production.Stock_GetAll";
                cmd.Connection = global.connection();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Stock stock = new Stock();

                    stock.StockId = Convert.ToInt32(dr["stock_id"]);
                    stock.ProductId = Convert.ToInt32(dr["product_id"]);
                    stock.ProductName = dr["product_name"].ToString();
                    stock.StoreId = Convert.ToInt32(dr["store_id"]);
                    stock.StoreName = dr["store_name"].ToString();
                    stock.Quantity = Convert.ToInt32(dr["quantity"]);

                    stocks.Add(stock);

                }
                dr.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return stocks;
        }

        public bool Insert(Stock stock)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "production.Stock_Insert";
                cmd.Connection = global.connection();

                cmd.Parameters.Add("@quantity", System.Data.SqlDbType.Int).Value = stock.Quantity;
                cmd.Parameters.Add("@store_id", System.Data.SqlDbType.Int).Value = stock.StoreId;
                cmd.Parameters.Add("@product_id", System.Data.SqlDbType.Int).Value = stock.ProductId;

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



        public bool Update(Stock stock)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "production.Stock_Update";
                cmd.Connection = global.connection();

                cmd.Parameters.Add("@stock_id", System.Data.SqlDbType.Int).Value = stock.StockId;
                cmd.Parameters.Add("@quantity", System.Data.SqlDbType.Int).Value = stock.Quantity;
                cmd.Parameters.Add("@store_id", System.Data.SqlDbType.Int).Value = stock.StoreId;
                cmd.Parameters.Add("@product_id", System.Data.SqlDbType.Int).Value = stock.ProductId;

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


        public bool Delete(int stockId)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "production.Stock_Delete";
                cmd.Connection = global.connection();

                cmd.Parameters.Add("@stock_id", System.Data.SqlDbType.Int).Value = stockId;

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
