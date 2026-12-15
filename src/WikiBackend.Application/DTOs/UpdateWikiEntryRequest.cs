namespace WikiBackend.Application.DTOs;

public sealed record UpdateWikiEntryRequest(
    string Title,
    string Content,
    string? Category,
    IList<string>? Tags
);
