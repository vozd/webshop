using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;

namespace WebshopCleanArchitecture.Front.Web.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly IHttpClientFactory _httpClientFactory;

    public IReadOnlyList<ProductViewModel> Products { get; private set; } = [];
    public string? ErrorMessage { get; private set; }

    public IndexModel(ILogger<IndexModel> logger, IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("WebshopApi");
            var products = await client.GetFromJsonAsync<List<ProductViewModel>>("products", cancellationToken);
            Products = products ?? [];
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load products from API.");
            ErrorMessage = "Products are currently unavailable.";
        }
    }

    public sealed record ProductViewModel(Guid Id, string Name, string Description, decimal Price, bool IsActive);
}
