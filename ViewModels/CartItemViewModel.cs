using EasyShop_Identity.Models;

namespace EasyShop_Identity.ViewModels
{
    public class CartItemViewModel
    {
        public Product Product { get; set; }
        public int Quantity { get; set; }

        public decimal Total => Product.Price * Quantity;
    }
}
