using System.Security.Claims;
using BookstoreAws.Services;
using BookstoreAws.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookstoreAws.Controllers;

[Authorize]
public class BookingsController : Controller
{
    private readonly IBookService _bookService;
    private readonly IBookingService _bookingService;

    public BookingsController(IBookService bookService, IBookingService bookingService)
    {
        _bookService = bookService;
        _bookingService = bookingService;
    }

    [HttpGet]
    public async Task<IActionResult> Create(string bookId)
    {
        var book = await _bookService.GetByIdAsync(bookId);
        if (book is null)
        {
            return NotFound();
        }

        return View(new BookingCreateViewModel
        {
            BookId = book.Id!,
            BookTitle = book.Title,
            AvailableStock = book.StockQuantity
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookingCreateViewModel model)
    {
        var book = await _bookService.GetByIdAsync(model.BookId);
        if (book is null)
        {
            return NotFound();
        }

        model.BookTitle = book.Title;
        model.AvailableStock = book.StockQuantity;

        if (model.Quantity > book.StockQuantity)
        {
            ModelState.AddModelError(nameof(model.Quantity), $"Only {book.StockQuantity} copies are available.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        var result = await _bookingService.CreateOrderAsync(userId, model);
        if (!result.Success || result.Order is null)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            model.AvailableStock = book.StockQuantity;
            return View(model);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Confirmation), new { id = result.Order.Id });
    }

    public async Task<IActionResult> Confirmation(string id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var orders = await _bookingService.GetOrdersForUserAsync(userId!);
        var order = orders.FirstOrDefault(o => o.Id == id);
        if (order is null)
        {
            return NotFound();
        }

        return View(order);
    }

    public async Task<IActionResult> History()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        return View(await _bookingService.GetOrdersForUserAsync(userId));
    }
}
