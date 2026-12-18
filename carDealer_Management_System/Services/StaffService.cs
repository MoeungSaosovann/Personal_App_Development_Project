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
    public class StaffService
    {
        clsGlobal global = new clsGlobal();

        public List<Staff> GetAll()
        {
            List<Staff> staffs = new List<Staff>();
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "sales.Staffs_GetAll";
                cmd.Connection = global.connection();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Staff staff = new Staff();
                    staff.StaffId = Convert.ToInt32(dr["staff_id"]);
                    staff.FirstName = dr["first_name"].ToString();
                    staff.LastName = dr["last_name"].ToString();
                    staff.Phone = dr["phone"].ToString();
                    staff.Email = dr["email"].ToString();
                    staff.StoreName = dr["store_name"].ToString();
                    staff.StaffName = dr["staff_name"].ToString();
                    staffs.Add(staff);

                }
                dr.Close();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return staffs;
        }
    }
}
