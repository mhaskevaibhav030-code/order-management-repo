using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Order_Management.Models;

namespace Order_Management.Services.Interfaces
{
    public interface IOrderService
    {
        void AddOrder(List<Order> orders);
        List<Order> GetAll();
    }
}
