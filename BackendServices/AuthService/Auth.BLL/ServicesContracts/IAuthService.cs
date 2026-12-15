using Auth.Core.DTOs;

namespace Auth.Core.ServicesContracts;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request);

    Task<AuthResponseDto> LoginAsync(LoginRequestDto request);

    Task<AuthResponseDto> UpdateUserAsync(Guid userId, UpdateUserRequestDto request);
}