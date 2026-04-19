using BookstoreAws.Models;
using Microsoft.AspNetCore.Identity;
using MongoDB.Driver;

namespace BookstoreAws.Data;

public static class DbSeeder
{
    public const string AdminRole = "Admin";
    public const string UserRole = "User";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<MongoDbContext>();
        var configuration = services.GetRequiredService<IConfiguration>();
        var passwordHasher = services.GetRequiredService<IPasswordHasher<ApplicationUser>>();

        await CreateIndexesAsync(db);

        foreach (var role in new[] { AdminRole, UserRole })
        {
            var exists = await db.Roles.Find(r => r.Name == role).AnyAsync();
            if (!exists)
            {
                await db.Roles.InsertOneAsync(new ApplicationRole { Name = role });
            }
        }

        var adminEmail = configuration["SeedAdmin:Email"] ?? "admin@bookstore.local";
        var admin = await db.Users.Find(u => u.Email == adminEmail).FirstOrDefaultAsync();
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                Email = adminEmail,
                FullName = configuration["SeedAdmin:FullName"] ?? "System Administrator",
                PhoneNumber = "9999999999",
                Address = "Bookstore Head Office",
                Roles = new List<string> { AdminRole }
            };

            admin.PasswordHash = passwordHasher.HashPassword(admin, configuration["SeedAdmin:Password"] ?? "Admin@12345");
            await db.Users.InsertOneAsync(admin);
        }
        else if (!admin.Roles.Contains(AdminRole))
        {
            var update = Builders<ApplicationUser>.Update.AddToSet(u => u.Roles, AdminRole);
            await db.Users.UpdateOneAsync(u => u.Id == admin.Id, update);
        }

        if (!await db.Categories.Find(FilterDefinition<Category>.Empty).AnyAsync())
        {
            await db.Categories.InsertManyAsync(new[]
            {
                new Category { Name = "Computer Science", Description = "Programming, cloud, and software engineering books." },
                new Category { Name = "Business", Description = "Management, startups, and leadership." },
                new Category { Name = "Fiction", Description = "Novels and literary classics." },
                new Category { Name = "Self Help", Description = "Personal growth and productivity." }
            });
        }

        if (!await db.Books.Find(FilterDefinition<Book>.Empty).AnyAsync())
        {
            var categories = await db.Categories.Find(FilterDefinition<Category>.Empty).ToListAsync();
            var categoryMap = categories.ToDictionary(c => c.Name, c => c.Id!);

            await db.Books.InsertManyAsync(new[]
            {
                new Book
                {
                    Title = "Cloud Native .NET",
                    Author = "Riya Thomas",
                    ISBN = "9789355510012",
                    CategoryId = categoryMap["Computer Science"],
                    Description = "A practical guide to building scalable .NET applications for modern cloud platforms.",
                    Price = 799,
                    StockQuantity = 15,
                    ImageUrl = "https://images.unsplash.com/photo-1515879218367-8466d910aaa4?auto=format&fit=crop&w=900&q=80"
                },
                new Book
                {
                    Title = "MongoDB for Cloud Applications",
                    Author = "Neel Shah",
                    ISBN = "9789355517714",
                    CategoryId = categoryMap["Computer Science"],
                    Description = "Document database design, indexing, and cloud deployment patterns using MongoDB Atlas.",
                    Price = 899,
                    StockQuantity = 10,
                    ImageUrl = "https://images.unsplash.com/photo-1532012197267-da84d127e765?auto=format&fit=crop&w=900&q=80"
                },
                new Book
                {
                    Title = "The Pragmatic Startup",
                    Author = "Meera Kapoor",
                    ISBN = "9788195123401",
                    CategoryId = categoryMap["Business"],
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
                    CategoryId = categoryMap["Fiction"],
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
                    CategoryId = categoryMap["Self Help"],
                    Description = "Simple systems for focus, planning, and sustainable high-quality work.",
                    Price = 349,
                    StockQuantity = 12,
                    ImageUrl = "https://images.unsplash.com/photo-1497633762265-9d179a990aa6?auto=format&fit=crop&w=900&q=80"
                }
            });
        }
    }

    private static async Task CreateIndexesAsync(MongoDbContext db)
    {
        await db.Users.Indexes.CreateOneAsync(new CreateIndexModel<ApplicationUser>(
            Builders<ApplicationUser>.IndexKeys.Ascending(u => u.Email),
            new CreateIndexOptions { Unique = true }));

        await db.Roles.Indexes.CreateOneAsync(new CreateIndexModel<ApplicationRole>(
            Builders<ApplicationRole>.IndexKeys.Ascending(r => r.Name),
            new CreateIndexOptions { Unique = true }));

        await db.Categories.Indexes.CreateOneAsync(new CreateIndexModel<Category>(
            Builders<Category>.IndexKeys.Ascending(c => c.Name),
            new CreateIndexOptions { Unique = true }));

        await db.Books.Indexes.CreateOneAsync(new CreateIndexModel<Book>(
            Builders<Book>.IndexKeys.Ascending(b => b.ISBN),
            new CreateIndexOptions { Unique = true }));

        await db.BookingOrders.Indexes.CreateOneAsync(new CreateIndexModel<BookingOrder>(
            Builders<BookingOrder>.IndexKeys.Ascending(o => o.UserId)));
    }
}
