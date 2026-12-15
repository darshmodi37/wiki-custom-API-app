using Microsoft.EntityFrameworkCore;
using WikiBackend.Application.Abstractions;
using WikiBackend.Domain.Entities;
using WikiBackend.Infrastructure.Data;

namespace WikiBackend.Infrastructure.Repositories;

public sealed class PageShareRepository(WikiDbContext dbContext) : IPageShareRepository
{
    public async Task<IReadOnlyList<PageShare>> GetByPageIdAsync(
        Guid pageId, CancellationToken cancellationToken = default) =>
        await dbContext.PageShares
            .Include(s => s.User)
            .Where(s => s.PageId == pageId)
            .ToListAsync(cancellationToken);

    public Task<PageShare?> GetByPageAndUserAsync(
        Guid pageId, Guid userId, CancellationToken cancellationToken = default) =>
        dbContext.PageShares
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.PageId == pageId && s.UserId == userId, cancellationToken);

    public async Task UpsertAsync(PageShare share, CancellationToken cancellationToken = default)
    {
        var exists = await dbContext.PageShares
            .AnyAsync(s => s.PageId == share.PageId && s.UserId == share.UserId, cancellationToken);

        if (exists)
            dbContext.PageShares.Update(share);
        else
            await dbContext.PageShares.AddAsync(share, cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid pageId, Guid userId, CancellationToken cancellationToken = default)
    {
        var share = await dbContext.PageShares
            .FirstOrDefaultAsync(s => s.PageId == pageId && s.UserId == userId, cancellationToken);

        if (share is null) return false;

        dbContext.PageShares.Remove(share);
        return true;
    }
}
