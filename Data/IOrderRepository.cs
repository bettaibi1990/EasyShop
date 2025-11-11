using EasyShop_Identity.Models;
using System.Collections.Generic;

namespace EasyShop_Identity.Data
{
    public interface IOrderRepository
    {
        IEnumerable<Order> GetAll();
        Order GetById(int id);
        void Add(Order order);
    }
}
