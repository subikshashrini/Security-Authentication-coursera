using NUnit.Framework;
using SafeVault.Services;
using System.IdentityModel.Tokens.Jwt;

namespace SafeVault.Tests;

[TestFixture]
public class TestAuth
{
    private IPasswordHasher _hasher = null!;
    private IJwtTokenService _jwt = null!;

    [SetUp]
    public void SetUp()
    {
        var inMemorySettings = new Dictionary<string, string?> { { "Jwt:Key", new string('K', 32) } };
        var config = new ConfigurationBuilder().AddInMemoryCollection(inMemorySettings!).Build();
        _hasher = new BcryptPasswordHasher();
        _jwt = new JwtTokenService(config);
    }

    [Test]
    public void PasswordHash_Verify_Succeeds()
    {
        var hash = _hasher.Hash("P@ssw0rd!");
        Assert.That(_hasher.Verify("P@ssw0rd!", hash), Is.True);
        Assert.That(_hasher.Verify("Wrong", hash), Is.False);
    }

    [Test]
    public void JwtToken_ContainsRoleClaim()
    {
        var token = _jwt.CreateToken(1, "alice", "admin", TimeSpan.FromMinutes(5));
        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(token);
        Assert.That(jwt.Claims.Any(c => (c.Type == "role" || c.Type.EndsWith("/role")) && c.Value == "admin"), Is.True);
    }
}
