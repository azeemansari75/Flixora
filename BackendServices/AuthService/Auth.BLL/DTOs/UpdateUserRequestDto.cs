namespace Auth.Core.DTOs;

public record UpdateUserRequestDto(
    string PersonName,
    GenderOptions Gender
);