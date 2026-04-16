using BookstoreAws.Data;
using BookstoreAws.Models;
using BookstoreAws.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BookstoreAws.Controllers;

[Authorize(Roles = DbSeeder.AdminRole)]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IDashboardService _dashboardService;
    private readonly IConfiguration _configuration;

    public AdminController(
        ApplicationDbContext db,
        UserManager<ApplicationUser> userManager,
        IDashboardService dashboardService,
        IConfiguration configuration)
    {
        _db = db;
        _userManager = userManager;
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
        var books = await _db.Books.Include(b => b.Category).OrderBy(b => b.Title).ToListAsync();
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
        _db.Books.Add(book);
        await _db.SaveChangesAsync();
        await LogAsync("Create Book", $"Created {book.Title}");
        TempData["Success"] = "Book added successfully.";

        return RedirectToAction(nameof(Books));
    }

    [HttpGet]
    public async Task<IActionResult> EditBook(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book is null)
        {
            return NotFound();
        }

        await PopulateCategoriesAsync(book.CategoryId);
        return View(book);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditBook(int id, Book model)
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

        var book = await _db.Books.FindAsync(id);
        if (book is null)
        {
            return NotFound();
        }

        book.Title = model.Title;
        book.Author = model.Author;
        book.ISBN = model.ISBN;
        book.CategoryId = model.CategoryId;
        book.Description = model.Description;
        book.Price = model.Price;
        book.StockQuantity = model.StockQuantity;
        book.ImageUrl = model.ImageUrl;
        book.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        await LogAsync("Edit Book", $"Updated {book.Title}");
        TempData["Success"] = "Book updated successfully.";

        return RedirectToAction(nameof(Books));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteBook(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book is null)
        {
            return NotFound();
        }

        var hasOrders = await _db.BookingOrders.AnyAsync(o => o.BookId == id);
        if (hasOrders)
        {
            TempData["Error"] = "This book has orders and cannot be deleted. Set stock to zero instead.";
            return RedirectToAction(nameof(Books));
        }

        _db.Books.Remove(book);
        await _db.SaveChangesAsync();
        await LogAsync("Delete Book", $"Deleted {book.Title}");
        TempData["Success"] = "Book deleted successfully.";

        return RedirectToAction(nameof(Books));
    }

    public async Task<IActionResult> Categories()
    {
        return View(await _db.Categories.OrderBy(c => c.Name).ToListAsync());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory(Category category)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please provide a valid category name.";
            return RedirectToAction(nameof(Categories));
        }

        _db.Categories.Add(category);
        await _db.SaveChangesAsync();
        await LogAsync("Create Category", $"Created {category.Name}");
        TempData["Success"] = "Category added successfully.";

        return RedirectToAction(nameof(Categories));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditCategory(Category category)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please provide a valid category name.";
            return RedirectToAction(nameof(Categories));
        }

        var existing = await _db.Categories.FindAsync(category.Id);
        if (existing is null)
        {
            return NotFound();
        }

        existing.Name = category.Name;
        existing.Description = category.Description;
        await _db.SaveChangesAsync();
        await LogAsync("Edit Category", $"Updated {category.Name}");
        TempData["Success"] = "Category updated successfully.";

        return RedirectToAction(nameof(Categories));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category is null)
        {
            return NotFound();
        }

        if (await _db.Books.AnyAsync(b => b.CategoryId == id))
        {
            TempData["Error"] = "This category contains books and cannot be deleted.";
            return RedirectToAction(nameof(Categories));
        }

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();
        await LogAsync("Delete Category", $"Deleted {category.Name}");
        TempData["Success"] = "Category deleted successfully.";

        return RedirectToAction(nameof(Categories));
    }

    public async Task<IActionResult> Users()
    {
        return View(await _userManager.Users.OrderBy(u => u.FullName).ToListAsync());
    }

    public async Task<IActionResult> Orders()
    {
        var orders = await _db.BookingOrders
            .Include(o => o.User)
            .Include(o => o.Book)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

        return View(orders);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateOrderStatus(int id, BookingStatus status)
    {
        var order = await _db.BookingOrders.Include(o => o.Book).FirstOrDefaultAsync(o => o.Id == id);
        if (order is null)
        {
            return NotFound();
        }

        order.Status = status;
        await _db.SaveChangesAsync();
        await LogAsync("Update Order", $"Order #{id} changed to {status}");
        TempData["Success"] = "Order status updated.";

        return RedirectToAction(nameof(Orders));
    }

    private async Task PopulateCategoriesAsync(int? selectedId = null)
    {
        var categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
        ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedId);
    }

    private async Task LogAsync(string action, string details)
    {
        _db.AuditLogs.Add(new AuditLog
        {
            Action = action,
            Details = details,
            PerformedBy = User.Identity?.Name
        });

        await _db.SaveChangesAsync();
    }
}
