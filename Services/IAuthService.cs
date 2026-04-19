using BookstoreAws.Models;

namespace BookstoreAws.Services;

public interface IAuthService
{
    Task<ApplicationUser?> ValidateCredentialsAsync(string email, string password);
}
