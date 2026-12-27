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
    public class ProductService
    {
        clsGlobal global = new clsGlobal();

        public List<Product> GetAll()
        {
            List<Product> products = new List<Product>();

            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "production.Product_GetAll";
                cmd.Connection = global.connection();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Product product = new Product();

                    product.ProductId = Convert.ToInt32(dr["product_id"]);
                    product.ProductName = dr["product_name"].ToString();
                    product.CategoryId = Convert.ToInt32(dr["category_id"]);
                    product.CategoryName = dr["category_name"].ToString();
                    product.BrandId = Convert.ToInt32(dr["brand_id"]);
                    product.BrandName = dr["brand_name"].ToString();
                    product.ModelYear = Convert.ToInt32(dr["model_year"]);
                    product.ListPrice = Convert.ToDecimal(dr["list_price"]);

                    products.Add(product);

                }
                dr.Close();
                cmd.Dispose();
            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.Message);
            }

            return products;
        }
        public List<Product> GetByStoreBrandAndCategory(int storeId, int brandId, int categoryId)
        {
            List<Product> products = new List<Product>();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "production.Product_GetByStoreBrandAndCategory";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@store_id", SqlDbType.Int).Value = storeId;
                cmd.Parameters.Add("@brand_id", SqlDbType.Int).Value = brandId;
                cmd.Parameters.Add("@category_id", SqlDbType.Int).Value = categoryId;

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Product product = new Product();
                    product.ProductId = Convert.ToInt32(dr["product_id"]);
                    product.ProductName = dr["product_name"].ToString();

                    products.Add(product);
                }
                dr.Close();
                cmd.Dispose();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return products;
        }
        public bool Insert(Product product)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "production.Product_Insert";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@product_name", System.Data.SqlDbType.VarChar, 150).Value = product.ProductName;
                cmd.Parameters.Add("@brand_id", System.Data.SqlDbType.Int).Value = product.BrandId;
                cmd.Parameters.Add("@category_id", System.Data.SqlDbType.Int).Value = product.CategoryId;
                cmd.Parameters.Add("@model_year", System.Data.SqlDbType.Int).Value = product.ModelYear;
                cmd.Parameters.Add("@list_price", System.Data.SqlDbType.Decimal).Value = product.ListPrice;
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

        public bool Update(Product product)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "production.Product_Update";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@product_id", System.Data.SqlDbType.Int).Value = product.ProductId;
                cmd.Parameters.Add("@product_name", System.Data.SqlDbType.VarChar, 150).Value = product.ProductName;
                cmd.Parameters.Add("@brand_id", System.Data.SqlDbType.Int).Value = product.BrandId;
                cmd.Parameters.Add("@category_id", System.Data.SqlDbType.Int).Value = product.CategoryId;
                cmd.Parameters.Add("@model_year", System.Data.SqlDbType.Int).Value = product.ModelYear;
                cmd.Parameters.Add("@list_price", System.Data.SqlDbType.Decimal).Value = product.ListPrice;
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

        public bool Delete(int productId)
        {
            bool result = false;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "production.Product_Detele";
                cmd.Connection = global.connection();
                cmd.Parameters.Add("@product_id", System.Data.SqlDbType.Int).Value = productId;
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
