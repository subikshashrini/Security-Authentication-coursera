using NUnit.Framework;
using SafeVault.Services;

namespace SafeVault.Tests;

[TestFixture]
public class TestXss
{
    [Test]
    public void SanitizeFreeText_StripsTagsAndQuotes()
    {
        var input = "<img src=x onerror=alert(1)>Hello 'World'";
        var sanitized = InputSanitizer.SanitizeFreeText(input);
        Assert.That(sanitized.Contains("<img"), Is.False);
        Assert.That(sanitized.Contains("onerror"), Is.False);
        Assert.That(sanitized.Contains("'"), Is.False);
        Assert.That(sanitized.StartsWith("Hello"), Is.True);
    }

    [Test]
    public void SanitizeFreeText_TruncatesLongInput()
    {
        var longInput = new string('a', 300);
        var sanitized = InputSanitizer.SanitizeFreeText(longInput);
        Assert.That(sanitized.Length, Is.EqualTo(256));
    }
}
