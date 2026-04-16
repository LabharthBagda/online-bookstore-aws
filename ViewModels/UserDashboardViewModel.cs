using BookstoreAws.Models;

namespace BookstoreAws.ViewModels;

public class UserDashboardViewModel
{
    public string FullName { get; set; } = string.Empty;
    public int TotalOrders { get; set; }
    public IReadOnlyList<BookingOrder> RecentOrders { get; set; } = Array.Empty<BookingOrder>();
}
