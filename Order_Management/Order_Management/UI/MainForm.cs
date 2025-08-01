using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Order_Management.UI.Views;

namespace Order_Management.UI
{
    public partial class MainForm : Form
    {
        ActivityView activityView;
        ProductView productView;
        CustomerView customerView;
        OrderView orderView;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            activityView = new ActivityView();
            
            activityView.Dock = DockStyle.Fill;
            pnlActivity.Controls.Add(activityView);
        }

        private void AddActivity(int node, string activityText)
        {
            activityView.AddEntry(node, activityText);
        }

        private void productsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            productView = new ProductView();
            productView.OnActivity = AddActivity;

            LoadView(productView);
        }

        private void customersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            customerView = new CustomerView();
            customerView.OnActivity = AddActivity;
            LoadView(customerView);
        }

        private void ordersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            orderView = new OrderView();
            orderView.OnActivity = AddActivity;
            LoadView(orderView);
        }

        private void LoadView(UserControl view)
        {
            foreach (Control ctrl in pnlView.Controls)
            {
                ctrl.Dispose();
            }
            pnlView.Controls.Clear();

            view.Dock = DockStyle.Fill;
            pnlView.Controls.Add(view);
        }
    }
}
