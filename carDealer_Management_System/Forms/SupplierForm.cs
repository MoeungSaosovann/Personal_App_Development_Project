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
    public partial class SupplierForm : Form
    {
        SuppliersService suppliersService = new SuppliersService();

        int supplierId =0;
        public SupplierForm()
        {
            InitializeComponent();
        }
        private void Clear()
        {
            txtName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtCity.Clear();
        }
        private void SupplierForm_Load(object sender, EventArgs e)
        {
            LoadSupplier();
        }

        private void LoadSupplier()
        {
            dgvSupplier.DataSource = suppliersService.GetAll();

            dgvSupplier.Columns["SupplierId"].Visible=false;
            dgvSupplier.Columns["SupplierName"].HeaderText = "Supplier Name";
            dgvSupplier.Columns["Phone"].HeaderText = "Phone";
            dgvSupplier.Columns["Email"].HeaderText = "Email";
            dgvSupplier.Columns["City"].HeaderText = "City";

            dgvSupplier.ClearSelection();
            dgvSupplier.CurrentCell = null;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            string supplier_name = txtName.Text;
            string phone = txtPhone.Text;
            string email = txtEmail.Text;
            string city = txtCity.Text;

            if (string.IsNullOrWhiteSpace(supplier_name))
            {
                MessageBox.Show("Please Input Supplier Name");
                return;
            }

            try
            {
                Supplier suppliers = new Supplier();

                suppliers.SupplierName = supplier_name;
                suppliers.Phone = phone;
                suppliers.Email = email;
                suppliers.City = city;

                bool result = suppliersService.Insert(suppliers);

                if (result)
                {
                    MessageBox.Show("Insert successfully");
                    Clear();
                    LoadSupplier();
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

        private void dgvSupplier_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSupplier.Rows[e.RowIndex];
                supplierId = Convert.ToInt32(row.Cells["SupplierId"].Value);
                txtName.Text = row.Cells["SupplierName"].Value.ToString();
                txtPhone.Text = row.Cells["Phone"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtCity.Text = row.Cells["City"].Value.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (supplierId == 0)
            {
                MessageBox.Show("Please Select Supplier");
                return;
            }

            string supplier_name = txtName.Text;
            string phone = txtPhone.Text;
            string email = txtEmail.Text;
            string city = txtCity.Text;

            if (string.IsNullOrWhiteSpace(supplier_name))
            {
                MessageBox.Show("Please Input Supplier Name");
                return;
            }

            try
            {
                Supplier suppliers = new Supplier();

                suppliers.SupplierId = supplierId;
                suppliers.SupplierName = supplier_name;
                suppliers.Phone = phone;
                suppliers.Email = email;
                suppliers.City = city;

                bool result = suppliersService.Update(suppliers);

                if (result)
                {

                    MessageBox.Show("Update successfully");
                    Clear();
                    LoadSupplier();
                    supplierId = 0;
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
            if (supplierId == 0)
            {
                MessageBox.Show("Please Select Supplier");
            }
            else if (supplierId != 0)
            {
                DialogResult result = MessageBox.Show(
                    "Are you Sure to Delete this ?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        bool isDelete = suppliersService.Delete(supplierId);

                        if (isDelete)
                        {
                            MessageBox.Show("Delete Success");

                            Clear();
                            LoadSupplier();
                            supplierId = 0;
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
}
