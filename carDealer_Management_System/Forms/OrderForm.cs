using carDealer_Management_System.Model;
using carDealer_Management_System.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace carDealer_Management_System.Forms
{
    public partial class OrderForm : Form
    {
        CustomerService customerService = new CustomerService();
        CategoriesService categoryService = new CategoriesService();
        StaffService staffService = new StaffService();
        StoreService storeService = new StoreService();
        BrandService brandService = new BrandService();
        VehicleService vehicleService = new VehicleService();
        BrandModel brandModel = new BrandModel();
        ProductService productService = new ProductService();
        private int selectStore = 0;
        private int selectBrand = 0;
        private int selectProduct = 0;
        private int selectCategory = 0;
        decimal subtotal = 0;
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
            cbStore.SelectedIndex = -1;
        }

        private void cbStore_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbStore.SelectedIndex == -1)
            {
                return;
            }
            if (cbStore.SelectedValue == null)
            {
                return;
            }
            if (int.TryParse(cbStore.SelectedValue.ToString(), out int storeId))
            {
                selectStore = storeId;
                flpBrand.Controls.Clear();
                LoadBrand(selectStore);
            }
        }
        private void LoadBrand(int storeId)
        {
            List<BrandModel> brands = brandService.GetBrandByStore(storeId);
            foreach (BrandModel brand in brands)
            {
                Button btnBrand = new Button();
                btnBrand.Text = brand.BrandName;
                btnBrand.Tag = brand.BrandId;
                btnBrand.Width = 100;
                btnBrand.Height = 50;
                btnBrand.Click += BtnBrand_Click;
                flpBrand.Controls.Add(btnBrand);
            }
        }



        private void BtnBrand_Click(object sender, EventArgs e)
        {
            Button btnBrand = (Button)sender;
            selectBrand = Convert.ToInt32(btnBrand.Tag);
            flpCategory.Controls.Clear();
            LoadCategory(selectStore, selectBrand);
        }
        private void LoadCategory(int storeId, int brandId)
        {
            List<Category> categories = categoryService.GetByStoreAndBrand(storeId, brandId);
            foreach (Category category in categories)
            {
                Button btnCategory = new Button();
                btnCategory.Text = category.CategoryName;
                btnCategory.Tag = category.CategoryId;
                btnCategory.Width = 100;
                btnCategory.Height = 50;
                btnCategory.Click += BtnCategory_Click;
                flpCategory.Controls.Add(btnCategory);
            }
        }
        private void BtnCategory_Click(object sender, EventArgs e)
        {
            Button btnCategory = (Button)sender;
            selectCategory = Convert.ToInt32(btnCategory.Tag);
            flpProduct.Controls.Clear();
            LoadProduct(selectStore, selectBrand, selectCategory);

        }
        private void LoadProduct(int storeId, int brandId, int categoryId)
        {
            List<Product> products = productService.GetByStoreBrandAndCategory(storeId, brandId, categoryId);
            foreach (Product product in products)
            {
                Button btnProduct = new Button();
                btnProduct.Text = product.ProductName;
                btnProduct.Tag = product.ProductId;
                btnProduct.Width = 100;
                btnProduct.Height = 50;
                btnProduct.Click += BtnProduct_Click;
                flpProduct.Controls.Add(btnProduct);
            }
        }
        private void BtnProduct_Click(object sender, EventArgs e)
        {
            Button btnProduct = (Button)sender;
            selectProduct = Convert.ToInt32(btnProduct.Tag);
            flpVehicle.Controls.Clear();
            LoadVehicle(selectStore, selectProduct);

        }

        private void LoadVehicle(int selectStore, int selectProduct)
        {
            List<Vehicle> vehicles = vehicleService.GetByStoreAndProduct(selectStore, selectProduct);
            foreach (Vehicle vehicle in vehicles)
            {
                Button btnVehicle = new Button();
                btnVehicle.Text = "Product : " + vehicle.ProductName + "\n" +
                                  "VIN : " + vehicle.VIN + "\n" +
                                  "Engine Number : " + vehicle.EngineNum + "\n" +
                                  "Color : " + vehicle.Color + "\n" +
                                  "Purchase Price : " + vehicle.PurchasePrice;
                btnVehicle.Tag = vehicle;
                btnVehicle.Width = 190;
                btnVehicle.Height = 200;
                btnVehicle.Click += BtnVehicle_Click;
                flpVehicle.Controls.Add(btnVehicle);

            }
        }
        private void BtnVehicle_Click(object sender, EventArgs e)
        {
            Button btnVehicle = (Button)sender;
            Vehicle vehicle = (Vehicle)btnVehicle.Tag;

            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                int vehicleId = Convert.ToInt32(row.Cells["colVehicleId"].Value);

                if (vehicleId == vehicle.VehicleId)
                {
                    MessageBox.Show("This vehicle is ready in cart!");
                    return;
                }
            }
            dgvCart.Rows.Add(
                vehicle.ProductName,
                vehicle.VIN,
                vehicle.EngineNum,
                vehicle.Color,
                vehicle.PurchasePrice,
                vehicle.VehicleId
                );
            dgvCart.ClearSelection();
            CalculateSubTotal();
            CalculateGrandTotal();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select row.");
                return;
            }
            dgvCart.Rows.RemoveAt(dgvCart.SelectedRows[0].Index);
            dgvCart.ClearSelection();
            CalculateSubTotal();
            CalculateGrandTotal();
        }
        private void btnClearAll_Click(object sender, EventArgs e)
        {
            if (dgvCart.Rows.Count == 0)
            {
                MessageBox.Show("Card is empty.");
            }
            dgvCart.Rows.Clear();
        }
        public void CalculateSubTotal()
        {
            foreach(DataGridViewRow row in dgvCart.Rows)
            {
                subtotal += Convert.ToDecimal(row.Cells["colPurchasePrice"].Value);
            }
            lblSubTotal.Text = subtotal.ToString();
        }
        public void CalculateGrandTotal()
        {
            decimal discount = Convert.ToInt32(numDiscount.Value);
            decimal discountValue = subtotal - (discount / 100 * subtotal);
            lblGrandTotal.Text = discountValue.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbStore.SelectedValue == null)
                {
                    MessageBox.Show("Please select store.");
                    return;
                }
                Order order = new Order();
                order.StoreId = Convert.ToInt32(cbStore.SelectedValue);
                order.StaffId = Convert.ToInt32(cbStaff.SelectedValue);
                order.OrderStatus = cbOrderStatus.SelectedItem.ToString();
                order.OrderDate = DateTime.Now;
                Customer customer = null;
                if (rdbNewCustomer.Checked)
                {
                    customer.FirstName = txtFirstName.Text.Trim();
                    customer.LastName = txtLastName.Text.Trim();
                    customer.Phone = txtPhone.Text.Trim();
                    customer.Email = txtEmail.Text.Trim();
                    customer.City = txtCity.Text.Trim();

                    if (string.IsNullOrWhiteSpace(customer.FirstName) ||
                        (string.IsNullOrWhiteSpace(customer.LastName))
                        )
                    {
                        MessageBox.Show("Please input customer infomation");
                        return;
                    }
                }
                else
                {
                    if (cbSelectCustomer.SelectedValue == null)
                    {
                        MessageBox.Show("Please select customer.");
                        return;
                    }

                    order.CustomerId = Convert.ToInt32(cbSelectCustomer.SelectedValue);
                }

                List<OrderItem> orderItems = new List<OrderItem>();
                foreach (DataGridViewRow row in dgvCart.Rows)
                {
                    OrderItem orderItem = new OrderItem();
                    orderItem.VehicleId = Convert.ToInt32(row.Cells["colVehicleId"].Value);
                    orderItem.Quantity = 1;
                    orderItem.ListPrice = Convert.ToDecimal(row.Cells["colPurchasePrice"].Value);
                    orderItem.Discount = 0;
                    orderItems.Add(orderItem);
                }

                OrderService orderService = new OrderService();
                int orderId = orderService.SaveOrder(order, customer, orderItems);

                if (orderId != 0)
                {
                    MessageBox.Show(
                        "Save Order Success : " + orderId,
                        "Confirm Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information

                        );
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {

        }
    }
}
