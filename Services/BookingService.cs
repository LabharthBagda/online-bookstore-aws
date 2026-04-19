using BookstoreAws.Data;
using BookstoreAws.Models;
using BookstoreAws.ViewModels;
using MongoDB.Driver;

namespace BookstoreAws.Services;

public class BookingService : IBookingService
{
    private readonly MongoDbContext _db;
    private readonly ILogger<BookingService> _logger;

    public BookingService(MongoDbContext db, ILogger<BookingService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<(bool Success, string Message, BookingOrder? Order)> CreateOrderAsync(string userId, BookingCreateViewModel model)
    {
        var book = await _db.Books.Find(b => b.Id == model.BookId).FirstOrDefaultAsync();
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

        var stockFilter = Builders<Book>.Filter.And(
            Builders<Book>.Filter.Eq(b => b.Id, model.BookId),
            Builders<Book>.Filter.Gte(b => b.StockQuantity, model.Quantity));

        var stockUpdate = Builders<Book>.Update
            .Inc(b => b.StockQuantity, -model.Quantity)
            .Set(b => b.UpdatedAt, DateTime.UtcNow);

        var updated = await _db.Books.UpdateOneAsync(stockFilter, stockUpdate);
        if (updated.ModifiedCount == 0)
        {
            return (false, "Stock changed before your order could be placed. Please try again.", null);
        }

        var order = new BookingOrder
        {
            UserId = userId,
            BookId = book.Id!,
            Quantity = model.Quantity,
            DeliveryAddress = model.DeliveryAddress,
            ContactNumber = model.ContactNumber,
            Status = BookingStatus.Confirmed,
            OrderDate = DateTime.UtcNow
        };

        try
        {
            await _db.BookingOrders.InsertOneAsync(order);
            return (true, "Your order has been confirmed.", order);
        }
        catch (MongoException ex)
        {
            _logger.LogError(ex, "Failed to create order for book {BookId}.", model.BookId);
            await _db.Books.UpdateOneAsync(b => b.Id == model.BookId, Builders<Book>.Update.Inc(b => b.StockQuantity, model.Quantity));
            return (false, "We could not place the order. Please try again.", null);
        }
    }

    public async Task<IReadOnlyList<BookingOrder>> GetOrdersForUserAsync(string userId)
    {
        var orders = await _db.BookingOrders.Find(o => o.UserId == userId)
            .SortByDescending(o => o.OrderDate)
            .ToListAsync();

        await PopulateOrdersAsync(orders);
        return orders;
    }

    private async Task PopulateOrdersAsync(IEnumerable<BookingOrder> orders)
    {
        var orderList = orders.ToList();
        var bookIds = orderList.Select(o => o.BookId).Distinct().ToList();
        var books = await _db.Books.Find(b => bookIds.Contains(b.Id!)).ToListAsync();
        var categoryIds = books.Select(b => b.CategoryId).Distinct().ToList();
        var categories = await _db.Categories.Find(c => categoryIds.Contains(c.Id!)).ToListAsync();
        var bookMap = books.ToDictionary(b => b.Id!, b => b);
        var categoryMap = categories.ToDictionary(c => c.Id!, c => c);

        foreach (var book in books)
        {
            if (categoryMap.TryGetValue(book.CategoryId, out var category))
            {
                book.Category = category;
            }
        }

        foreach (var order in orderList)
        {
            if (bookMap.TryGetValue(order.BookId, out var book))
            {
                order.Book = book;
            }
        }
    }
}
