using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;
using TaskManager.Application.Interfaces;
using TaskManager.Domain;
using TaskManager.Infrastructure.Constants;
using TaskManager.Infrastructure.Options;

namespace TaskManager.Infrastructure.Security;

public sealed class RefreshTokenGenerator : IRefreshTokenGenerator
{

    private readonly JwtOptions _jwtOptions;

    public RefreshTokenGenerator(IOptions<JwtOptions> jwtOptions)
    {
        ArgumentNullException.ThrowIfNull(jwtOptions);
        _jwtOptions = jwtOptions.Value;
    }

    public string GenerateRefreshToken()
    {
        byte[] randomBytes = RandomNumberGenerator.GetBytes(RefreshTokenGeneratorConstants.TokenByteLength);
        return Convert.ToBase64String(randomBytes);
    }

    public string HashRefreshToken(string refreshToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(refreshToken);

        byte[] tokenBytes = Encoding.UTF8.GetBytes(refreshToken);
        byte[] hashBytes = SHA256.HashData(tokenBytes);
        return Convert.ToHexString(hashBytes).ToLowerInvariant();
    }

    public DateTime GetExpirationUtc()
    {
        return TimeUtils.Now().AddDays(_jwtOptions.RefreshTokenExpirationDays);
    }
}
