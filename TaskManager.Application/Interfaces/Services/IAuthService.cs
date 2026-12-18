using TaskManager.Application.DTOs.Auth;
using TaskManager.Application.Results;

namespace TaskManager.Application.Interfaces.Services;

public interface IAuthService
{
    Task<Result<AuthResponseDto>> RegisterAsync(RegisterDto request, CancellationToken ct);
    Task<Result<AuthResponseDto>> LoginAsync(LoginDto request, CancellationToken ct);
    Task<Result<AuthResponseDto>> RefreshAsync(RefreshTokenRequestDto request, CancellationToken ct);
}
