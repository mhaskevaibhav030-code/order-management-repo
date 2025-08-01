using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Order_Management.Models;
using Order_Management.Services.Implementations;

namespace Order_Management.UI.Views
{
    public partial class ProductSelectorForm : Form
    {
        public HelperClass.AddActivityDelegate OnActivity;
        public List<OrderItem> SelectedOrderItems = new List<OrderItem>();
        public Order order;
        public Order _existingOrder;
        private OrderService orderService;
        private CustomerService customerService;
        private ProductService productService;

        private List<Order> _orders;
        private List<Product> _products;
        private List<Customer> _customers;
        public string action;

        public ProductSelectorForm(Order existingOrder = null)
        {
            InitializeComponent();

            _existingOrder = existingOrder;

            action = string.Empty;
            _customers = new List<Customer>();
            _products = new List<Product>();
            _orders = new List<Order>();

            customerService = new CustomerService();
            productService = new ProductService();
            orderService = new OrderService();

            LoadData();

            if (_existingOrder != null)
            {
                action = "Edit";
                PopulateExistingOrder(_existingOrder);
            }
        }

        private void LoadData()
        {
            _customers = customerService.GetAll();
            _products = productService.GetAll();
            _orders = orderService.GetAll();

            cmbCustomer.DataSource = _customers.Select(c => new { c.CustId, c.CustomerName }).ToList();
            cmbCustomer.ValueMember = "CustId";
            cmbCustomer.DisplayMember = "CustomerName";
            cmbCustomer.SelectedIndex = -1;

            dtpOrderDate.Value = DateTime.Now;
            txtOrderId.Text = GetNextId().ToString();
        }

        private int GetNextId()
        {
            if (_orders.Any())
                return _orders.Max(o => o.OrderId) + 1;
            else
                return 1;
        }

        private void PreFillGrid(List<OrderItem> items)
        {
            foreach (var item in items)
            {
                var product = _products.FirstOrDefault(p => p.ProdId == item.ProdId);
                if (product != null)
                {
                    int idx = dgvProdQty.Rows.Add();
                    var row = dgvProdQty.Rows[idx];
                    row.Cells["colId"].Value = product.ProdId;
                    row.Cells["colProdName"].Value = product.ProductName;
                    row.Cells["colUnitPrice"].Value = product.UnitPrice;
                    row.Cells["colQty"].Value = item.Quantity;
                    row.Cells["colAmt"].Value = (product.UnitPrice * item.Quantity).ToString("0.00");
                }
            }

            UpdateTotalLabel();
        }

        private void PopulateExistingOrder(Order order)
        {
            txtOrderId.Text = order.OrderId.ToString();
            dtpOrderDate.Value = order.OrderDate;
            cmbCustomer.SelectedValue = order.CustId;
            txtRemarks.Text = order.Remarks;

            PreFillGrid(order.Products);
        }

        private void dgvProdQty_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgvProdQty.CurrentCell.ColumnIndex == dgvProdQty.Columns["colProdName"].Index && e.Control is TextBox)
            {
                TextBox txtProdName = (TextBox)e.Control;

                txtProdName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                txtProdName.AutoCompleteSource = AutoCompleteSource.CustomSource;

                var autoSource = new AutoCompleteStringCollection();

                autoSource.AddRange(_products.Select(p => p.ProductName).ToArray());
                txtProdName.AutoCompleteCustomSource = autoSource;
            }
        }

        private void dgvProdQty_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            var row = dgvProdQty.Rows[e.RowIndex];
            int qty = 0;
            decimal price = 0;

            if (e.ColumnIndex == dgvProdQty.Columns["colProdName"].Index)
            {
                string name = Convert.ToString(row.Cells["colProdName"].Value);
                var product = _products.FirstOrDefault(p => p.ProductName.Equals(name, StringComparison.OrdinalIgnoreCase));
                if (product != null)
                {
                    row.Cells["colId"].Value = product.ProdId;
                    row.Cells["colUnitPrice"].Value = product.UnitPrice;
                    if (row.Cells["colQty"].Value != null && int.TryParse(row.Cells["colQty"].Value.ToString(), out qty))
                    {
                        row.Cells["colAmt"].Value = (product.UnitPrice * qty).ToString("0.00");
                    }
                }
                else
                {
                    MessageBox.Show("Invalid product name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    row.Cells["colId"].Value = null;
                    row.Cells["colUnitPrice"].Value = null;
                    row.Cells["colAmt"].Value = null;
                }
            }

            if (e.ColumnIndex == dgvProdQty.Columns["colQty"].Index)
            {
                if (row.Cells["colQty"].Value != null && int.TryParse(row.Cells["colQty"].Value.ToString(), out qty) && qty > 0)
                {
                    if (row.Cells["colUnitPrice"].Value != null &&
                        decimal.TryParse(row.Cells["colUnitPrice"].Value.ToString(), out price))
                    {
                        row.Cells["colAmt"].Value = (price * qty).ToString("0.00");
                    }
                }
                else
                {
                    row.Cells["colAmt"].Value = null;
                }
            }

            UpdateTotalLabel();
        }

        private void UpdateTotalLabel()
        {
            decimal grandTotal = 0;
            decimal total = 0;

            foreach (DataGridViewRow row in dgvProdQty.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells["colAmt"].Value != null && decimal.TryParse(row.Cells["colAmt"].Value.ToString(), out total))
                {
                    grandTotal += total;
                }
            }

            lblTotalAmt.Text = grandTotal.ToString("0.00");
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            int qty = 0;
            SelectedOrderItems.Clear();

            if (txtOrderId.Text.Trim() == "")
            {
                MessageBox.Show("Please enter order id");
                txtOrderId.Focus();
                return;
            }
            if (cmbCustomer.SelectedValue == null)
            {
                MessageBox.Show("Please select a customer.");
                cmbCustomer.Focus();
                return;
            }

            foreach (DataGridViewRow row in dgvProdQty.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells["colId"].Value != null &&
                    row.Cells["colQty"].Value != null &&
                    int.TryParse(row.Cells["colQty"].Value.ToString(), out qty) && qty > 0)
                {
                    SelectedOrderItems.Add(new OrderItem
                        {
                            ProdId = Convert.ToInt32(row.Cells["colId"].Value),
                            Quantity = qty
                        });
                }
            }

            if (SelectedOrderItems.Count == 0)
            {
                MessageBox.Show("Please select products and quantity.");
                return;
            }

            order = new Order
            {
                OrderId = Convert.ToInt32(txtOrderId.Text),
                CustId = Convert.ToInt32(cmbCustomer.SelectedValue),
                OrderDate = dtpOrderDate.Value,
                Remarks = txtRemarks.Text,
                Products = SelectedOrderItems,
                OrderAmt = Convert.ToDecimal(lblTotalAmt.Text)
            };

            if (action == "Edit")
            {
                _orders.Remove(_existingOrder);
                orderService.AddOrder(_orders);
            }

            _orders.Add(order);
            orderService.AddOrder(_orders);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            _orders.Remove(_existingOrder);
            orderService.AddOrder(_orders);

            action = "Delete";

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
