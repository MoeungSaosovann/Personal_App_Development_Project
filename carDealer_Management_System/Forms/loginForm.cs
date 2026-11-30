using carDealer_Management_System.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace carDealer_Management_System
{
    public partial class loginForm : Form
    {
        LoginService loginService = new LoginService();
        public loginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            if (username == null || password == null) 
            {
                MessageBox.Show("Please Input Username or Password");
                return;
            }
            try
            {
                bool result = loginService.Login(username, password);
                if (result)
                {
                    MessageBox.Show("Login Success");
                    MAIN main = new MAIN();
                    main.ShowDialog();
                    this.Hide();
                }else
                {
                    MessageBox.Show("Invalid Username or Password");
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
