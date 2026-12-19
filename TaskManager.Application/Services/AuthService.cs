using TaskManager.Application.Constants.ErrorCodes;
using TaskManager.Application.Constants.ErrorMessages;
using TaskManager.Application.DTOs.Auth;
using TaskManager.Application.Interfaces;
using TaskManager.Application.Interfaces.Repositories;
using TaskManager.Application.Interfaces.Services;
using TaskManager.Application.Results;
using TaskManager.Domain;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IRefreshTokenGenerator _refreshTokenGenerator;

    public AuthService(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator,
        IRefreshTokenGenerator refreshTokenService)
    {
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
        _refreshTokenGenerator = refreshTokenService;
    }

    public async Task<Result<AuthResponseDto>> RegisterAsync(RegisterDto request, CancellationToken ct)
    {
        string normalizedEmail = User.NormalizeMail(request.Email);

        if (await _userRepository.ExistsByEmailAsync(normalizedEmail, ct))
            return Result<AuthResponseDto>.Failure(
                Error.Conflict(AuthErrorCodes.EmailAlreadyExists, AuthErrorMessages.EmailAlreadyExists));

        string passwordHash = _passwordHasher.HashPassword(request.Password);
        var user = new User(request.Name, normalizedEmail, passwordHash);

        await _userRepository.AddAsync(user, ct);
        AuthResponseDto tokens = await IssueTokensAsync(user, ct);
        return Result<AuthResponseDto>.Success(tokens);
    }

    public async Task<Result<AuthResponseDto>> LoginAsync(LoginDto request, CancellationToken ct)
    {
        string normalizedEmail = User.NormalizeMail(request.Email);
        var user = await _userRepository.GetByEmailAsync(normalizedEmail, ct);

        // the users non existence also returns unauthorized as to not allow checking whether or not a mails existence
        // by using login
        if (user is null || !_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            return Result<AuthResponseDto>.Failure(
                Error.Unauthorized(AuthErrorCodes.InvalidCredentials, AuthErrorMessages.InvalidCredentials));

        AuthResponseDto tokens = await IssueTokensAsync(user, ct);
        return Result<AuthResponseDto>.Success(tokens);
    }

    public async Task<Result<AuthResponseDto>> RefreshAsync(RefreshTokenRequestDto request, CancellationToken ct)
    {
        string tokenHash = _refreshTokenGenerator.HashRefreshToken(request.RefreshToken);
        RefreshToken? storedToken = await _refreshTokenRepository.GetByTokenHashAsync(tokenHash, ct);

        // there is probably a better way to specify consistant timings, but as lower layers wont referance upper layers
        // this *should* be good enough
        DateTime now = TimeUtils.Now();

        if (storedToken is null || !storedToken.IsActive(now))
            return Result<AuthResponseDto>.Failure(
                Error.Unauthorized(AuthErrorCodes.InvalidRefreshToken, AuthErrorMessages.InvalidRefreshToken));

        var user = await _userRepository.GetByIdAsync(storedToken.UserId, ct);
        if (user is null)
            return Result<AuthResponseDto>.Failure(
                Error.Unauthorized(AuthErrorCodes.UserNotFound, AuthErrorMessages.UserNotFound));

        storedToken.Revoke();
        await _refreshTokenRepository.UpdateAsync(storedToken, ct);

        AuthResponseDto tokens = await IssueTokensAsync(user, ct);
        return Result<AuthResponseDto>.Success(tokens);
    }

    private async Task<AuthResponseDto> IssueTokensAsync(User user, CancellationToken ct)
    {
        var (accessToken, accessExpiresAtUtc) = _jwtTokenGenerator.GenerateAccessToken(user);
        string rawRefreshToken = _refreshTokenGenerator.GenerateRefreshToken();
        string refreshTokenHash = _refreshTokenGenerator.HashRefreshToken(rawRefreshToken);
        DateTime refreshExpiresAtUtc = _refreshTokenGenerator.GetExpirationUtc();

        var refreshTokenEntity = new RefreshToken(user.Id, refreshTokenHash, refreshExpiresAtUtc);
        await _refreshTokenRepository.AddAsync(refreshTokenEntity, ct);

        return new AuthResponseDto(
            accessToken,
            accessExpiresAtUtc,
            rawRefreshToken,
            refreshExpiresAtUtc);
    }
}
