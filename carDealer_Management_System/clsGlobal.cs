using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace carDealer_Management_System
{
    public class clsGlobal
    {
        SqlConnection connx = new SqlConnection(
            // Sql sever auth
            //@"Data Source=PHANDORN\SQLEXPRESS;Initial Catalog=CarSaleDb;User Id=sa;Password=123"

            //Sql window auth
            @"Data Source=localhost\SQLEXPRESS;Initial Catalog=CarSaleDb;Integrated Security=true"
            );
        public SqlConnection connection()
        {
            if (connx.State == ConnectionState.Closed)
            {
                connx.Open();
            }

            return connx;
        }
    }
}
