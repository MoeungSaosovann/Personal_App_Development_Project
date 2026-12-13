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
    public partial class StockForm : Form
    {
        StockService stockService = new StockService();
        ProductService productService = new ProductService(); 
        StoreService storeService = new StoreService();
        int stockId = 0;
        public StockForm()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void StockForm_Load(object sender, EventArgs e)
        {
            LoadStock();
            LoadProduct();
            LoadStore();
        }


        private void LoadStock()
        {
            dgvStock.DataSource = stockService.GetAll();

            dgvStock.Columns["StockId"].HeaderText = "ID";
            dgvStock.Columns["Quantity"].HeaderText = "Quantity";
            dgvStock.Columns["StoreId"].Visible=false;
            dgvStock.Columns["StoreName"].HeaderText = "Store Name";
            dgvStock.Columns["ProductId"].Visible=false;
            dgvStock.Columns["ProductName"].HeaderText = "Product Name";

            dgvStock.ClearSelection();
            dgvStock.CurrentCell = null;
        }
        private void LoadProduct()
        {
            cbProductName.DataSource = productService.GetAll();
            cbProductName.DisplayMember = "ProductName";
            cbProductName.ValueMember = "ProductId";
        }
        private void LoadStore()
        {
            cbStoreName.DataSource = storeService.GetAll();
            cbStoreName.DisplayMember = "StoreName";
            cbStoreName.ValueMember = "StoreId";
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            int product_id = Convert.ToInt32(cbProductName.SelectedValue);
            int store_id = Convert.ToInt32(cbStoreName.SelectedValue);
            int quantity = Convert.ToInt32(numQuantity.Value);

            try
            {
                Stock stock = new Stock();
                stock.ProductId = product_id;
                stock.StoreId = store_id;
                stock.Quantity = quantity;

                bool result = stockService.Insert(stock);

                if (result)
                {
                    MessageBox.Show("Insert successfully");
                    LoadStock();
                }
                else
                {
                    MessageBox.Show("Insert unsuccessful");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void dgvStock_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStock.Rows[e.RowIndex];

                stockId = Convert.ToInt32(row.Cells["StockId"].Value);
                numQuantity.Value = Convert.ToInt32(row.Cells["Quantity"].Value);
                cbProductName.Text = row.Cells["ProductName"].Value.ToString();
                cbStoreName.Text = row.Cells["StoreName"].Value.ToString();
            }
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (stockId == 0)
            {
                MessageBox.Show("Please Select Stock");
                return;
            }

            int quantity = Convert.ToInt32(numQuantity.Value);
            int product_id = Convert.ToInt32(cbProductName.SelectedValue);
            int store_id = Convert.ToInt32(cbStoreName.SelectedValue);

            try
            {
                Stock stock = new Stock();
                stock.StockId = stockId;
                stock.Quantity = quantity;
                stock.ProductId = product_id;
                stock.StoreId = store_id;

                bool result = stockService.Update(stock);

                if (result)
                {
                    MessageBox.Show("Update successfully");
                    LoadStock();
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
            if (stockId == 0)
            {
                MessageBox.Show("Please Select Stock");
            }
            else
            {
                DialogResult result = MessageBox.Show(
                    "Are you Sure to Delete this?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        bool isDelete = stockService.Delete(stockId);

                        if (isDelete)
                        {
                            MessageBox.Show("Delete Success");

                            numQuantity.Value = 0;
                            cbProductName.SelectedIndex = -1;
                            cbStoreName.SelectedIndex = -1;

                            LoadStock();
                            stockId = 0;
                        }
                        else
                        {
                            MessageBox.Show("Delete Unsuccess");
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
