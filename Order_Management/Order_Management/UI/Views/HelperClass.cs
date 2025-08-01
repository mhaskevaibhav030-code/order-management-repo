using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Order_Management.UI.Views
{
    public class HelperClass
    {
        public enum ActivityType
        {
            Product = 0,
            Customer = 1,
            Order = 2
        }

        //used  callback to update/log Activity Feed treeviw 
        public delegate void AddActivityDelegate(int node, string activityText);
    }
}
