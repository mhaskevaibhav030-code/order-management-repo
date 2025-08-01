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
    public class ProductService : IProductService
    {
        private List<Product> _products;
        private readonly JsonRepository<Product> _repo;

        public ProductService()
        {
            _repo = new JsonRepository<Product>(Application.StartupPath + "\\json\\products.json");
        }

        public void AddProduct(Product product)
        {
            _products = _repo.Load() ?? new List<Product>();
            _products.Add(product);
            _repo.Save(_products);
        }

        public List<Product> GetAll()
        {
            _products = _repo.Load() ?? new List<Product>();
            return _products;
        }
    }
}
