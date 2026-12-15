using WikiBackend.Domain.Enums;

namespace WikiBackend.Domain.Entities;

public sealed class PageShare
{
    public Guid PageId { get; set; }
    public Guid UserId { get; set; }
    public ShareAccessLevel AccessLevel { get; set; }
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public Page Page { get; set; } = null!;
    public AppUser User { get; set; } = null!;
}
