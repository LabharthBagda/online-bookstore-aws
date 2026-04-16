using System.Security.Claims;
using BookstoreAws.Models;
using BookstoreAws.Services;
using BookstoreAws.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BookstoreAws.Controllers;

[Authorize]
public class UserDashboardController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IBookingService _bookingService;

    public UserDashboardController(UserManager<ApplicationUser> userManager, IBookingService bookingService)
    {
        _userManager = userManager;
        _bookingService = bookingService;
    }

    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = await _userManager.GetUserAsync(User);
        if (string.IsNullOrWhiteSpace(userId) || user is null)
        {
            return Challenge();
        }

        var orders = await _bookingService.GetOrdersForUserAsync(userId);
        return View(new UserDashboardViewModel
        {
            FullName = user.FullName,
            TotalOrders = orders.Count,
            RecentOrders = orders.Take(5).ToList()
        });
    }
}
