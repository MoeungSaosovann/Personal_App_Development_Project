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
    public partial class Brand : Form
    {
        BrandService brandService = new BrandService();
        int brandID =0;
        public Brand()
        {
            InitializeComponent();
        }

        private void LoadBrand()
        {
            DataTable dt = brandService.GetAllBrand();
            dgvBrand.DataSource = dt;
            dgvBrand.Columns["brand_id"].HeaderText = "ID";
            dgvBrand.Columns["brand_name"].HeaderText = "Brand Name";
            dgvBrand.ClearSelection();
            dgvBrand.CurrentCell = null;

        }

        private void Brand_Load(object sender, EventArgs e)
        {
            LoadBrand();
        }

        private void btnNew_click(object sender, EventArgs e)
        {
            try
            {
                string brand_name = txtBox.Text;
                if (brand_name == "")
                {
                    MessageBox.Show("Please input brand name");
                    return;
                }
                brandService.Insert(brand_name);
                MessageBox.Show("Insert Success");
                txtBox.Clear();
                LoadBrand();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvBrand_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvBrand.Rows[e.RowIndex];
                brandID = Convert.ToInt32(row.Cells["brand_id"].Value);
                txtBox.Text = row.Cells["brand_name"].Value.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (brandID == 0)
            {
                MessageBox.Show("Please Select Brand");
                return;
            }

            string brand_name = txtBox.Text;
            if (brand_name == "")
            {
                MessageBox.Show("Please input brand name");
            }
            try
            {
                brandService.Update(brandID,brand_name);
                MessageBox.Show("Update Success");
                txtBox.Clear();
                brandID = 0;
                LoadBrand();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (brandID == 0)
            {
                MessageBox.Show("Please Select Brnad");
            }
            DialogResult result = MessageBox.Show("Are you Sure to Delete this ?",
                "Comfire Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
                );
            try
            {
                brandService.Delete(brandID);
                MessageBox.Show("Delete Success");
                txtBox.Clear();
                LoadBrand();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
    }
}
