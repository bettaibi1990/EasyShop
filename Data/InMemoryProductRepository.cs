using EasyShop_Identity.Models;
using System.Collections.Generic;
using System.Linq;

namespace EasyShop_Identity.Data
{
    public class InMemoryProductRepository : IProductRepository
    {
        private readonly List<Product> _products = new();

        public IEnumerable<Product> GetAll() => _products;

        public Product GetById(int id) => _products.FirstOrDefault(p => p.Id == id);

        public void Add(Product product)
        {
            product.Id = _products.Count + 1;
            _products.Add(product);
        }

        public void Update(Product product)
        {
            var existing = GetById(product.Id);
            if (existing != null)
            {
                existing.Name = product.Name;
                existing.Description = product.Description;
                existing.Price = product.Price;
                existing.CategoryId = product.CategoryId;
                existing.ImageUrl = product.ImageUrl;
            }
        }

        public void Delete(int id)
        {
            var prod = GetById(id);
            if (prod != null)
                _products.Remove(prod);
        }
    }
}
