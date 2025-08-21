namespace SafeVault.Services;

public record RefreshToken(string Token, int UserId, DateTime ExpiresUtc, bool Revoked = false)
{
    public bool IsActive => !Revoked && DateTime.UtcNow < ExpiresUtc;
}

public interface IRefreshTokenStore
{
    RefreshToken Create(int userId, TimeSpan lifetime);
    RefreshToken? Get(string token);
    void Revoke(string token);
}

public class InMemoryRefreshTokenStore : IRefreshTokenStore
{
    private readonly Dictionary<string, RefreshToken> _tokens = new();
    private readonly object _lock = new();
    public RefreshToken Create(int userId, TimeSpan lifetime)
    {
        var t = Convert.ToBase64String(Guid.NewGuid().ToByteArray()).TrimEnd('=');
        var rt = new RefreshToken(t, userId, DateTime.UtcNow.Add(lifetime));
        lock (_lock) _tokens[t] = rt;
        return rt;
    }
    public RefreshToken? Get(string token)
    {
        lock (_lock) return _tokens.TryGetValue(token, out var rt) ? rt : null;
    }
    public void Revoke(string token)
    {
        lock (_lock)
        {
            if (_tokens.TryGetValue(token, out var rt))
                _tokens[token] = rt with { Revoked = true };
        }
    }
}
