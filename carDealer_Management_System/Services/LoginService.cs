using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace carDealer_Management_System.Services
{
    public class LoginService
    {
        clsGlobal global = new clsGlobal();
        public bool Login(string username,string password)
        {
           bool result = false;

            try
            { 
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "Security.Login_User";
                cmd.Connection = global.connection();

                cmd.Parameters.Add("@username", SqlDbType.NVarChar, 50).Value = username;
                cmd.Parameters.Add("@password",SqlDbType.NVarChar, 50).Value = password;
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    result = true;
                }
                dr.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


           return result;
        }   
    }
}
