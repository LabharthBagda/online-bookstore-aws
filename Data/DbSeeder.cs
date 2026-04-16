using BookstoreAws.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BookstoreAws.Data;

public static class DbSeeder
{
    public const string AdminRole = "Admin";
    public const string UserRole = "User";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var db = services.GetRequiredService<ApplicationDbContext>();
        var configuration = services.GetRequiredService<IConfiguration>();

        foreach (var role in new[] { AdminRole, UserRole })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var adminEmail = configuration["SeedAdmin:Email"] ?? "admin@bookstore.local";
        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FullName = configuration["SeedAdmin:FullName"] ?? "System Administrator",
                PhoneNumber = "9999999999",
                Address = "Bookstore Head Office"
            };

            var password = configuration["SeedAdmin:Password"] ?? "Admin@12345";
            var result = await userManager.CreateAsync(admin, password);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException("Unable to seed admin user: " +
                    string.Join("; ", result.Errors.Select(e => e.Description)));
            }
        }

        if (!await userManager.IsInRoleAsync(admin, AdminRole))
        {
            await userManager.AddToRoleAsync(admin, AdminRole);
        }

        if (!await db.Categories.AnyAsync())
        {
            db.Categories.AddRange(
                new Category { Name = "Computer Science", Description = "Programming, cloud, and software engineering books." },
                new Category { Name = "Business", Description = "Management, startups, and leadership." },
                new Category { Name = "Fiction", Description = "Novels and literary classics." },
                new Category { Name = "Self Help", Description = "Personal growth and productivity." }
            );

            await db.SaveChangesAsync();
        }

        if (!await db.Books.AnyAsync())
        {
            var categories = await db.Categories.ToDictionaryAsync(c => c.Name, c => c.Id);

            db.Books.AddRange(
                new Book
                {
                    Title = "Cloud Native .NET",
                    Author = "Riya Thomas",
                    ISBN = "9789355510012",
                    CategoryId = categories["Computer Science"],
                    Description = "A practical guide to building scalable .NET applications for modern cloud platforms.",
                    Price = 799,
                    StockQuantity = 15,
                    ImageUrl = "https://images.unsplash.com/photo-1515879218367-8466d910aaa4?auto=format&fit=crop&w=900&q=80"
                },
                new Book
                {
                    Title = "Entity Framework Core in Action",
                    Author = "Jon P Smith",
                    ISBN = "9781617298363",
                    CategoryId = categories["Computer Science"],
                    Description = "A hands-on book for designing data access layers with EF Core and relational databases.",
                    Price = 1199,
                    StockQuantity = 8,
                    ImageUrl = "https://images.unsplash.com/photo-1532012197267-da84d127e765?auto=format&fit=crop&w=900&q=80"
                },
                new Book
                {
                    Title = "The Pragmatic Startup",
                    Author = "Meera Kapoor",
                    ISBN = "9788195123401",
                    CategoryId = categories["Business"],
                    Description = "Lessons in validating ideas, building teams, and operating a resilient digital business.",
                    Price = 549,
                    StockQuantity = 4,
                    ImageUrl = "https://images.unsplash.com/photo-1553729784-e91953dec042?auto=format&fit=crop&w=900&q=80"
                },
                new Book
                {
                    Title = "River of Stories",
                    Author = "Ananya Sen",
                    ISBN = "9780143440020",
                    CategoryId = categories["Fiction"],
                    Description = "A warm contemporary novel about family, memory, and the cities we carry with us.",
                    Price = 399,
                    StockQuantity = 20,
                    ImageUrl = "https://images.unsplash.com/photo-1512820790803-83ca734da794?auto=format&fit=crop&w=900&q=80"
                },
                new Book
                {
                    Title = "Deep Work Habits",
                    Author = "Arjun Rao",
                    ISBN = "9789387779004",
                    CategoryId = categories["Self Help"],
                    Description = "Simple systems for focus, planning, and sustainable high-quality work.",
                    Price = 349,
                    StockQuantity = 12,
                    ImageUrl = "https://images.unsplash.com/photo-1497633762265-9d179a990aa6?auto=format&fit=crop&w=900&q=80"
                }
            );

            await db.SaveChangesAsync();
        }
    }
}
