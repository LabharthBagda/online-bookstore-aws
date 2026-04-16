using System.ComponentModel.DataAnnotations;

namespace BookstoreAws.ViewModels;

public class ProfileViewModel
{
    [Required, StringLength(100)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required, Phone]
    [Display(Name = "Contact number")]
    public string PhoneNumber { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Address { get; set; }
}
