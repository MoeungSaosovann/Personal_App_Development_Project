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
    public partial class VehicleForm : Form
    {
        VehicleService vehicleService = new VehicleService();
        ProductService productService = new ProductService();
        StoreService storeService = new StoreService();
        SuppliersService suppliersService = new SuppliersService();
        int vehicleId = 0;

        public VehicleForm()
        {
            InitializeComponent();
        }
        private void Clear()
        {
            txtColor.Clear();
            txtEngineNum.Clear();
            txtVIN.Clear();
        }
        private void VehicleForm_Load(object sender, EventArgs e)
        {
            LoadProduct();
            LoadStore();
            LoadSupplier();
            LoadVehicle();
        }
        private void LoadVehicle()
        {
            dgvVehicle.DataSource = vehicleService.GetAll();
            dgvVehicle.Columns["VehicleId"].Visible = false;
            dgvVehicle.Columns["ProductName"].HeaderText = "Product Name";
            dgvVehicle.Columns["SupplierName"].HeaderText = "Supplier Name";
            dgvVehicle.Columns["StoreName"].HeaderText = "Store Name";
            dgvVehicle.Columns["VIN"].HeaderText = "VIN";
            dgvVehicle.Columns["EngineNum"].HeaderText = "Engine Number";
            dgvVehicle.Columns["Color"].HeaderText = "Color";
            dgvVehicle.Columns["PurchasePrice"].HeaderText = "Purchase Price";
            dgvVehicle.Columns["VehicleStatus"].HeaderText = "Vehicle Status";
            dgvVehicle.Columns["ProductId"].Visible = false;
            dgvVehicle.Columns["SupplierId"].Visible = false;
            dgvVehicle.Columns["StoreId"].Visible = false;
            dgvVehicle.ClearSelection();
            dgvVehicle.CurrentCell = null;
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
        private void LoadSupplier()
        {
            cbSupplierName.DataSource = suppliersService.GetAll();
            cbSupplierName.DisplayMember = "SupplierName";
            cbSupplierName.ValueMember = "SupplierId";
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            int product_id = Convert.ToInt32(cbProductName.SelectedValue);
            int supplier_id = Convert.ToInt32(cbSupplierName.SelectedValue);
            int store_id = Convert.ToInt32(cbStoreName.SelectedValue);

            string vin = txtVIN.Text;
            string engine_number = txtEngineNum.Text;
            string color = txtColor.Text;
            decimal purchase_price = numPurchasePrice.Value;
            string vehicle_status = cbVehicleStatus.Text;

            if (string.IsNullOrWhiteSpace(vin))
            {
                MessageBox.Show("Please Input VIN");
                return;
            }

            if (string.IsNullOrWhiteSpace(engine_number))
            {
                MessageBox.Show("Please Input Engine Number");
                return;
            }

            try
            {
                Vehicle vehicle = new Vehicle();

                vehicle.ProductId = product_id;
                vehicle.SupplierId = supplier_id;
                vehicle.StoreId = store_id;
                vehicle.VIN = vin;
                vehicle.EngineNum = engine_number;
                vehicle.Color = color;
                vehicle.PurchasePrice = purchase_price;
                vehicle.VehicleStatus = vehicle_status;

                bool result = vehicleService.Insert(vehicle);

                if (result)
                {
                    MessageBox.Show("Insert successfully");
                    Clear();
                    LoadVehicle();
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

        private void dgvVehicle_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvVehicle.Rows[e.RowIndex];

                vehicleId = Convert.ToInt32(row.Cells["VehicleId"].Value);
                cbProductName.SelectedValue = Convert.ToInt32(row.Cells["ProductId"].Value);
                cbSupplierName.SelectedValue = Convert.ToInt32(row.Cells["SupplierId"].Value);
                cbStoreName.SelectedValue = Convert.ToInt32(row.Cells["StoreId"].Value);
                txtVIN.Text = row.Cells["VIN"].Value.ToString();
                txtEngineNum.Text = row.Cells["EngineNum"].Value.ToString();
                txtColor.Text = row.Cells["Color"].Value.ToString();
                numPurchasePrice.Value = Convert.ToDecimal(row.Cells["PurchasePrice"].Value);
                cbVehicleStatus.Text = row.Cells["VehicleStatus"].Value.ToString();

            }

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (vehicleId == 0)
            {
                MessageBox.Show("Please Select Vehicle");
                return;
            }

            try
            {
                Vehicle vehicles = new Vehicle();

                vehicles.VehicleId = vehicleId;
                vehicles.ProductId = Convert.ToInt32(cbProductName.SelectedValue);
                vehicles.SupplierId = Convert.ToInt32(cbSupplierName.SelectedValue);
                vehicles.StoreId = Convert.ToInt32(cbStoreName.SelectedValue);
                vehicles.VIN = txtVIN.Text;
                vehicles.EngineNum = txtEngineNum.Text;
                vehicles.Color = txtColor.Text;
                vehicles.PurchasePrice = Convert.ToDecimal(numPurchasePrice.Text);
                vehicles.VehicleStatus = cbVehicleStatus.Text;

                bool result = vehicleService.Update(vehicles);

                if (result)
                {
                    MessageBox.Show("Update successfully");
                    Clear();
                    LoadVehicle();

                    vehicleId = 0;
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
            if (vehicleId == 0)
            {
                MessageBox.Show("Please Select Vehicle");
            }
            else if (vehicleId != 0)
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
                        bool isDelete = vehicleService.Delete(vehicleId);

                        if (isDelete)
                        {
                            MessageBox.Show("Delete Success");
                            Clear();
                            LoadVehicle();

                            vehicleId = 0;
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