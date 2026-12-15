namespace WikiBackend.Application.DTOs;

public sealed record CreateWikiEntryRequest(
    string Title,
    string Content,
    string? Category,
    IList<string>? Tags
);
