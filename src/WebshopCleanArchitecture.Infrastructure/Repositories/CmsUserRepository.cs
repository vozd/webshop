using Microsoft.EntityFrameworkCore;
using WebshopCleanArchitecture.Application.Common.Interfaces;
using WebshopCleanArchitecture.Domain.Entities;
using WebshopCleanArchitecture.Infrastructure.Persistence;

namespace WebshopCleanArchitecture.Infrastructure.Repositories;

public sealed class CmsUserRepository(AppDbContext dbContext) : ICmsUserRepository
{
    public async Task<CmsUserAccount?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        return await dbContext.CmsUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(user => user.Username == username, cancellationToken);
    }

    public async Task AddAsync(CmsUserAccount user, CancellationToken cancellationToken = default)
    {
        await dbContext.CmsUsers.AddAsync(user, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
