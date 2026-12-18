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

namespace carDealer_Management_System.Forms
{
    public partial class OrderForm : Form
    {
        CustomerService customerService = new CustomerService();
        StaffService staffService = new StaffService();
        StoreService storeService = new StoreService();
        public OrderForm()
        {
            InitializeComponent();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void OrderForm_Load(object sender, EventArgs e)
        {
            LoadCustomer();
            LoadStaff();
            LoadStore();
        }
        private void LoadCustomer()
        {
            List<Customer> customers = customerService.GetAll();
            cbSelectCustomer.DataSource = customers;
            cbSelectCustomer.DisplayMember = "CustomerName";
            cbSelectCustomer.ValueMember = "CustomerId";
        }
        private void LoadStaff()
        {
            cbStaff.DataSource = staffService.GetAll();
            cbStaff.DisplayMember = "StaffName";
            cbStaff.ValueMember = "StaffId";
        }
        private void LoadStore()
        {
            cbStore.DataSource = storeService.GetAll();
            cbStore.DisplayMember = "StoreName";
            cbStore.ValueMember = "StoreId";
        }
    }
}
