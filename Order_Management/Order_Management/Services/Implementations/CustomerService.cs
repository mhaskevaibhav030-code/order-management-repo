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
    public class CustomerService : ICustomerService
    {
        private List<Customer> _customers;
        private readonly JsonRepository<Customer> _repo;

        public CustomerService()
        {
            _repo = new JsonRepository<Customer>(Application.StartupPath + "\\json\\customers.json");
        }
        public void AddCustomer(Customer customer)
        {
            _customers = _repo.Load() ?? new List<Customer>();
            _customers.Add(customer);
            _repo.Save(_customers);
        }

        public List<Customer> GetAll()
        {
            _customers = _repo.Load() ?? new List<Customer>();
            return _customers;
        }
    }
}
