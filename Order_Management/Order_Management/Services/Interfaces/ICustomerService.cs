using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Order_Management.Models;


namespace Order_Management.Services.Interfaces
{
    public interface ICustomerService
    {
        void AddCustomer(Customer customer);
        List<Customer> GetAll();
    }
}
