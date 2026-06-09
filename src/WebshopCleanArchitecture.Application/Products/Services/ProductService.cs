using WebshopCleanArchitecture.Application.Common.Interfaces;
using WebshopCleanArchitecture.Application.Products.Dto;

namespace WebshopCleanArchitecture.Application.Products.Services;

public sealed class ProductService(IProductRepository productRepository) : IProductService
{
    public async Task<IReadOnlyList<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var products = await productRepository.GetAllAsync(cancellationToken);
        return products
            .Select(p => new ProductDto(p.Id, p.Name, p.Description, p.Price, p.IsActive))
            .ToList();
    }

    public async Task<ProductDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await productRepository.GetByIdAsync(id, cancellationToken);
        return product is null
            ? null
            : new ProductDto(product.Id, product.Name, product.Description, product.Price, product.IsActive);
    }
}
