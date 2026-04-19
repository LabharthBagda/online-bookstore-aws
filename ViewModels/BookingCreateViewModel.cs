using System.ComponentModel.DataAnnotations;

namespace BookstoreAws.ViewModels;

public class BookingCreateViewModel
{
    public string BookId { get; set; } = string.Empty;

    public string? BookTitle { get; set; }
    public int AvailableStock { get; set; }

    [Range(1, 100)]
    public int Quantity { get; set; } = 1;

    [Required, StringLength(300)]
    [Display(Name = "Delivery address")]
    public string DeliveryAddress { get; set; } = string.Empty;

    [Required, Phone, StringLength(20)]
    [Display(Name = "Contact number")]
    public string ContactNumber { get; set; } = string.Empty;
}
