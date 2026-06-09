namespace WebshopCleanArchitecture.Application.Products.Dto;

public sealed record ProductDto(Guid Id, string Name, string Description, decimal Price, bool IsActive);
