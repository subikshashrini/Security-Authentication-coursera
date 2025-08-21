using NUnit.Framework;
using SafeVault.Services;

namespace SafeVault.Tests;

[TestFixture]
public class TestInputValidation
{
    [TestCase("Valid_User-01")]
    [TestCase("user.name")]
    public void Username_Valid_Passes(string username)
    {
        var result = InputSanitizer.ValidateUsername(username);
        Assert.That(result, Is.EqualTo(username));
    }

    [TestCase("ab")] // too short
    [TestCase("bad space")] // space not allowed
    [TestCase("<script>")] // tag not allowed
    public void Username_Invalid_Throws(string username)
    {
        Assert.That(() => InputSanitizer.ValidateUsername(username), Throws.ArgumentException);
    }

    [TestCase("USER@Example.com", ExpectedResult = "USER@example.com")]
    public string Email_Normalizes(string email)
    {
        var validated = InputSanitizer.ValidateEmail(email);
        return validated;
    }
}
