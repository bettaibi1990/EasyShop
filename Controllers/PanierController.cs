using Microsoft.AspNetCore.Mvc;
using EasyShop_Identity.Data;
using EasyShop_Identity.Models.Help;
using EasyShop_Identity.Models;
using System.Linq;
using System.Text;
using System.Collections.Generic;

namespace EasyShop_Identity.Controllers
{
    public class PanierController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ListeCart _cart;

        public PanierController(AppDbContext context, ListeCart cart)
        {
            _context = context;
            _cart = cart;
        }

        // Afficher le panier
        public IActionResult Index()
        {
            var items = _cart.GetItems();
            ViewBag.Total = _cart.GetTotal();
            return View(items ?? new List<CartItem>());
        }

        // Ajouter un produit au panier
        public IActionResult AddToCart(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);
            if (product != null)
                _cart.AddItem(product);

            // Mise à jour du compteur
            int count = _cart.Count();
            HttpContext.Session.SetInt32("CartCount", count);

            return RedirectToAction("Index", "Home");
        }

        // Supprimer un produit du panier
        public IActionResult RemoveFromCart(int id)
        {
            _cart.RemoveItem(id);

            // Mise à jour du compteur
            int count = _cart.Count();
            HttpContext.Session.SetInt32("CartCount", count);

            return RedirectToAction("Index");
        }

        // Vider le panier
        public IActionResult ClearCart()
        {
            _cart.Clear();
            HttpContext.Session.SetInt32("CartCount", 0);
            return RedirectToAction("Index");
        }

        // Page de validation avant confirmation
        public IActionResult Checkout()
        {
            var items = _cart.GetItems();
            if (items == null || !items.Any())
                return RedirectToAction("Index");

            ViewBag.Total = _cart.GetTotal();
            return View(items);
        }

        // Confirmation de commande → redirige vers la facture
        [HttpPost]
        public IActionResult Confirmation()
        {
            var items = _cart.GetItems();
            if (items == null || !items.Any())
                return RedirectToAction("Index");

            // Sauvegarde temporaire pour la facture
            TempData["FactureProduits"] = System.Text.Json.JsonSerializer.Serialize(items);
            TempData["FactureTotal"] = _cart.GetTotal().ToString();

            _cart.Clear();
            HttpContext.Session.SetInt32("CartCount", 0);

            return RedirectToAction("Facture");
        }

        // Affichage de la facture
        public IActionResult Facture()
        {
            if (TempData["FactureProduits"] == null || TempData["FactureTotal"] == null)
                return RedirectToAction("Index", "Home");

            var produitsJson = TempData["FactureProduits"]?.ToString() ?? "[]";
            var totalJson = TempData["FactureTotal"]?.ToString() ?? "0";

            var produits = System.Text.Json.JsonSerializer.Deserialize<List<CartItem>>(produitsJson)
                ?? new List<CartItem>();

            ViewBag.Total = decimal.TryParse(totalJson, out decimal total) ? total : 0m;

            return View(produits);
        }

        // Télécharger la facture
        public IActionResult DownloadFacture()
        {
            if (TempData["FactureProduits"] == null)
                return RedirectToAction("Index", "Home");

            var produitsJson = TempData["FactureProduits"]?.ToString() ?? "[]";
            var produits = System.Text.Json.JsonSerializer.Deserialize<List<CartItem>>(produitsJson)
                ?? new List<CartItem>();

            var total = produits.Sum(p => p.Price * p.Quantity);

            var sb = new StringBuilder();
            sb.AppendLine("===== FACTURE EASYSHOP =====");
            sb.AppendLine($"Date : {DateTime.Now:dd/MM/yyyy HH:mm}");
            sb.AppendLine("------------------------------");
            foreach (var p in produits)
                sb.AppendLine($"{p.Name} x{p.Quantity} - {p.Price * p.Quantity} DT");
            sb.AppendLine("------------------------------");
            sb.AppendLine($"TOTAL : {total} DT");
            sb.AppendLine("Merci pour votre achat !");

            var bytes = Encoding.UTF8.GetBytes(sb.ToString());
            return File(bytes, "text/plain", $"Facture-EasyShop-{DateTime.Now:yyyyMMdd-HHmmss}.txt");
        }
    }
}