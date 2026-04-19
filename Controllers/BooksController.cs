using BookstoreAws.Services;
using BookstoreAws.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BookstoreAws.Controllers;

public class BooksController : Controller
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    public async Task<IActionResult> Index(string? query, string? categoryId)
    {
        var model = new BookSearchViewModel
        {
            Query = query,
            CategoryId = categoryId,
            Categories = await _bookService.GetCategoriesAsync(),
            Books = await _bookService.SearchAsync(query, categoryId)
        };

        return View(model);
    }

    public async Task<IActionResult> Details(string id)
    {
        var book = await _bookService.GetByIdAsync(id);
        if (book is null)
        {
            return NotFound();
        }

        return View(book);
    }
}
