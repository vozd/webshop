using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace WebshopCleanArchitecture.CMS.Web.Security;

public sealed class CmsUserStore(
    IHttpClientFactory httpClientFactory,
    IConfiguration configuration,
    IHttpContextAccessor httpContextAccessor) : ICmsUserStore
{
    public async Task<CmsUser?> ValidateCredentialsAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        var client = httpClientFactory.CreateClient("WebshopApi");
        var loginUri = ResolveApiUri("auth/login");
        if (loginUri is null)
        {
            return null;
        }

        using var response = await client.PostAsJsonAsync(
            loginUri,
            new LoginRequest(username, password),
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var result = await response.Content.ReadFromJsonAsync<LoginResult>(cancellationToken: cancellationToken);
        if (result is null)
        {
            return null;
        }

        return new CmsUser
        {
            Username = result.Username,
            DisplayName = result.DisplayName,
            Roles = result.Roles ?? []
        };
    }

    private Uri? ResolveApiUri(string relativePath)
    {
        var configuredApiBaseUrl = configuration["ApiBaseUrl"];
        var request = httpContextAccessor.HttpContext?.Request;

        if (TryBuildAbsoluteUri(configuredApiBaseUrl, out var configuredBaseUri) &&
            ShouldUseConfiguredBaseUri(configuredBaseUri, request))
        {
            return new Uri(configuredBaseUri, relativePath);
        }

        if (request is null || !request.Host.HasValue)
        {
            return null;
        }

        var fallbackBaseUri = new Uri($"{request.Scheme}://{request.Host}/api/");
        return new Uri(fallbackBaseUri, relativePath);
    }

    private static bool TryBuildAbsoluteUri(string? value, out Uri uri)
    {
        return Uri.TryCreate(value, UriKind.Absolute, out uri!);
    }

    private static bool ShouldUseConfiguredBaseUri(Uri configuredBaseUri, HttpRequest? request)
    {
        if (string.Equals(configuredBaseUri.Host, "example.com", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (!configuredBaseUri.IsLoopback)
        {
            return true;
        }

        if (request is null || !request.Host.HasValue)
        {
            return true;
        }

        return string.Equals(request.Host.Host, "localhost", StringComparison.OrdinalIgnoreCase) ||
               string.Equals(request.Host.Host, "127.0.0.1", StringComparison.OrdinalIgnoreCase);
    }

    private sealed record LoginRequest(string Username, string Password);

    private sealed record LoginResult(string Username, string DisplayName, List<string> Roles);
}
