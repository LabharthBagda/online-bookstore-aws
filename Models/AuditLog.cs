using System.ComponentModel.DataAnnotations;

namespace BookstoreAws.Models;

public class AuditLog
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Action { get; set; } = string.Empty;

    [StringLength(150)]
    public string? PerformedBy { get; set; }

    [StringLength(1000)]
    public string? Details { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
