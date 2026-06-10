using Microsoft.AspNetCore.Identity;
using WebshopCleanArchitecture.Application.Common.Interfaces;

namespace WebshopCleanArchitecture.Infrastructure.Security;

public sealed class PasswordHasherService : IPasswordHasherService
{
    private readonly PasswordHasher<object> _passwordHasher = new();

    public string HashPassword(string password)
    {
        return _passwordHasher.HashPassword(new object(), password);
    }

    public bool VerifyPassword(string passwordHash, string password)
    {
        var verificationResult = _passwordHasher.VerifyHashedPassword(new object(), passwordHash, password);
        return verificationResult != PasswordVerificationResult.Failed;
    }
}
