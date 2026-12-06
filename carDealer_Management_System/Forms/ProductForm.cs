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
    public partial class ProductForm : Form
    {
        ProductService productService = new ProductService();
        BrandService brandService = new BrandService();
        CategoriesService categoryService = new CategoriesService();

        public ProductForm()
        {
            InitializeComponent();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            LoadProduct();
            numericModelYear.ResetText();
            numericUpPrice.ResetText();
            LoadBrand();
            LoadCategory();
        }

        private void LoadProduct()
        {
            dgvProduct.DataSource = productService.GetAll();
            dgvProduct.Columns["ProductId"].HeaderText = "ID";
            dgvProduct.Columns["ProductName"].HeaderText = "Product Name";
            dgvProduct.Columns["BrandName"].HeaderText = "Brand Name";
            dgvProduct.Columns["CategoryName"].HeaderText = "Category Name";
            dgvProduct.Columns["ModelYear"].HeaderText = "Model Year";
            dgvProduct.Columns["ListPrice"].HeaderText = "Price";
            dgvProduct.Columns["BrandId"].Visible = false;
            dgvProduct.Columns["CategoryId"].Visible = false;
            dgvProduct.ClearSelection();
            dgvProduct.CurrentCell = null;
        }

        private void LoadBrand()
        {
            cbBrand.DataSource = brandService.GetAllBrand();
            cbBrand.DisplayMember = "brand_name";
            cbBrand.ValueMember = "brand_id";
        }

        private void LoadCategory()
        {
            cbCategory.DataSource = categoryService.GetAllCategories();
            cbCategory.DisplayMember = "category_name";
            cbCategory.ValueMember = "category_id";
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            string product_name = txtBoxProductName.Text;
            int brand_id = Convert.ToInt32(cbBrand.SelectedValue);
            int category_id = Convert.ToInt32(cbCategory.SelectedValue);
            int model_year = Convert.ToInt32(numericModelYear.Value);
            decimal list_price = Convert.ToDecimal(numericUpPrice.Value);

            if (string.IsNullOrWhiteSpace(product_name))
            {
                MessageBox.Show("Please Input Product Name");
                return;
            }
            try
            {
                Product product = new Product();
                product.ProductName = product_name;
                product.BrandId = brand_id;
                product.CategoryId = category_id;
                product.ModelYear = model_year;
                product.ListPrice = list_price;

                bool result = productService.Insert(product);
                if (result)
                {
                    MessageBox.Show("Insert successfully");
                    LoadProduct();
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
    }
}
