using System.Collections.Generic;
using EasyShop_Identity.Models;

namespace EasyShop_Identity.ViewModels
{
    public class OrderViewModel
    {
        public List<CartItemViewModel> CartItems { get; set; }
        public decimal TotalAmount { get; set; }

        public string UserEmail { get; set; }
        public string ShippingAddress { get; set; }
    }
}
