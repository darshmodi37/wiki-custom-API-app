namespace WikiBackend.Application.DTOs;

public sealed record WikiEntryDto(
    Guid Id,
    string Title,
    string Slug,
    string Content,
    string? Category,
    IReadOnlyList<string> Tags,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    bool IsArchived
);
