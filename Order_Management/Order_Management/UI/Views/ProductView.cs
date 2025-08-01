using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Order_Management.Services.Implementations;
using Order_Management.Models;

namespace Order_Management.UI.Views
{
    public partial class ProductView : UserControl
    {
        private ProductService productService;
        private Product product;
        private List<Product> _products;

        public HelperClass.AddActivityDelegate OnActivity;

        public ProductView()
        {
            InitializeComponent();

            try
            {
                dgvProduct.ReadOnly = true;

                _products = new List<Product>();
                productService = new ProductService();
                product = new Product();

                LoadProducts();
                txtProdName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private int GetNextId()
        {
            if (_products != null)
                if (_products.Count > 0)
                    return _products.Max(p => p.ProdId) + 1;
                else
                    return 1;
            else
                return 1;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (String.IsNullOrEmpty(txtProdName.Text.Trim()))
                {
                    MessageBox.Show("Please enter Product Name.");
                    txtProdName.Focus();
                    return;
                }
                if (String.IsNullOrEmpty(txtUnitPrice.Text.Trim()))
                {
                    MessageBox.Show("Please enter Unit Price.");
                    txtUnitPrice.Focus();
                    return;
                }

                product.ProdId = Convert.ToInt32(txtId.Text.Trim());
                product.ProductName = txtProdName.Text.Trim();
                product.UnitPrice = Convert.ToDecimal(txtUnitPrice.Text.Trim());

                productService.AddProduct(product);

                if (OnActivity != null)
                {
                    OnActivity((int)HelperClass.ActivityType.Product, "Product #" + product.ProdId + " Added");
                }

                txtId.Text = GetNextId().ToString();
                txtProdName.Text = "";
                txtUnitPrice.Text = "";

                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while saving Product - " + ex.Message);
            }
        }

        private async void LoadProducts()
        {
            try
            {
                _products = await Task.Run(() => productService.GetAll());

                if (_products != null)
                {
                    dgvProduct.Rows.Clear();
                    foreach (var prod in _products.OrderBy(p => p.ProdId).ToList())
                    {
                        int idx = dgvProduct.Rows.Add();
                        var row = dgvProduct.Rows[idx];

                        row.Cells["colId"].Value = prod.ProdId;
                        row.Cells["colName"].Value = prod.ProductName;
                        row.Cells["colUnitPrice"].Value = prod.UnitPrice;
                    }
                }

                txtId.Text = GetNextId().ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error in LoadProducts() - " + ex.Message);
            }
        }
    }
}
