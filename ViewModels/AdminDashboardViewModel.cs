using BookstoreAws.Models;

namespace BookstoreAws.ViewModels;

public class AdminDashboardViewModel
{
    public int TotalBooks { get; set; }
    public int TotalCategories { get; set; }
    public int TotalUsers { get; set; }
    public int TotalBookings { get; set; }
    public IReadOnlyList<Book> LowStockBooks { get; set; } = Array.Empty<Book>();
}
