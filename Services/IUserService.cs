using BookstoreAws.Models;

namespace BookstoreAws.Services;

public interface IUserService
{
    Task<ApplicationUser?> FindByEmailAsync(string email);
    Task<ApplicationUser?> FindByIdAsync(string id);
    Task<(bool Success, string Message, ApplicationUser? User)> RegisterAsync(ApplicationUser user, string password);
    Task UpdateProfileAsync(string id, string fullName, string phoneNumber, string? address);
    Task<IReadOnlyList<ApplicationUser>> GetAllUsersAsync();
}
