using BookstoreAws.ViewModels;

namespace BookstoreAws.Services;

public interface IDashboardService
{
    Task<AdminDashboardViewModel> GetAdminDashboardAsync(int lowStockThreshold);
}
