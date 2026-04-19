using BookstoreAws.Models;
using Microsoft.AspNetCore.Identity;

namespace BookstoreAws.Services;

public class AuthService : IAuthService
{
    private readonly IUserService _users;
    private readonly IPasswordHasher<ApplicationUser> _passwordHasher;

    public AuthService(IUserService users, IPasswordHasher<ApplicationUser> passwordHasher)
    {
        _users = users;
        _passwordHasher = passwordHasher;
    }

    public async Task<ApplicationUser?> ValidateCredentialsAsync(string email, string password)
    {
        var user = await _users.FindByEmailAsync(email);
        if (user is null)
        {
            return null;
        }

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
        return result == PasswordVerificationResult.Failed ? null : user;
    }
}
