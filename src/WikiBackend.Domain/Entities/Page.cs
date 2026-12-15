using WikiBackend.Domain.Enums;

namespace WikiBackend.Domain.Entities;

public sealed class Page
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? PublishedContent { get; set; }
    public PageStatus Status { get; set; } = PageStatus.Draft;
    public ICollection<string> Tags { get; set; } = [];
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? PublishedAt { get; set; }

    public ICollection<PageShare> Shares { get; set; } = [];
}
