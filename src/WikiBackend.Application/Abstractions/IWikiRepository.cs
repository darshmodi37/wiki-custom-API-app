using WikiBackend.Domain.Entities;

namespace WikiBackend.Application.Abstractions;

public interface IWikiRepository
{
    Task<WikiEntry?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<WikiEntry?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WikiEntry>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WikiEntry>> SearchAsync(string query, CancellationToken cancellationToken = default);
    Task<int> CountAsync(CancellationToken cancellationToken = default);
    Task AddAsync(WikiEntry entry, CancellationToken cancellationToken = default);
    Task UpdateAsync(WikiEntry entry, CancellationToken cancellationToken = default);
    Task DeleteAsync(WikiEntry entry, CancellationToken cancellationToken = default);
}
