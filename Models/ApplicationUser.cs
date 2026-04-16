using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace BookstoreAws.Models;

public class ApplicationUser : IdentityUser
{
    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Address { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<BookingOrder> BookingOrders { get; set; } = new List<BookingOrder>();
}
