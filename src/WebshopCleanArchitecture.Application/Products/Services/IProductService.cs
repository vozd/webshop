using WebshopCleanArchitecture.Application.Products.Dto;

namespace WebshopCleanArchitecture.Application.Products.Services;

public interface IProductService
{
    Task<IReadOnlyList<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ProductDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
