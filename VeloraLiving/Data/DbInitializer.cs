using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeloraLiving.Models;

namespace VeloraLiving.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        var config = services.GetRequiredService<IConfiguration>();
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();

        await db.Database.MigrateAsync();

        foreach (var role in new[] { "Admin", "Customer" })
            if (!await roles.RoleExistsAsync(role))
                await roles.CreateAsync(new IdentityRole(role));

        if (!await db.Categories.AnyAsync())
        {
            var living = new Category { Name = "Living Room", Description = "Sofas, chairs and tables for relaxed Pakistani homes." };
            var bedroom = new Category { Name = "Bedroom", Description = "Calm beds, wardrobes and bedside pieces." };
            var dining = new Category { Name = "Dining", Description = "Tables and seating made for family meals." };
            var decor = new Category { Name = "Decor & Lighting", Description = "Lamps, mirrors, rugs and finishing touches." };
            db.Categories.AddRange(living, bedroom, dining, decor);
            await db.SaveChangesAsync();

            Product P(string n, string d, decimal price, int stock, string img, Category c, string mat, bool f = false) =>
                new() { Name = n, Description = d, Price = price, Stock = stock, ImageUrl = $"/images/products/{img}.svg", Category = c, Material = mat, IsFeatured = f };

            db.Products.AddRange(
                P("Zara 3-Seater Sofa", "A deep, comfortable three-seater in warm oatmeal fabric with solid sheesham legs. Perfect for family evenings and guests.", 189000, 8, "sofa", living, "Sheesham wood, premium fabric", true),
                P("Multan Lounge Chair", "A curved lounge chair with hand-finished wooden arms and a soft terracotta cushion.", 64500, 14, "chair", living, "Sheesham wood, cotton blend", true),
                P("Indus Coffee Table", "Low oval coffee table with a travertine-look top and storage shelf underneath.", 48500, 11, "coffee-table", living, "Engineered stone, oak veneer"),
                P("Noor TV Console", "Six-foot media console with cane doors, cable holes and soft-close drawers.", 92000, 6, "console", living, "Oak veneer, natural cane"),
                P("Hunza King Bed", "Upholstered king bed with a tall padded headboard and sturdy solid-wood frame.", 215000, 5, "bed", bedroom, "Solid wood, linen fabric", true),
                P("Ayesha Bedside Table", "Compact bedside table with one drawer and an open shelf for books.", 28500, 22, "bedside", bedroom, "Oak veneer"),
                P("Lahore Wardrobe", "Three-door wardrobe with hanging space, shelves and a full-length mirror.", 168000, 4, "wardrobe", bedroom, "MDF, walnut veneer"),
                P("Mehman Dining Table (6 Seater)", "A generous six-seater dining table made for dawat nights, with rounded safe edges.", 142000, 7, "dining-table", dining, "Sheesham wood", true),
                P("Karachi Dining Chair (Set of 2)", "Light, stackable dining chairs with padded seats in sage green.", 39000, 18, "dining-chair", dining, "Beech wood, fabric"),
                P("Roshni Floor Lamp", "Arched brass floor lamp with a linen shade and warm LED bulb included.", 24500, 25, "lamp", decor, "Brushed brass, linen", true),
                P("Sindh Hand-Knotted Rug", "Hand-knotted wool rug in clay, cream and indigo. Each piece is slightly unique.", 76000, 9, "rug", decor, "100% wool"),
                P("Chand Round Mirror", "Large round mirror with a thin walnut frame, ready to hang in hall or bedroom.", 19500, 0, "mirror", decor, "Walnut wood, glass"));
            await db.SaveChangesAsync();
        }

        // Demo accounts are for Development only. Change these passwords and
        // never use them in production. Real values can come from environment
        // variables: Seed__AdminPassword and Seed__CustomerPassword.
        await EnsureUser(users, db, "admin@veloraliving.pk", config["Seed:AdminPassword"] ?? "Admin12345", "Velora Admin", "Admin", "Lahore");
        await EnsureUser(users, db, "customer@veloraliving.pk", config["Seed:CustomerPassword"] ?? "Customer12345", "Demo Customer", "Customer", "Karachi");
    }

    private static async Task EnsureUser(UserManager<ApplicationUser> users, ApplicationDbContext db,
        string email, string password, string name, string role, string city)
    {
        var user = await users.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true };
            var result = await users.CreateAsync(user, password);
            if (!result.Succeeded) return;
            db.CustomerProfiles.Add(new CustomerProfile { UserId = user.Id, FullName = name, City = city, PhoneNumber = "0300-0000000" });
            await db.SaveChangesAsync();
        }
        if (!await users.IsInRoleAsync(user, role)) await users.AddToRoleAsync(user, role);
    }
}
