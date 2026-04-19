using BookstoreAws.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace BookstoreAws.Data;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;

    public MongoDbContext(IOptions<MongoDbSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        _database = client.GetDatabase(settings.Value.DatabaseName);
    }

    public IMongoCollection<ApplicationUser> Users => _database.GetCollection<ApplicationUser>("users");
    public IMongoCollection<ApplicationRole> Roles => _database.GetCollection<ApplicationRole>("roles");
    public IMongoCollection<Category> Categories => _database.GetCollection<Category>("categories");
    public IMongoCollection<Book> Books => _database.GetCollection<Book>("books");
    public IMongoCollection<BookingOrder> BookingOrders => _database.GetCollection<BookingOrder>("bookingOrders");
    public IMongoCollection<ContactMessage> ContactMessages => _database.GetCollection<ContactMessage>("contactMessages");
    public IMongoCollection<AuditLog> AuditLogs => _database.GetCollection<AuditLog>("auditLogs");
}
