using carDealer_Management_System.Model;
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
using System.Xml.Linq;

namespace carDealer_Management_System.Forms
{
    public partial class CustomerForm : Form
    {
        CustomerService customerService = new CustomerService();
        int customerId = 0;
        public CustomerForm()
        {
            InitializeComponent();
        }
        private void Clear()
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtCity.Clear();
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {
            LoadCustomer();
        }
        private void LoadCustomer()
        {
            dgvCustomer.DataSource = customerService.GetAll();
            dgvCustomer.Columns["FirstName"].HeaderText = "First Name";
            dgvCustomer.Columns["LastName"].HeaderText = "Last Name";
            dgvCustomer.Columns["Phone"].HeaderText = "Number Phone";
            dgvCustomer.Columns["Email"].HeaderText = "Email";
            dgvCustomer.Columns["City"].HeaderText = "City";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string first_name = txtFirstName.Text;
            string last_name = txtLastName.Text;
            string phone = txtPhone.Text;
            string email = txtEmail.Text;
            string city = txtCity.Text;

            if (string.IsNullOrWhiteSpace(first_name))
            {
                MessageBox.Show("Please Input First Name");
                return;
            }

            else if (string.IsNullOrWhiteSpace(last_name))
            {
                MessageBox.Show("Please Input Last Name");
                return;
            }

            try
            {
                Customer customer = new Customer();

                customer.FirstName = first_name;
                customer.LastName = last_name;
                customer.Phone = phone;
                customer.Email = email;
                customer.City = city;

                bool result = customerService.Insert(customer);

                if (result)
                {
                    MessageBox.Show("Insert successfully");
                    Clear();
                    LoadCustomer();
                }
                else
                {
                    MessageBox.Show("Insert unsuccess");
                    Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvCustomer_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCustomer.Rows[e.RowIndex];

                customerId = Convert.ToInt32(row.Cells["CustomerId"].Value);
                txtFirstName.Text = row.Cells["FirstName"].Value.ToString();
                txtLastName.Text = row.Cells["LastName"].Value.ToString();
                txtPhone.Text = row.Cells["Phone"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtCity.Text = row.Cells["City"].Value.ToString();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (customerId == 0)
            {
                MessageBox.Show("Please Select Customer");
                return;
            }

            string first_name = txtFirstName.Text;
            string last_name = txtLastName.Text;
            string phone = txtPhone.Text;
            string email = txtEmail.Text;
            string city = txtCity.Text;

            if (string.IsNullOrWhiteSpace(first_name))
            {
                MessageBox.Show("Please Input First Name");
                return;
            }

            if (string.IsNullOrWhiteSpace(last_name))
            {
                MessageBox.Show("Please Input Last Name");
                return;
            }

            try
            {
                Customer customer = new Customer();

                customer.CustomerId = customerId;
                customer.FirstName = first_name;
                customer.LastName = last_name;
                customer.Phone = phone;
                customer.Email = email;
                customer.City = city;

                bool result = customerService.Update(customer);

                if (result)
                {
                    MessageBox.Show("Update successfully");
                    Clear();
                    LoadCustomer();
                }
                else
                {
                    MessageBox.Show("Update unsuccess");
                    Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (customerId == 0)
            {
                MessageBox.Show("Please Select Customer");
            }
            else if (customerId != 0)
            {

                DialogResult result = MessageBox.Show("Are you Sure to Delete this ?",
                   "Comfire Delete",
                   MessageBoxButtons.YesNo,
                   MessageBoxIcon.Question
                   );
                try
                {
                    bool isDelete = customerService.Delete(customerId);
                    if (isDelete)
                    {
                        MessageBox.Show("Delete Success");
                        Clear();
                        LoadCustomer();
                        customerId = 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
