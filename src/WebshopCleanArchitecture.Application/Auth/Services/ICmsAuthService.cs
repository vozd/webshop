using WebshopCleanArchitecture.Application.Auth.Dto;

namespace WebshopCleanArchitecture.Application.Auth.Services;

public interface ICmsAuthService
{
    Task<AuthResultDto?> AuthenticateAsync(string username, string password, CancellationToken cancellationToken = default);
}
