using TaskManager.Application.DTOs.Auth;

namespace TaskManager.Application.Interfaces.Services;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto request, CancellationToken ct);
    Task<AuthResponseDto> LoginAsync(LoginDto request, CancellationToken ct);
    Task<AuthResponseDto> RefreshAsync(RefreshTokenRequestDto request, CancellationToken ct);
}
