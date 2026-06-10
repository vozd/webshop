using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace WebshopCleanArchitecture.CMS.Web.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public IReadOnlyList<ProductViewModel> Products { get; private set; } = [];
    public string? ErrorMessage { get; private set; }

    public IndexModel(
        ILogger<IndexModel> logger,
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        IHttpContextAccessor httpContextAccessor)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("WebshopApi");
            var productsUri = ResolveApiUri("products");
            if (productsUri is null)
            {
                ErrorMessage = "Cannot load products from API.";
                return;
            }

            var products = await client.GetFromJsonAsync<List<ProductViewModel>>(productsUri, cancellationToken);
            Products = products ?? [];
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load products from API.");
            ErrorMessage = "Cannot load products from API.";
        }
    }

    private Uri? ResolveApiUri(string relativePath)
    {
        var configuredApiBaseUrl = _configuration["ApiBaseUrl"];
        var request = _httpContextAccessor.HttpContext?.Request;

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

    public sealed record ProductViewModel(Guid Id, string Name, string Description, decimal Price, bool IsActive);
}
