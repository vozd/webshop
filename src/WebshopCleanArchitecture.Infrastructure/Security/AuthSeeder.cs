using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using WebshopCleanArchitecture.Application.Common.Interfaces;
using WebshopCleanArchitecture.Domain.Entities;

namespace WebshopCleanArchitecture.Infrastructure.Security;

public sealed class AuthSeeder(
    IOptions<AuthOptions> options,
    IConfiguration configuration,
    ICmsUserRepository cmsUserRepository,
    IPasswordHasherService passwordHasherService)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        var configuredUsers = options.Value.SeedUsers;
        if (configuredUsers.Count == 0)
        {
            return;
        }

        foreach (var configuredUser in configuredUsers)
        {
            var username = configuredUser.Username.Trim();
            if (string.IsNullOrWhiteSpace(username))
            {
                continue;
            }

            var existing = await cmsUserRepository.GetByUsernameAsync(username, cancellationToken);
            if (existing is not null)
            {
                continue;
            }

            var passwordSecretKey = string.IsNullOrWhiteSpace(configuredUser.PasswordSecretKey)
                ? $"Auth:SeedPasswords:{username}"
                : configuredUser.PasswordSecretKey.Trim();

            var password = configuration[passwordSecretKey];
            if (string.IsNullOrWhiteSpace(password))
            {
                continue;
            }

            var user = new CmsUserAccount
            {
                Username = username,
                DisplayName = string.IsNullOrWhiteSpace(configuredUser.DisplayName) ? username : configuredUser.DisplayName.Trim(),
                RolesCsv = string.Join(',', configuredUser.Roles.Distinct(StringComparer.OrdinalIgnoreCase)),
                PasswordHash = passwordHasherService.HashPassword(password),
                IsActive = true
            };

            await cmsUserRepository.AddAsync(user, cancellationToken);
        }

        await cmsUserRepository.SaveChangesAsync(cancellationToken);
    }
}
