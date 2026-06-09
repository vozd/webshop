using WebshopCleanArchitecture.Domain.Entities;

namespace WebshopCleanArchitecture.Application.Common.Interfaces;

public interface ICmsUserRepository
{
    Task<CmsUserAccount?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task AddAsync(CmsUserAccount user, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
