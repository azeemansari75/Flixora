namespace Auth.Core.DTOs;

public record AuthResponseDto(
    Guid UserId,
    string PersonName,
    string Email,
    string? Token,
    string? Gender
);