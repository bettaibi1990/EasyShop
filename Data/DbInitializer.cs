using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using EasyShop_Identity.Models;
using System.Threading.Tasks;
using System.Linq;

namespace EasyShop_Identity.Data
{
    public class DbInitializer
    {
        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public DbInitializer(AppDbContext context, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task Initialize()
        {
            // Appliquer les migrations
            await _context.Database.MigrateAsync();

            // Créer les rôles
            if (!await _roleManager.RoleExistsAsync("Admin"))
                await _roleManager.CreateAsync(new IdentityRole("Admin"));

            if (!await _roleManager.RoleExistsAsync("User"))
                await _roleManager.CreateAsync(new IdentityRole("User"));

            // ✅ CRÉER VOTRE ADMIN PERSONNALISÉ
            var adminUser = await _userManager.FindByEmailAsync("bettaibi1990@gmail.com");
            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = "bettaibi1990@gmail.com",
                    Email = "bettaibi1990@gmail.com",
                    EmailConfirmed = true
                };
                await _userManager.CreateAsync(adminUser, "12613948");
                await _userManager.AddToRoleAsync(adminUser, "Admin");
            }

            // Catégories par défaut
            if (!_context.Categories.Any())
            {
                _context.Categories.AddRange(
                    new Category { Name = "Électronique" },
                    new Category { Name = "Vêtements" },
                    new Category { Name = "Maison" },
                    new Category { Name = "Sport" }
                );
                await _context.SaveChangesAsync();
            }

            // Produits par défaut
            if (!_context.Products.Any())
            {
                _context.Products.AddRange(
                    new Product { Name = "Smartphone", Description = "Smartphone haut de gamme", Price = 899.990m, CategoryId = 1 },
                    new Product { Name = "T-shirt", Description = "T-shirt coton", Price = 29.990m, CategoryId = 2 },
                    new Product { Name = "Ordinateur", Description = "PC portable", Price = 1299.990m, CategoryId = 1 }
                );
                await _context.SaveChangesAsync();
            }
        }
    }
}