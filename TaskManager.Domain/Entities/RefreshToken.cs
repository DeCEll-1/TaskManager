namespace TaskManager.Domain.Entities;

public class RefreshToken : BaseEntity
{
    public Guid UserId { get; private set; }
    public string TokenHash { get; private set; } = string.Empty;
    public DateTime ExpiresAt { get; private set; }
    public DateTime? RevokedAt { get; private set; }

    private RefreshToken() { }

    public RefreshToken(Guid userId, string tokenHash, DateTime expiresAt) : base()
    {
        UserId = userId;
        TokenHash = tokenHash?.Trim() ?? string.Empty;
        ExpiresAt = expiresAt;
    }

    public bool IsExpired(DateTime utcNow) => utcNow >= ExpiresAt;

    public bool IsRevoked => RevokedAt.HasValue;

    public bool IsActive(DateTime utcNow) => !IsRevoked && !IsExpired(utcNow);

    public void Revoke()
    {
        if (RevokedAt is null)
        {
            RevokedAt = TimeUtils.Now();
            Touch();
        }
    }
}
