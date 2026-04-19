using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BookstoreAws.Models;

public class BookingOrder
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [BsonIgnore]
    public ApplicationUser? User { get; set; }

    [Required]
    [BsonRepresentation(BsonType.ObjectId)]
    public string BookId { get; set; } = string.Empty;

    [BsonIgnore]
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
