using Microsoft.EntityFrameworkCore;
using WikiBackend.Application.Abstractions;
using WikiBackend.Domain.Entities;
using WikiBackend.Infrastructure.Data;

namespace WikiBackend.Infrastructure.Repositories;

public sealed class PageRepository(WikiDbContext dbContext) : IPageRepository
{
    public Task<Page?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        dbContext.Pages
            .Include(p => p.Shares)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public Task<Page?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default) =>
        dbContext.Pages
            .Include(p => p.Shares)
            .FirstOrDefaultAsync(p => p.Slug == slug, cancellationToken);

    public async Task AddAsync(Page page, CancellationToken cancellationToken = default) =>
        await dbContext.Pages.AddAsync(page, cancellationToken);
}
