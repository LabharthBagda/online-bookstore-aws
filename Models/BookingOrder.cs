using System.ComponentModel.DataAnnotations;

namespace BookstoreAws.Models;

public class BookingOrder
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser? User { get; set; }

    [Required]
    public int BookId { get; set; }

    public Book? Book { get; set; }

    [Range(1, 100)]
    public int Quantity { get; set; }

    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    public BookingStatus Status { get; set; } = BookingStatus.Pending;

    [Required, StringLength(300)]
    public string DeliveryAddress { get; set; } = string.Empty;

    [Required, Phone, StringLength(20)]
    public string ContactNumber { get; set; } = string.Empty;
}
