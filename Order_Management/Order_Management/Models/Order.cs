using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Order_Management.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string Remarks { get; set; }
        public int CustId { get; set; }
        public List<OrderItem> Products { get; set; }
        public Decimal OrderAmt { get; set; }

        public override bool Equals(object obj)
        {
            var other = obj as Order;
            if (other == null) return false;
            return this.OrderId == other.OrderId;
        }

        public override int GetHashCode()
        {
            return this.OrderId.GetHashCode();
        }
    }

    public class OrderItem
    {
        public int ProdId { get; set; }
        public int Quantity { get; set; }
    }
}
