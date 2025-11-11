using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EasyShop_Identity.Data;
using EasyShop_Identity.Models;
using System.Threading.Tasks;
using System.Linq;

namespace EasyShop_Identity.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<IdentityUser> _userManager;

        public AdminController(AppDbContext context, RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.ProductsCount = await _context.Products.CountAsync();
            ViewBag.CategoriesCount = await _context.Categories.CountAsync();
            ViewBag.UsersCount = await _userManager.Users.CountAsync();
            ViewBag.RolesCount = await _roleManager.Roles.CountAsync();
            return View();
        }

        // ---------- PRODUITS ----------
        public async Task<IActionResult> Products()
        {
            var products = await _context.Products.Include(p => p.Category).ToListAsync();
            return View(products);
        }

        public IActionResult AddProduct()
        {
            ViewBag.Categories = _context.Categories.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddProduct(Product produit)
        {
            if (ModelState.IsValid)
            {
                await _context.Products.AddAsync(produit);
                await _context.SaveChangesAsync();
                return RedirectToAction("Products");
            }
            ViewBag.Categories = _context.Categories.ToList();
            return View(produit);
        }

        public async Task<IActionResult> EditProduct(int id)
        {
            var produit = await _context.Products.FindAsync(id);
            if (produit == null) return NotFound();

            ViewBag.Categories = _context.Categories.ToList();
            return View(produit);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProduct(Product produit)
        {
            if (ModelState.IsValid)
            {
                _context.Products.Update(produit);
                await _context.SaveChangesAsync();
                return RedirectToAction("Products");
            }
            ViewBag.Categories = _context.Categories.ToList();
            return View(produit);
        }

        public async Task<IActionResult> DeleteProduct(int id)
        {
            var produit = await _context.Products.FindAsync(id);
            if (produit != null)
            {
                _context.Products.Remove(produit);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Products");
        }

        // ---------- CATEGORIES ----------
        public async Task<IActionResult> Categories()
        {
            var categories = await _context.Categories.ToListAsync();
            return View(categories);
        }

        public IActionResult AddCategory() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCategory(Category cat)
        {
            if (ModelState.IsValid)
            {
                await _context.Categories.AddAsync(cat);
                await _context.SaveChangesAsync();
                return RedirectToAction("Categories");
            }
            return View(cat);
        }

        public async Task<IActionResult> EditCategory(int id)
        {
            var cat = await _context.Categories.FindAsync(id);
            return cat == null ? NotFound() : View(cat);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCategory(Category cat)
        {
            if (ModelState.IsValid)
            {
                _context.Categories.Update(cat);
                await _context.SaveChangesAsync();
                return RedirectToAction("Categories");
            }
            return View(cat);
        }

        public async Task<IActionResult> DeleteCategory(int id)
        {
            var cat = await _context.Categories.FindAsync(id);
            if (cat != null)
            {
                _context.Categories.Remove(cat);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Categories");
        }

        // ---------- ROLES ----------
        public async Task<IActionResult> Roles()
        {
            var roles = await _roleManager.Roles.ToListAsync();
            return View(roles);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddRole(string roleName)
        {
            if (!string.IsNullOrEmpty(roleName) && !await _roleManager.RoleExistsAsync(roleName))
            {
                await _roleManager.CreateAsync(new IdentityRole(roleName));
            }
            return RedirectToAction("Roles");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteRole(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role != null)
            {
                await _roleManager.DeleteAsync(role);
            }
            return RedirectToAction("Roles");
        }

        // ---------- UTILISATEURS ----------
        public async Task<IActionResult> Users()
        {
            var users = await _userManager.Users.ToListAsync();
            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                await _userManager.DeleteAsync(user);
            }
            return RedirectToAction("Users");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddRoleToUser(string userId, string roleName)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null && !string.IsNullOrEmpty(roleName))
            {
                if (!await _userManager.IsInRoleAsync(user, roleName))
                {
                    await _userManager.AddToRoleAsync(user, roleName);
                }
            }
            return RedirectToAction("Users");
        }
    }
}