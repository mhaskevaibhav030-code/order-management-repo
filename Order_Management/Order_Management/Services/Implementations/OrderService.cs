using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Order_Management.Models;
using Order_Management.DAL;
using Order_Management.Services.Interfaces;

namespace Order_Management.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private List<Order> _orders;
        private readonly JsonRepository<Order> _repo;

        public OrderService()
        {
            _repo = new JsonRepository<Order>(Application.StartupPath + "\\json\\orders.json");
        }
        public void AddOrder(List<Order> orders)
        {
            _orders = _repo.Load() ?? new List<Order>();
            _repo.Save(orders);
        }

        public List<Order> GetAll()
        {
            _orders = _repo.Load() ?? new List<Order>();
            return _orders.OrderBy(o => o.OrderId).ToList();
        }
    }
}
