using WikiBackend.Application.Abstractions;
using WikiBackend.Application.DTOs;
using WikiBackend.Domain.Entities;

namespace WikiBackend.Application.Services;

public sealed class WikiService(IWikiRepository repository, IUnitOfWork unitOfWork)
{
    public async Task<PagedResult<WikiEntryDto>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var entries = await repository.GetAllAsync(page, pageSize, cancellationToken);
        var total = await repository.CountAsync(cancellationToken);
        return new PagedResult<WikiEntryDto>(entries.Select(MapToDto).ToList(), total, page, pageSize);
    }

    public async Task<WikiEntryDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entry = await repository.GetByIdAsync(id, cancellationToken);
        return entry is null ? null : MapToDto(entry);
    }

    public async Task<WikiEntryDto?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        var entry = await repository.GetBySlugAsync(slug, cancellationToken);
        return entry is null ? null : MapToDto(entry);
    }

    public async Task<IReadOnlyList<WikiEntryDto>> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        var entries = await repository.SearchAsync(query, cancellationToken);
        return entries.Select(MapToDto).ToList();
    }

    public async Task<WikiEntryDto> CreateAsync(CreateWikiEntryRequest request, CancellationToken cancellationToken = default)
    {
        var entry = new WikiEntry
        {
            Title = request.Title,
            Slug = GenerateSlug(request.Title),
            Content = request.Content,
            Category = request.Category,
            Tags = request.Tags?.ToList() ?? [],
        };

        await repository.AddAsync(entry, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return MapToDto(entry);
    }

    public async Task<WikiEntryDto?> UpdateAsync(Guid id, UpdateWikiEntryRequest request, CancellationToken cancellationToken = default)
    {
        var entry = await repository.GetByIdAsync(id, cancellationToken);
        if (entry is null) return null;

        entry.Title = request.Title;
        entry.Slug = GenerateSlug(request.Title);
        entry.Content = request.Content;
        entry.Category = request.Category;
        entry.Tags = request.Tags?.ToList() ?? entry.Tags;
        entry.UpdatedAt = DateTimeOffset.UtcNow;

        await repository.UpdateAsync(entry, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return MapToDto(entry);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entry = await repository.GetByIdAsync(id, cancellationToken);
        if (entry is null) return false;

        await repository.DeleteAsync(entry, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static WikiEntryDto MapToDto(WikiEntry entry) =>
        new(entry.Id, entry.Title, entry.Slug, entry.Content,
            entry.Category, entry.Tags.ToList(), entry.CreatedAt,
            entry.UpdatedAt, entry.IsArchived);

    private static string GenerateSlug(string title) =>
        System.Text.RegularExpressions.Regex.Replace(title.ToLowerInvariant().Trim(), @"[^a-z0-9]+", "-").Trim('-');
}
