using BookstoreAws.Data;
using BookstoreAws.Models;
using BookstoreAws.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BookstoreAws.Services;

public class DashboardService : IDashboardService
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public DashboardService(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public async Task<AdminDashboardViewModel> GetAdminDashboardAsync(int lowStockThreshold)
    {
        return new AdminDashboardViewModel
        {
            TotalBooks = await _db.Books.CountAsync(),
            TotalCategories = await _db.Categories.CountAsync(),
            TotalUsers = await _userManager.Users.CountAsync(),
            TotalBookings = await _db.BookingOrders.CountAsync(),
            LowStockBooks = await _db.Books
                .Include(b => b.Category)
                .Where(b => b.StockQuantity <= lowStockThreshold)
                .OrderBy(b => b.StockQuantity)
                .ToListAsync()
        };
    }
}
