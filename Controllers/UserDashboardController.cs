using System.Security.Claims;
using BookstoreAws.Services;
using BookstoreAws.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookstoreAws.Controllers;

[Authorize]
public class UserDashboardController : Controller
{
    private readonly IUserService _userService;
    private readonly IBookingService _bookingService;

    public UserDashboardController(IUserService userService, IBookingService bookingService)
    {
        _userService = userService;
        _bookingService = bookingService;
    }

    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = string.IsNullOrWhiteSpace(userId) ? null : await _userService.FindByIdAsync(userId);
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
