using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using EasyShop_Identity.Data;
using EasyShop_Identity.Models.Help;
using EasyShop_Identity.Models;

var builder = WebApplication.CreateBuilder(args);

// SERVICES
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 8;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ListeCart>();
builder.Services.AddSession();
builder.Services.AddControllersWithViews();

builder.WebHost.UseUrls("http://localhost:5050");

var app = builder.Build();

// ✅ CRÉATION DE L'ADMIN AU DÉMARRAGE (CORRIGÉ)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

    // Créer rôle Admin
    if (!await roleManager.RoleExistsAsync("Admin"))
        await roleManager.CreateAsync(new IdentityRole("Admin"));

    // Créer VOTRE admin
    var admin = await userManager.FindByEmailAsync("bettaibi1990@gmail.com");
    if (admin == null)
    {
        admin = new IdentityUser
        {
            UserName = "bettaibi1990@gmail.com",
            Email = "bettaibi1990@gmail.com",
            EmailConfirmed = true
        };
        var result = await userManager.CreateAsync(admin, "12613948");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(admin, "Admin");
            Console.WriteLine("Admin cree : bettaibi1990@gmail.com / 12613948");
        }
        else
        {
            // Afficher les erreurs
            foreach (var error in result.Errors)
            {
                Console.WriteLine($"Erreur: {error.Description}");
            }
        }
    }
    else
    {
        Console.WriteLine("Admin existe deja");
    }
}

app.UseSession();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();