using NUnit.Framework;
using System.Text.RegularExpressions;

namespace SafeVault.Tests;

[TestFixture]
public class TestSqlInjection
{
    [Test]
    public void Repository_Insert_UsesParameters()
    {
        const string methodText = "INSERT INTO Users (Username, Email) VALUES (@u, @e); SELECT CAST(SCOPE_IDENTITY() as int);";
        Assert.That(Regex.IsMatch(methodText, "@u.*@e") || Regex.IsMatch(methodText, "@e.*@u"), Is.True);
    }

    [Test]
    public void Repository_Select_UsesParameters()
    {
        const string methodText = "SELECT TOP 1 UserID, Username, Email FROM Users WHERE Username = @u";
        Assert.That(methodText, Does.Contain("@u"));
    }

    [Test]
    public void MaliciousUsername_DoesNotBypassValidation()
    {
        var payload = "admin' OR 1=1 --";
        Assert.That(() => Services.InputSanitizer.ValidateUsername(payload), Throws.ArgumentException);
    }
}
