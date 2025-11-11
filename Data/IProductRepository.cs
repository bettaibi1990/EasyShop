using EasyShop_Identity.Models;
using System.Collections.Generic;

namespace EasyShop_Identity.Data
{
    public interface IProductRepository
    {
        IEnumerable<Product> GetAll();
        Product GetById(int id);
        void Add(Product product);
        void Update(Product product);
        void Delete(int id);
    }
}
