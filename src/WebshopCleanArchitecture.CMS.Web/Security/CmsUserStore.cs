using System.Net.Http.Json;

namespace WebshopCleanArchitecture.CMS.Web.Security;

public sealed class CmsUserStore(IHttpClientFactory httpClientFactory) : ICmsUserStore
{
    public async Task<CmsUser?> ValidateCredentialsAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        var client = httpClientFactory.CreateClient("WebshopApi");

        using var response = await client.PostAsJsonAsync(
            "auth/login",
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

    private sealed record LoginRequest(string Username, string Password);

    private sealed record LoginResult(string Username, string DisplayName, List<string> Roles);
}
