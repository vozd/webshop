using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WebshopCleanArchitecture.Application.Common.Interfaces;
using WebshopCleanArchitecture.Infrastructure.Persistence;
using WebshopCleanArchitecture.Infrastructure.Repositories;
using WebshopCleanArchitecture.Infrastructure.Security;

namespace WebshopCleanArchitecture.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var useInMemory = configuration.GetValue("Database:UseInMemory", true);

        services.AddDbContext<AppDbContext>(options =>
        {
            if (useInMemory)
            {
                options.UseInMemoryDatabase("WebshopDb");
                return;
            }

            var connectionString = configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");
            }

            options.UseSqlServer(connectionString, sql =>
                sql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName));
        });

        services.Configure<AuthOptions>(configuration.GetSection("Auth"));
        services.AddScoped<IPasswordHasherService, PasswordHasherService>();
        services.AddScoped<ICmsUserRepository, CmsUserRepository>();
        services.AddScoped<AuthSeeder>();
        services.AddScoped<IProductRepository, ProductRepository>();
        return services;
    }

    public static async Task InitialiseDatabaseAsync(this IServiceProvider serviceProvider)
    {
        await using var scope = serviceProvider.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (dbContext.Database.IsRelational())
        {
            await dbContext.Database.MigrateAsync();
        }
        else
        {
            await dbContext.Database.EnsureCreatedAsync();
        }

        var authSeeder = scope.ServiceProvider.GetRequiredService<AuthSeeder>();
        await authSeeder.SeedAsync();
    }
}
