using Microsoft.EntityFrameworkCore;
using WikiBackend.Application.Abstractions;
using WikiBackend.Domain.Entities;
using WikiBackend.Infrastructure.Data;

namespace WikiBackend.Infrastructure.Repositories;

public sealed class WikiRepository(WikiDbContext dbContext) : IWikiRepository
{
    public Task<WikiEntry?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        dbContext.WikiEntries.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public Task<WikiEntry?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default) =>
        dbContext.WikiEntries.FirstOrDefaultAsync(e => e.Slug == slug, cancellationToken);

    public async Task<IReadOnlyList<WikiEntry>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken = default) =>
        await dbContext.WikiEntries
            .Where(e => !e.IsArchived)
            .OrderByDescending(e => e.UpdatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<WikiEntry>> SearchAsync(string query, CancellationToken cancellationToken = default) =>
        await dbContext.WikiEntries
            .Where(e => !e.IsArchived && (e.Title.Contains(query) || e.Content.Contains(query)))
            .OrderByDescending(e => e.UpdatedAt)
            .ToListAsync(cancellationToken);

    public Task<int> CountAsync(CancellationToken cancellationToken = default) =>
        dbContext.WikiEntries.CountAsync(e => !e.IsArchived, cancellationToken);

    public async Task AddAsync(WikiEntry entry, CancellationToken cancellationToken = default) =>
        await dbContext.WikiEntries.AddAsync(entry, cancellationToken);

    public Task UpdateAsync(WikiEntry entry, CancellationToken cancellationToken = default)
    {
        dbContext.WikiEntries.Update(entry);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(WikiEntry entry, CancellationToken cancellationToken = default)
    {
        dbContext.WikiEntries.Remove(entry);
        return Task.CompletedTask;
    }
}
