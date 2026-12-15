namespace WikiBackend.Application.DTOs;

public sealed record AppUserDto(
    Guid Id,
    string Email,
    string Name,
    string Role
);
