using Microsoft.AspNetCore.Mvc;
using EasyShop_Identity.Data;
using EasyShop_Identity.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Collections.Generic;
using System;

namespace EasyShop_Identity.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private const int PageSize = 8; // 🎯 Nombre de produits par page

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string search, int page = 1)
        {
            try
            {
                IQueryable<Product> produits = _context.Products;

                if (!string.IsNullOrEmpty(search))
                {
                    produits = produits.Where(p => p.Name.Contains(search));
                }

                // 📊 CALCUL PAGINATION
                var totalProducts = produits.Count();
                var totalPages = (int)Math.Ceiling(totalProducts / (double)PageSize);

                // 🎯 CORRECTION PAGE (éviter les pages hors limites)
                page = Math.Max(1, Math.Min(page, totalPages == 0 ? 1 : totalPages));

                // 📦 PRODUITS PAGINÉS
                var products = produits
                    .Skip((page - 1) * PageSize)
                    .Take(PageSize)
                    .ToList();

                // 📋 VIEWBAG POUR LA VUE
                ViewBag.CurrentPage = page;
                ViewBag.TotalPages = totalPages;
                ViewBag.SearchTerm = search;
                ViewBag.Categories = _context.Categories?.ToList() ?? new List<Category>();

                return View(products);
            }
            catch (Exception ex)
            {
                // En cas d'erreur, retourner une liste vide
                ViewBag.Categories = new List<Category>();
                return View(new List<Product>());
            }
        }

        public IActionResult Details(int id)
        {
            var produit = _context.Products
                .Include(p => p.Category)
                .FirstOrDefault(p => p.Id == id);

            if (produit == null)
                return NotFound();

            return View(produit);
        }

        public IActionResult ProductsByCategory(int id)
        {
            var categorie = _context.Categories.FirstOrDefault(c => c.Id == id);
            if (categorie == null)
                return NotFound();

            var produits = _context.Products
                .Where(p => p.CategoryId == id)
                .ToList();

            ViewBag.Categorie = categorie;
            return View(produits);
        }

        public IActionResult Categories()
        {
            var categories = _context.Categories?.ToList() ?? new List<Category>();
            return View(categories);
        }
    }
}