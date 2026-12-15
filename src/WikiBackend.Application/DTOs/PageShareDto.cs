using WikiBackend.Domain.Enums;

namespace WikiBackend.Application.DTOs;

public sealed record PageShareDto(
    Guid PageId,
    Guid UserId,
    string UserEmail,
    string UserName,
    ShareAccessLevel AccessLevel,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);
