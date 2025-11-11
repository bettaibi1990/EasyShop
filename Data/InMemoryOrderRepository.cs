using EasyShop_Identity.Models;
using System.Collections.Generic;
using System.Linq;

namespace EasyShop_Identity.Data
{
    public class InMemoryOrderRepository : IOrderRepository
    {
        private readonly List<Order> _orders = new();

        public IEnumerable<Order> GetAll() => _orders;

        public Order GetById(int id) => _orders.FirstOrDefault(o => o.Id == id);

        public void Add(Order order)
        {
            order.Id = _orders.Count + 1;
            _orders.Add(order);
        }
    }
}
