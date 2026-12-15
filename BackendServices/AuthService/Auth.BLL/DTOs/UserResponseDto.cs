namespace Auth.Core.DTOs;

public record UserResponseDto(
    Guid UserId,
    string PersonName,
    string Email,
    string? Gender,
    DateTime CreatedAtUtc
);