using WikiBackend.Domain.Enums;

namespace WikiBackend.Application.DTOs;

public sealed record UpsertPageShareRequest(ShareAccessLevel AccessLevel);
