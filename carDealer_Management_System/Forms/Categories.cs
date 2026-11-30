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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace carDealer_Management_System.Forms
{
    public partial class Categories : Form
    {
        CategoriesService categoriesService = new CategoriesService();
        int categoryID = 0;
        public Categories()
        {
            InitializeComponent();
        }

        private void LoadCategories()
        {
            DataTable dt = categoriesService.GetAllCategories();
            dgvCategories.DataSource = dt;
            dgvCategories.Columns["category_id"].HeaderText = "ID";
            dgvCategories.Columns["category_name"].HeaderText = "Categories Name";
            dgvCategories.ClearSelection();
            dgvCategories.CurrentCell = null;

        }

        private void Categories_Load(object sender, EventArgs e)
        {
            LoadCategories();
        }


        private void btnNew_Click(object sender, EventArgs e)
        {
            try
            {
                string categories_name = txtBox.Text;
                if (categories_name == "")
                {
                    MessageBox.Show("Please input brand name");
                    return;
                }
                categoriesService.Insert(categories_name);
                MessageBox.Show("Insert Success");
                txtBox.Clear();
                LoadCategories();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCategories.Rows[e.RowIndex];
                categoryID = Convert.ToInt32(row.Cells["category_id"].Value);
                txtBox.Text = row.Cells["category_name"].Value.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (categoryID == 0)
            {
                MessageBox.Show("Please Select Brand");
                return;
            }

            string categories_name = txtBox.Text;
            if (categories_name == "")
            {
                MessageBox.Show("Please input brand name");
            }
            try
            {
                categoriesService.Update(categoryID, categories_name);
                MessageBox.Show("Update Success");
                txtBox.Clear();
                categoryID = 0;
                LoadCategories();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (categoryID == 0)
            {
                MessageBox.Show("Please Select Brnad");
            }
            DialogResult result = MessageBox.Show("Are you Sure to Delete this?",
                "Comfire Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
                );
            try
            {
                categoriesService.Delete(categoryID);
                MessageBox.Show("Delete Success");
                txtBox.Clear();
                LoadCategories();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
