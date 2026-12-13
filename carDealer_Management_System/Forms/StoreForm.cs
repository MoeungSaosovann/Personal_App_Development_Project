using carDealer_Management_System.Model;
using carDealer_Management_System.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace carDealer_Management_System.Forms
{
    public partial class StoreForm : Form
    {
        StoreService storeService = new StoreService();
        int storeId = 0;
        public StoreForm()
        {
            InitializeComponent();
        }

        private void StoreForm_Load(object sender, EventArgs e)
        {
            LoadStore();
        }
        private void LoadStore()
        {
            dgvStore.DataSource = storeService.GetAll();
            dgvStore.Columns["StoreId"].HeaderText = "ID";
            dgvStore.Columns["StoreName"].HeaderText = "Store Name";
            dgvStore.Columns["Phone"].HeaderText = "Phone";
            dgvStore.Columns["City"].HeaderText = "City";
            dgvStore.ClearSelection();
            dgvStore.CurrentCell = null;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            string store_name = txtStoreName.Text;
            int phone = Convert.ToInt32(txtPhone.Text);
            string city = txtCity.Text;


            if (string.IsNullOrWhiteSpace(store_name))
            {
                MessageBox.Show("Please Input store Name");
                return;
            }
            try
            {
                Store stores = new Store();
                stores.StoreName = store_name;
                stores.Phone = phone;
                stores.City = city;

                bool result = storeService.Insert(stores);
                if (result)
                {
                    MessageBox.Show("Insert successfully");
                    LoadStore();
                }
                else
                {
                    MessageBox.Show("Insert unsuccess");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvStore_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStore.Rows[e.RowIndex];
                storeId = Convert.ToInt32(row.Cells["StoreId"].Value);
                txtStoreName.Text = row.Cells["StoreName"].Value.ToString();
                txtPhone.Text = row.Cells["Phone"].Value.ToString();
                txtCity.Text = row.Cells["City"].Value.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (storeId == 0)
            {
                MessageBox.Show("Please Select Store");
            }

            string store_name = txtStoreName.Text;
            int phone = Convert.ToInt32(txtPhone.Text);
            string city = txtCity.Text;

            if (string.IsNullOrWhiteSpace(store_name))
            {
                MessageBox.Show("Please Input Store Name");
                return;
            }
            try
            {
                Store stores = new Store();
                stores.StoreId = storeId;
                stores.StoreName = store_name;
                stores.Phone = phone;
                stores.City = city;
                bool result = storeService.Update(stores);
                if (result)
                {
                    MessageBox.Show("Update successfully");
                    LoadStore();
                    storeId = 0;
                }
                else
                {
                    MessageBox.Show("Update unsuccess");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (storeId == 0)
            {
                MessageBox.Show("Please Select Store");
            }
            else if (storeId != 0)
            {

                DialogResult result = MessageBox.Show("Are you Sure to Delete this ?",
                   "Comfire Delete",
                   MessageBoxButtons.YesNo,
                   MessageBoxIcon.Question
                   );
                try
                {
                    bool isDelete = storeService.Delete(storeId);
                    if (isDelete)
                    {
                        MessageBox.Show("Delete Success");
                        txtStoreName.Clear();
                        LoadStore();
                        storeId = 0;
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
