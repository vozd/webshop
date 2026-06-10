using WebshopCleanArchitecture.Application.Auth.Dto;
using WebshopCleanArchitecture.Application.Common.Interfaces;

namespace WebshopCleanArchitecture.Application.Auth.Services;

public sealed class CmsAuthService(
    ICmsUserRepository cmsUserRepository,
    IPasswordHasherService passwordHasherService) : ICmsAuthService
{
    public async Task<AuthResultDto?> AuthenticateAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        var normalizedUsername = username.Trim();
        var user = await cmsUserRepository.GetByUsernameAsync(normalizedUsername, cancellationToken);
        if (user is null || !user.IsActive)
        {
            return null;
        }

        var valid = passwordHasherService.VerifyPassword(user.PasswordHash, password);
        if (!valid)
        {
            return null;
        }

        return new AuthResultDto(user.Username, user.DisplayName, user.GetRoles().ToList());
    }
}
