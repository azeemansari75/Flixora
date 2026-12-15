namespace Auth.Core.DTOs;

public record RegisterRequestDto(
    string PersonName,
    string Email,
    string Password,
    GenderOptions Gender
);
