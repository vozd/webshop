using Microsoft.Extensions.DependencyInjection;
using WebshopCleanArchitecture.Application.Auth.Services;
using WebshopCleanArchitecture.Application.Products.Services;

namespace WebshopCleanArchitecture.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICmsAuthService, CmsAuthService>();
        services.AddScoped<IProductService, ProductService>();
        return services;
    }
}
