using EasyShop_Identity.Models;
using EasyShop_Identity.Models.Help;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace EasyShop_Identity.Models.Help
{
    public class ListeCart
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string SessionKey = "Panier";

        public ListeCart(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ISession Session => _httpContextAccessor.HttpContext.Session;

        // ✅ Récupère tous les produits du panier
        public List<CartItem> GetItems()
        {
            var json = Session.GetString(SessionKey);
            return string.IsNullOrEmpty(json)
                ? new List<CartItem>()
                : JsonSerializer.Deserialize<List<CartItem>>(json) ?? new List<CartItem>();
        }

        // ✅ Ajoute un produit au panier
        public void AddItem(Product product)
        {
            var items = GetItems();
            var existingItem = items.FirstOrDefault(i => i.ProductId == product.Id);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                items.Add(new CartItem
                {
                    ProductId = product.Id,
                    Name = product.Name,
                    Price = product.Price,
                    ImageUrl = product.ImageUrl,
                    Quantity = 1
                });
            }
            Save(items);
        }

        // ✅ Supprime un produit du panier
        public void RemoveItem(int productId)
        {
            var items = GetItems();
            var item = items.FirstOrDefault(p => p.ProductId == productId);
            if (item != null)
            {
                if (item.Quantity > 1)
                {
                    item.Quantity--;
                }
                else
                {
                    items.Remove(item);
                }
            }
            Save(items);
        }

        // ✅ Vide le panier
        public void Clear()
        {
            Session.Remove(SessionKey);
        }

        // ✅ Sauvegarde la liste dans la session
        private void Save(List<CartItem> items)
        {
            Session.SetString(SessionKey, JsonSerializer.Serialize(items));
        }

        // ✅ Compte total d'articles dans le panier
        public int Count()
        {
            return GetItems().Sum(i => i.Quantity);
        }

        // ✅ Calcule le total du panier
        public decimal GetTotal()
        {
            return GetItems().Sum(i => i.Price * i.Quantity);
        }
    }
}