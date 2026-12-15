using WikiBackend.Domain.Enums;

namespace WikiBackend.Application.DTOs;

public sealed record PageDto(
    Guid Id,
    string Title,
    string Slug,
    string Content,
    PageStatus Status,
    IReadOnlyList<string> Tags,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    DateTimeOffset? PublishedAt
);
