using NSubstitute;
using TaskManager.Application.Constants.ErrorCodes;
using TaskManager.Application.Constants.ErrorMessages;
using TaskManager.Application.DTOs.Auth;
using TaskManager.Application.Interfaces;
using TaskManager.Application.Interfaces.Repositories;
using TaskManager.Application.Results;
using TaskManager.Application.Services;
using TaskManager.Domain;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Tests.Services;

public sealed class AuthServiceTests
{
    private readonly IUserRepository _userRepository = Substitute.For<IUserRepository>();
    private readonly IRefreshTokenRepository _refreshTokenRepository = Substitute.For<IRefreshTokenRepository>();
    private readonly IPasswordHasher _passwordHasher = Substitute.For<IPasswordHasher>();
    private readonly IJwtTokenGenerator _jwtTokenGenerator = Substitute.For<IJwtTokenGenerator>();
    private readonly IRefreshTokenGenerator _refreshTokenGenerator = Substitute.For<IRefreshTokenGenerator>();
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _authService = new AuthService(
            _userRepository,
            _refreshTokenRepository,
            _passwordHasher,
            _jwtTokenGenerator,
            _refreshTokenGenerator);
    }

    [Fact]
    public async Task RegisterAsync_WhenEmailAlreadyExists_ReturnsConflictAndDoesNotPersist()
    {
        RegisterDto request = new("Test User", "User@Example.com", "Secret123!");
        string normalizedEmail = User.NormalizeMail(request.Email);

        _userRepository.ExistsByEmailAsync(normalizedEmail, Arg.Any<CancellationToken>())
            .Returns(true);

        Result<AuthResponseDto> result = await _authService.RegisterAsync(request, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.Error.Type);
        Assert.Equal(AuthErrorCodes.EmailAlreadyExists, result.Error.Code);
        Assert.Equal(AuthErrorMessages.EmailAlreadyExists, result.Error.Message);

        await _userRepository.DidNotReceive().AddAsync(Arg.Any<User>(), Arg.Any<CancellationToken>());
        await _refreshTokenRepository.DidNotReceive().AddAsync(Arg.Any<RefreshToken>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RegisterAsync_WhenValid_HashesPasswordPersistsUserAndIssuesTokens()
    {
        RegisterDto request = new("Test User", "  User@Example.com  ", "Secret123!");
        string normalizedEmail = User.NormalizeMail(request.Email);
        string passwordHash = CreatePasswordHash('h');
        string tokenHash = CreateTokenHash('a');
        DateTime accessExpiry = TimeUtils.Now().AddMinutes(15);
        DateTime refreshExpiry = TimeUtils.Now().AddDays(7);

        _userRepository.ExistsByEmailAsync(normalizedEmail, Arg.Any<CancellationToken>())
            .Returns(false);
        _passwordHasher.HashPassword(request.Password)
            .Returns(passwordHash);
        _jwtTokenGenerator.GenerateAccessToken(Arg.Any<User>())
            .Returns(("access_token", accessExpiry));
        _refreshTokenGenerator.GenerateRefreshToken()
            .Returns("raw_refresh_token");
        _refreshTokenGenerator.HashRefreshToken("raw_refresh_token")
            .Returns(tokenHash);
        _refreshTokenGenerator.GetExpirationUtc()
            .Returns(refreshExpiry);

        Result<AuthResponseDto> result = await _authService.RegisterAsync(request, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("access_token", result.Value.AccessToken);
        Assert.Equal(accessExpiry, result.Value.AccessTokenExpiresAtUtc);
        Assert.Equal("raw_refresh_token", result.Value.RefreshToken);
        Assert.Equal(refreshExpiry, result.Value.RefreshTokenExpiresAtUtc);

        await _userRepository.Received(1).AddAsync(
            Arg.Is<User>(u =>
                u.Name == request.Name &&
                u.Email == normalizedEmail &&
                u.PasswordHash == passwordHash),
            Arg.Any<CancellationToken>());

        await _refreshTokenRepository.Received(1).AddAsync(
            Arg.Is<RefreshToken>(rt =>
                rt.TokenHash == tokenHash &&
                rt.ExpiresAt == refreshExpiry),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task LoginAsync_WhenUserDoesNotExist_ReturnsUnauthorized()
    {
        LoginDto request = new("missing@example.com", "Secret123!");
        string normalizedEmail = User.NormalizeMail(request.Email);

        _userRepository.GetByEmailAsync(normalizedEmail, Arg.Any<CancellationToken>())
            .Returns((User?)null);

        Result<AuthResponseDto> result = await _authService.LoginAsync(request, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Unauthorized, result.Error.Type);
        Assert.Equal(AuthErrorCodes.InvalidCredentials, result.Error.Code);
        Assert.Equal(AuthErrorMessages.InvalidCredentials, result.Error.Message);

        _passwordHasher.DidNotReceive().VerifyPassword(Arg.Any<string>(), Arg.Any<string>());
        await _refreshTokenRepository.DidNotReceive().AddAsync(Arg.Any<RefreshToken>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task LoginAsync_WhenPasswordInvalid_ReturnsUnauthorized()
    {
        LoginDto request = new("user@example.com", "WrongPassword!");
        string normalizedEmail = User.NormalizeMail(request.Email);
        User user = new("Test User", normalizedEmail, CreatePasswordHash('s'));

        _userRepository.GetByEmailAsync(normalizedEmail, Arg.Any<CancellationToken>())
            .Returns(user);
        _passwordHasher.VerifyPassword(request.Password, user.PasswordHash)
            .Returns(false);

        Result<AuthResponseDto> result = await _authService.LoginAsync(request, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Unauthorized, result.Error.Type);
        Assert.Equal(AuthErrorCodes.InvalidCredentials, result.Error.Code);

        await _refreshTokenRepository.DidNotReceive().AddAsync(Arg.Any<RefreshToken>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task LoginAsync_WhenCredentialsValid_ReturnsTokensAndPersistsRefreshToken()
    {
        LoginDto request = new("User@Example.com", "Secret123!");
        string normalizedEmail = User.NormalizeMail(request.Email);
        User user = new("Test User", normalizedEmail, CreatePasswordHash('s'));
        string tokenHash = CreateTokenHash('a');
        DateTime accessExpiry = TimeUtils.Now().AddMinutes(15);
        DateTime refreshExpiry = TimeUtils.Now().AddDays(7);

        _userRepository.GetByEmailAsync(normalizedEmail, Arg.Any<CancellationToken>())
            .Returns(user);
        _passwordHasher.VerifyPassword(request.Password, user.PasswordHash)
            .Returns(true);
        _jwtTokenGenerator.GenerateAccessToken(user)
            .Returns(("access_token", accessExpiry));
        _refreshTokenGenerator.GenerateRefreshToken()
            .Returns("raw_refresh_token");
        _refreshTokenGenerator.HashRefreshToken("raw_refresh_token")
            .Returns(tokenHash);
        _refreshTokenGenerator.GetExpirationUtc()
            .Returns(refreshExpiry);

        Result<AuthResponseDto> result = await _authService.LoginAsync(request, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("access_token", result.Value.AccessToken);
        Assert.Equal("raw_refresh_token", result.Value.RefreshToken);

        await _refreshTokenRepository.Received(1).AddAsync(
            Arg.Is<RefreshToken>(rt => rt.UserId == user.Id && rt.TokenHash == tokenHash),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RefreshAsync_WhenTokenInactive_ReturnsUnauthorized()
    {
        RefreshTokenRequestDto request = new("revoked_raw_token");
        string tokenHash = CreateTokenHash('a');
        RefreshToken inactiveToken = new(Guid.NewGuid(), tokenHash, TimeUtils.Now().AddDays(1));
        inactiveToken.Revoke();

        _refreshTokenGenerator.HashRefreshToken(request.RefreshToken)
            .Returns(tokenHash);
        _refreshTokenRepository.GetByTokenHashAsync(tokenHash, Arg.Any<CancellationToken>())
            .Returns(inactiveToken);

        Result<AuthResponseDto> result = await _authService.RefreshAsync(request, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Unauthorized, result.Error.Type);
        Assert.Equal(AuthErrorCodes.InvalidRefreshToken, result.Error.Code);

        await _refreshTokenRepository.DidNotReceive().UpdateAsync(Arg.Any<RefreshToken>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RefreshAsync_WhenUserNotFound_ReturnsUnauthorized()
    {
        Guid userId = Guid.NewGuid();
        RefreshTokenRequestDto request = new("active_raw_token");
        string tokenHash = CreateTokenHash('a');
        RefreshToken storedToken = new(userId, tokenHash, TimeUtils.Now().AddDays(1));

        _refreshTokenGenerator.HashRefreshToken(request.RefreshToken)
            .Returns(tokenHash);
        _refreshTokenRepository.GetByTokenHashAsync(tokenHash, Arg.Any<CancellationToken>())
            .Returns(storedToken);
        _userRepository.GetByIdAsync(userId, Arg.Any<CancellationToken>())
            .Returns((User?)null);

        Result<AuthResponseDto> result = await _authService.RefreshAsync(request, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Unauthorized, result.Error.Type);
        Assert.Equal(AuthErrorCodes.UserNotFound, result.Error.Code);

        await _refreshTokenRepository.DidNotReceive().UpdateAsync(Arg.Any<RefreshToken>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RefreshAsync_WhenValid_RevokesOldTokenAndRotatesTokens()
    {
        User user = new("Test User", "user@example.com", CreatePasswordHash('s'));
        RefreshTokenRequestDto request = new("old_raw_token");
        string oldTokenHash = CreateTokenHash('b');
        string newTokenHash = CreateTokenHash('c');
        RefreshToken storedToken = new(user.Id, oldTokenHash, TimeUtils.Now().AddDays(1));
        DateTime newAccessExpiry = TimeUtils.Now().AddMinutes(15);
        DateTime newRefreshExpiry = TimeUtils.Now().AddDays(7);

        _refreshTokenGenerator.HashRefreshToken("old_raw_token")
            .Returns(oldTokenHash);
        _refreshTokenRepository.GetByTokenHashAsync(oldTokenHash, Arg.Any<CancellationToken>())
            .Returns(storedToken);
        _userRepository.GetByIdAsync(user.Id, Arg.Any<CancellationToken>())
            .Returns(user);
        _jwtTokenGenerator.GenerateAccessToken(user)
            .Returns(("new_access_token", newAccessExpiry));
        _refreshTokenGenerator.GenerateRefreshToken()
            .Returns("new_raw_token");
        _refreshTokenGenerator.HashRefreshToken("new_raw_token")
            .Returns(newTokenHash);
        _refreshTokenGenerator.GetExpirationUtc()
            .Returns(newRefreshExpiry);

        Result<AuthResponseDto> result = await _authService.RefreshAsync(request, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("new_access_token", result.Value.AccessToken);
        Assert.Equal("new_raw_token", result.Value.RefreshToken);
        Assert.False(storedToken.IsActive(TimeUtils.Now()));

        await _refreshTokenRepository.Received(1).UpdateAsync(storedToken, Arg.Any<CancellationToken>());
        await _refreshTokenRepository.Received(1).AddAsync(
            Arg.Is<RefreshToken>(rt => rt.UserId == user.Id && rt.TokenHash == newTokenHash),
            Arg.Any<CancellationToken>());
    }

    private static string CreatePasswordHash(char seed) =>
        $"$2a$12${new string(seed, 53)}";

    private static string CreateTokenHash(char seed) =>
        new(seed, 64);
}
