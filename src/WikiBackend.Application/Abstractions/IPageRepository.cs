using WikiBackend.Domain.Entities;

namespace WikiBackend.Application.Abstractions;

public interface IPageRepository
{
    Task<Page?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Page?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task AddAsync(Page page, CancellationToken cancellationToken = default);
}
