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
    public partial class CustomerView : UserControl
    {
        private Customer customer;
        private CustomerService customerService;
        private List<Customer> _customers;
        public HelperClass.AddActivityDelegate OnActivity;

        public CustomerView()
        {
            InitializeComponent();

            try
            {
                _customers = new List<Customer>();
                customerService = new CustomerService();
                customer = new Customer();

                LoadCustomers();

                txtCustName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private int GetNextId()
        {
            if (_customers != null)
                if (_customers.Count > 0)
                    return _customers.Max(c => c.CustId) + 1;
                else
                    return 1;
            else
                return 1;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (String.IsNullOrEmpty(txtCustName.Text.Trim()))
                {
                    MessageBox.Show("Please enter Customer Name.");
                    txtCustName.Focus();
                }

                customer.CustId = Convert.ToInt32(txtId.Text.Trim());
                customer.CustomerName = txtCustName.Text.Trim();
                customer.Email = txtEmail.Text.Trim();
                customer.PhoneNo = txtPhoneNo.Text.Trim();
                customer.Address = txtAddress.Text.Trim();

                customerService.AddCustomer(customer);

                if (OnActivity != null)
                {
                    OnActivity((int)HelperClass.ActivityType.Customer, "Customer #" + customer.CustId + " Added");
                }

                txtId.Text = GetNextId().ToString();
                txtCustName.Text = "";
                txtEmail.Text = "";
                txtPhoneNo.Text = "";
                txtAddress.Text = "";

                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void LoadCustomers()
        {
            try
            {
                _customers = await Task.Run(() => customerService.GetAll());

                if (_customers != null)
                {
                    dgvCustomer.Rows.Clear();
                    foreach (var cust in _customers.OrderBy(c => c.CustId).ToList())
                    {
                        int idx = dgvCustomer.Rows.Add();
                        var row = dgvCustomer.Rows[idx];

                        row.Cells["colId"].Value = cust.CustId;
                        row.Cells["colName"].Value = cust.CustomerName;
                        row.Cells["colEmail"].Value = cust.Email;
                        row.Cells["colPhoneNo"].Value = cust.PhoneNo;
                        row.Cells["colAddress"].Value = cust.Address;
                    }

                    txtId.Text = GetNextId().ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
