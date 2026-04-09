using EcommerceConsoleApp.Models;

namespace EcommerceConsoleApp.Services
{
    public class ProductRepository
    {
        private readonly List<Product> _products = new()
        {
            new Product { Id = 1, Name = "Laptop", Price = 18000 },
            new Product { Id = 2, Name = "Phone", Price = 9000 },
            new Product { Id = 3, Name = "Tablet", Price = 5500 }
        };

        public IEnumerable<Product> GetAll() => _products;

        public Product? GetById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }
    }
}
