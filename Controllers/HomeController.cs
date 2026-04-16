using System.Diagnostics;
using BookstoreAws.Models;
using BookstoreAws.Services;
using BookstoreAws.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BookstoreAws.Controllers;

public class HomeController : Controller
{
    private readonly IBookService _bookService;

    public HomeController(IBookService bookService)
    {
        _bookService = bookService;
    }

    public async Task<IActionResult> Index()
    {
        var model = new BookSearchViewModel
        {
            Categories = await _bookService.GetCategoriesAsync(),
            Books = (await _bookService.SearchAsync(null, null)).Take(6).ToList()
        };

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
