using Microsoft.EntityFrameworkCore;
using WebshopCleanArchitecture.Domain.Entities;

namespace WebshopCleanArchitecture.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<CmsUserAccount> CmsUsers => Set<CmsUserAccount>();
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CmsUserAccount>(entity =>
        {
            entity.HasKey(user => user.Id);
            entity.Property(user => user.Username).HasMaxLength(100).IsRequired();
            entity.HasIndex(user => user.Username).IsUnique();
            entity.Property(user => user.PasswordHash).HasMaxLength(500).IsRequired();
            entity.Property(user => user.DisplayName).HasMaxLength(150).IsRequired();
            entity.Property(user => user.RolesCsv).HasMaxLength(500).IsRequired();
            entity.Property(user => user.IsActive).IsRequired();
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Name).HasMaxLength(200).IsRequired();
            entity.Property(p => p.Description).HasMaxLength(1000);
            entity.Property(p => p.Price).HasPrecision(18, 2);
        });

        modelBuilder.Entity<Product>().HasData(
            new
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "Gaming Mouse",
                Description = "High precision mouse for daily use.",
                Price = 49.99m,
                IsActive = true
            },
            new
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Name = "Mechanical Keyboard",
                Description = "RGB keyboard with tactile switches.",
                Price = 129.00m,
                IsActive = true
            }
        );
    }
}
