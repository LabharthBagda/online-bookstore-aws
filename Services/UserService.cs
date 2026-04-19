using BookstoreAws.Data;
using BookstoreAws.Models;
using Microsoft.AspNetCore.Identity;
using MongoDB.Driver;

namespace BookstoreAws.Services;

public class UserService : IUserService
{
    private readonly MongoDbContext _db;
    private readonly IPasswordHasher<ApplicationUser> _passwordHasher;

    public UserService(MongoDbContext db, IPasswordHasher<ApplicationUser> passwordHasher)
    {
        _db = db;
        _passwordHasher = passwordHasher;
    }

    public Task<ApplicationUser?> FindByEmailAsync(string email)
    {
        return _db.Users.Find(u => u.Email == email.Trim().ToLowerInvariant()).FirstOrDefaultAsync()!;
    }

    public Task<ApplicationUser?> FindByIdAsync(string id)
    {
        return _db.Users.Find(u => u.Id == id).FirstOrDefaultAsync()!;
    }

    public async Task<(bool Success, string Message, ApplicationUser? User)> RegisterAsync(ApplicationUser user, string password)
    {
        user.Email = user.Email.Trim().ToLowerInvariant();
        user.Roles = new List<string> { DbSeeder.UserRole };
        user.PasswordHash = _passwordHasher.HashPassword(user, password);

        try
        {
            await _db.Users.InsertOneAsync(user);
            return (true, "Registration successful.", user);
        }
        catch (MongoWriteException ex) when (ex.WriteError.Category == ServerErrorCategory.DuplicateKey)
        {
            return (false, "An account with this email already exists.", null);
        }
    }

    public async Task UpdateProfileAsync(string id, string fullName, string phoneNumber, string? address)
    {
        var update = Builders<ApplicationUser>.Update
            .Set(u => u.FullName, fullName)
            .Set(u => u.PhoneNumber, phoneNumber)
            .Set(u => u.Address, address);

        await _db.Users.UpdateOneAsync(u => u.Id == id, update);
    }

    public async Task<IReadOnlyList<ApplicationUser>> GetAllUsersAsync()
    {
        return await _db.Users.Find(FilterDefinition<ApplicationUser>.Empty)
            .SortBy(u => u.FullName)
            .ToListAsync();
    }
}
