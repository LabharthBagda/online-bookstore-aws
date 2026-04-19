using BookstoreAws.Data;
using BookstoreAws.ViewModels;
using MongoDB.Driver;

namespace BookstoreAws.Services;

public class DashboardService : IDashboardService
{
    private readonly MongoDbContext _db;

    public DashboardService(MongoDbContext db)
    {
        _db = db;
    }

    public async Task<AdminDashboardViewModel> GetAdminDashboardAsync(int lowStockThreshold)
    {
        var lowStock = await _db.Books.Find(b => b.StockQuantity <= lowStockThreshold)
            .SortBy(b => b.StockQuantity)
            .ToListAsync();

        var categories = await _db.Categories.Find(FilterDefinition<Models.Category>.Empty).ToListAsync();
        var categoryMap = categories.Where(c => c.Id is not null).ToDictionary(c => c.Id!, c => c);
        foreach (var book in lowStock)
        {
            if (categoryMap.TryGetValue(book.CategoryId, out var category))
            {
                book.Category = category;
            }
        }

        return new AdminDashboardViewModel
        {
            TotalBooks = (int)await _db.Books.CountDocumentsAsync(FilterDefinition<Models.Book>.Empty),
            TotalCategories = (int)await _db.Categories.CountDocumentsAsync(FilterDefinition<Models.Category>.Empty),
            TotalUsers = (int)await _db.Users.CountDocumentsAsync(FilterDefinition<Models.ApplicationUser>.Empty),
            TotalBookings = (int)await _db.BookingOrders.CountDocumentsAsync(FilterDefinition<Models.BookingOrder>.Empty),
            LowStockBooks = lowStock
        };
    }
}
