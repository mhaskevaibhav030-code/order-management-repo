using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Order_Management.UI.Views
{
    public partial class ActivityView : UserControl
    {
        public ActivityView()
        {
            InitializeComponent();
        }

        public void AddEntry(int node, string activityText)
        {
            trvActivity.Nodes[node].Nodes.Add(activityText);
            trvActivity.Nodes[node].Expand();
        }
    }
}
