using BookstoreAws.Data;
using BookstoreAws.Models;
using BookstoreAws.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MongoDB.Driver;

namespace BookstoreAws.Controllers;

[Authorize(Roles = DbSeeder.AdminRole)]
public class AdminController : Controller
{
    private readonly MongoDbContext _db;
    private readonly IUserService _userService;
    private readonly IDashboardService _dashboardService;
    private readonly IConfiguration _configuration;

    public AdminController(
        MongoDbContext db,
        IUserService userService,
        IDashboardService dashboardService,
        IConfiguration configuration)
    {
        _db = db;
        _userService = userService;
        _dashboardService = dashboardService;
        _configuration = configuration;
    }

    public async Task<IActionResult> Dashboard()
    {
        var threshold = _configuration.GetValue("LowStockThreshold", 5);
        return View(await _dashboardService.GetAdminDashboardAsync(threshold));
    }

    public Task<IActionResult> Reports()
    {
        return Dashboard();
    }

    public async Task<IActionResult> Books()
    {
        var books = await _db.Books.Find(FilterDefinition<Book>.Empty).SortBy(b => b.Title).ToListAsync();
        await PopulateBookCategoriesAsync(books);
        return View(books);
    }

    [HttpGet]
    public async Task<IActionResult> CreateBook()
    {
        await PopulateCategoriesAsync();
        return View(new Book());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateBook(Book book)
    {
        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync(book.CategoryId);
            return View(book);
        }

        book.CreatedAt = DateTime.UtcNow;
        await _db.Books.InsertOneAsync(book);
        await LogAsync("Create Book", $"Created {book.Title}");
        TempData["Success"] = "Book added successfully.";

        return RedirectToAction(nameof(Books));
    }

    [HttpGet]
    public async Task<IActionResult> EditBook(string id)
    {
        var book = await _db.Books.Find(b => b.Id == id).FirstOrDefaultAsync();
        if (book is null)
        {
            return NotFound();
        }

        await PopulateCategoriesAsync(book.CategoryId);
        return View(book);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditBook(string id, Book model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync(model.CategoryId);
            return View(model);
        }

        var update = Builders<Book>.Update
            .Set(b => b.Title, model.Title)
            .Set(b => b.Author, model.Author)
            .Set(b => b.ISBN, model.ISBN)
            .Set(b => b.CategoryId, model.CategoryId)
            .Set(b => b.Description, model.Description)
            .Set(b => b.Price, model.Price)
            .Set(b => b.StockQuantity, model.StockQuantity)
            .Set(b => b.ImageUrl, model.ImageUrl)
            .Set(b => b.UpdatedAt, DateTime.UtcNow);

        var result = await _db.Books.UpdateOneAsync(b => b.Id == id, update);
        if (result.MatchedCount == 0)
        {
            return NotFound();
        }

        await LogAsync("Edit Book", $"Updated {model.Title}");
        TempData["Success"] = "Book updated successfully.";

        return RedirectToAction(nameof(Books));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteBook(string id)
    {
        var book = await _db.Books.Find(b => b.Id == id).FirstOrDefaultAsync();
        if (book is null)
        {
            return NotFound();
        }

        var hasOrders = await _db.BookingOrders.Find(o => o.BookId == id).AnyAsync();
        if (hasOrders)
        {
            TempData["Error"] = "This book has orders and cannot be deleted. Set stock to zero instead.";
            return RedirectToAction(nameof(Books));
        }

        await _db.Books.DeleteOneAsync(b => b.Id == id);
        await LogAsync("Delete Book", $"Deleted {book.Title}");
        TempData["Success"] = "Book deleted successfully.";

        return RedirectToAction(nameof(Books));
    }

    public async Task<IActionResult> Categories()
    {
        var categories = await _db.Categories.Find(FilterDefinition<Category>.Empty).SortBy(c => c.Name).ToListAsync();
        return View(categories);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory(Category category)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please provide a valid category name.";
            return RedirectToAction(nameof(Categories));
        }

        await _db.Categories.InsertOneAsync(category);
        await LogAsync("Create Category", $"Created {category.Name}");
        TempData["Success"] = "Category added successfully.";

        return RedirectToAction(nameof(Categories));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditCategory(Category category)
    {
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(category.Id))
        {
            TempData["Error"] = "Please provide a valid category name.";
            return RedirectToAction(nameof(Categories));
        }

        var update = Builders<Category>.Update
            .Set(c => c.Name, category.Name)
            .Set(c => c.Description, category.Description);

        var result = await _db.Categories.UpdateOneAsync(c => c.Id == category.Id, update);
        if (result.MatchedCount == 0)
        {
            return NotFound();
        }

        await LogAsync("Edit Category", $"Updated {category.Name}");
        TempData["Success"] = "Category updated successfully.";

        return RedirectToAction(nameof(Categories));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(string id)
    {
        var category = await _db.Categories.Find(c => c.Id == id).FirstOrDefaultAsync();
        if (category is null)
        {
            return NotFound();
        }

        if (await _db.Books.Find(b => b.CategoryId == id).AnyAsync())
        {
            TempData["Error"] = "This category contains books and cannot be deleted.";
            return RedirectToAction(nameof(Categories));
        }

        await _db.Categories.DeleteOneAsync(c => c.Id == id);
        await LogAsync("Delete Category", $"Deleted {category.Name}");
        TempData["Success"] = "Category deleted successfully.";

        return RedirectToAction(nameof(Categories));
    }

    public async Task<IActionResult> Users()
    {
        return View(await _userService.GetAllUsersAsync());
    }

    public async Task<IActionResult> Orders()
    {
        var orders = await _db.BookingOrders.Find(FilterDefinition<BookingOrder>.Empty)
            .SortByDescending(o => o.OrderDate)
            .ToListAsync();

        await PopulateOrdersAsync(orders);
        return View(orders);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateOrderStatus(string id, BookingStatus status)
    {
        var result = await _db.BookingOrders.UpdateOneAsync(
            o => o.Id == id,
            Builders<BookingOrder>.Update.Set(o => o.Status, status));

        if (result.MatchedCount == 0)
        {
            return NotFound();
        }

        await LogAsync("Update Order", $"Order #{id} changed to {status}");
        TempData["Success"] = "Order status updated.";

        return RedirectToAction(nameof(Orders));
    }

    private async Task PopulateCategoriesAsync(string? selectedId = null)
    {
        var categories = await _db.Categories.Find(FilterDefinition<Category>.Empty).SortBy(c => c.Name).ToListAsync();
        ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedId);
    }

    private async Task PopulateBookCategoriesAsync(IEnumerable<Book> books)
    {
        var categories = await _db.Categories.Find(FilterDefinition<Category>.Empty).ToListAsync();
        var categoryMap = categories.Where(c => c.Id is not null).ToDictionary(c => c.Id!, c => c);
        foreach (var book in books)
        {
            if (categoryMap.TryGetValue(book.CategoryId, out var category))
            {
                book.Category = category;
            }
        }
    }

    private async Task PopulateOrdersAsync(IEnumerable<BookingOrder> orders)
    {
        var orderList = orders.ToList();
        var users = await _db.Users.Find(u => orderList.Select(o => o.UserId).Contains(u.Id!)).ToListAsync();
        var books = await _db.Books.Find(b => orderList.Select(o => o.BookId).Contains(b.Id!)).ToListAsync();
        var userMap = users.ToDictionary(u => u.Id!, u => u);
        var bookMap = books.ToDictionary(b => b.Id!, b => b);

        foreach (var order in orderList)
        {
            if (userMap.TryGetValue(order.UserId, out var user))
            {
                order.User = user;
            }

            if (bookMap.TryGetValue(order.BookId, out var book))
            {
                order.Book = book;
            }
        }
    }

    private async Task LogAsync(string action, string details)
    {
        await _db.AuditLogs.InsertOneAsync(new AuditLog
        {
            Action = action,
            Details = details,
            PerformedBy = User.Identity?.Name
        });
    }
}
