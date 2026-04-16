using BookstoreAws.Models;
using BookstoreAws.ViewModels;

namespace BookstoreAws.Services;

public interface IBookingService
{
    Task<(bool Success, string Message, BookingOrder? Order)> CreateOrderAsync(string userId, BookingCreateViewModel model);
    Task<IReadOnlyList<BookingOrder>> GetOrdersForUserAsync(string userId);
}
