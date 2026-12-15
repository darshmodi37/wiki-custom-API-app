using WikiBackend.Domain.Entities;
using WikiBackend.Domain.Enums;

namespace WikiBackend.Application.Abstractions;

public interface IPageShareRepository
{
    Task<IReadOnlyList<PageShare>> GetByPageIdAsync(Guid pageId, CancellationToken cancellationToken = default);
    Task<PageShare?> GetByPageAndUserAsync(Guid pageId, Guid userId, CancellationToken cancellationToken = default);
    Task UpsertAsync(PageShare share, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid pageId, Guid userId, CancellationToken cancellationToken = default);
}
