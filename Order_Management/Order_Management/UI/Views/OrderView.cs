using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Order_Management.Models;
using Order_Management.Services.Implementations;

namespace Order_Management.UI.Views
{
    public partial class OrderView : UserControl
    {
        public HelperClass.AddActivityDelegate OnActivity;
        private OrderService orderService;
        private CustomerService customerService;
        private Order _order;
        private List<Order> _orders;
        private List<Customer> _customers;

        public OrderView()
        {
            InitializeComponent();

            _customers = new List<Customer>();
            _orders = new List<Order>();

            orderService = new OrderService();
            customerService = new CustomerService();

            LoadData();
            LoadOrders();
        }

        private void LoadData()
        {
            try
            {
                _customers = customerService.GetAll();
                _orders = orderService.GetAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error in LoadData() - " + ex.Message);
            }
        }

        private async void LoadOrders()
        {
            try
            {
                _orders = await Task.Run(() => orderService.GetAll());

                dgvOrders.Rows.Clear();
                foreach (var or in _orders)
                {
                    int idx = dgvOrders.Rows.Add();
                    var row = dgvOrders.Rows[idx];

                    row.Cells["colOrderId"].Value = or.OrderId;
                    row.Cells["colCustId"].Value = or.CustId;
                    row.Cells["colCustName"].Value = _customers.FirstOrDefault(c => c.CustId == or.CustId).CustomerName;
                    row.Cells["colOrderDate"].Value = or.OrderDate;
                    row.Cells["colAmt"].Value = or.OrderAmt;
                    row.Cells["colRemark"].Value = or.Remarks;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error in LoadOrders() - " + ex.Message);
            }
        }

        private void dgvOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dgvOrders.Columns[e.ColumnIndex].Name == "colViewOrder" && e.RowIndex >= 0)
                {
                    int orderId = Convert.ToInt32(dgvOrders.CurrentRow.Cells["colOrderId"].Value);
                    var order = _orders.FirstOrDefault(o => o.OrderId == orderId); //_orders[e.RowIndex];
                    ProductSelectorForm productSelectorForm = new ProductSelectorForm(order);

                    if (productSelectorForm.ShowDialog() == DialogResult.OK)
                    {

                        if (OnActivity != null)
                        {
                            if (productSelectorForm.action == "Edit")
                            {
                                OnActivity((int)HelperClass.ActivityType.Order, "Order #" + orderId + " Edited");
                            }
                            else if (productSelectorForm.action == "Delete")
                            {
                                OnActivity((int)HelperClass.ActivityType.Order, "Order #" + orderId + " Deleted");
                            }
                        }

                        LoadOrders();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error in ViewOrder - " + ex.Message);
            }
        }

        private void btnCreateOrder_Click(object sender, EventArgs e)
        {
            var selector = new ProductSelectorForm();
            if (selector.ShowDialog() == DialogResult.OK)
            {
                _order = selector.order;

                if (OnActivity != null)
                {
                    OnActivity((int)HelperClass.ActivityType.Order, "Order #" + _order.OrderId + " Added");
                }

                LoadOrders();
            }
        }
    }
}
