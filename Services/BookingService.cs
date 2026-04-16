using BookstoreAws.Data;
using BookstoreAws.Models;
using BookstoreAws.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace BookstoreAws.Services;

public class BookingService : IBookingService
{
    private readonly ApplicationDbContext _db;
    private readonly ILogger<BookingService> _logger;

    public BookingService(ApplicationDbContext db, ILogger<BookingService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<(bool Success, string Message, BookingOrder? Order)> CreateOrderAsync(string userId, BookingCreateViewModel model)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        var book = await _db.Books.FirstOrDefaultAsync(b => b.Id == model.BookId);
        if (book is null)
        {
            return (false, "The selected book was not found.", null);
        }

        if (model.Quantity <= 0)
        {
            return (false, "Quantity must be at least one.", null);
        }

        if (book.StockQuantity < model.Quantity)
        {
            return (false, $"Only {book.StockQuantity} copies are available.", null);
        }

        book.StockQuantity -= model.Quantity;
        book.UpdatedAt = DateTime.UtcNow;

        var order = new BookingOrder
        {
            UserId = userId,
            BookId = book.Id,
            Quantity = model.Quantity,
            DeliveryAddress = model.DeliveryAddress,
            ContactNumber = model.ContactNumber,
            Status = BookingStatus.Confirmed,
            OrderDate = DateTime.UtcNow
        };

        _db.BookingOrders.Add(order);

        try
        {
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
            return (true, "Your order has been confirmed.", order);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to create order for book {BookId}.", model.BookId);
            await transaction.RollbackAsync();
            return (false, "We could not place the order. Please try again.", null);
        }
    }

    public async Task<IReadOnlyList<BookingOrder>> GetOrdersForUserAsync(string userId)
    {
        return await _db.BookingOrders
            .Include(o => o.Book)
            .ThenInclude(b => b!.Category)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
    }
}
