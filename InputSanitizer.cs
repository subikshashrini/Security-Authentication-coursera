using System.Text.RegularExpressions;

namespace SafeVault.Services;

/// <summary>
/// Central place for input validation & sanitization to mitigate XSS / SQL injection in raw contexts.
/// (We still rely on parameterized queries server-side; this is defense-in-depth for user-submitted fields.)
/// </summary>
public static class InputSanitizer
{
    private static readonly Regex MultiSpace = new(@"\s{2,}", RegexOptions.Compiled);
    private static readonly Regex AllowedUsername = new("^[A-Za-z0-9_.-]{3,50}$", RegexOptions.Compiled);
    private static readonly Regex StripTags = new(@"<.*?>", RegexOptions.Compiled);

    /// <summary>
    /// Sanitizes a free-form text field (like email local part or display name) by:
    /// 1. Removing HTML tags.
    /// 2. Collapsing whitespace.
    /// 3. Trimming and rejecting dangerous characters often used in injection when out of context.
    /// </summary>
    public static string SanitizeFreeText(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return string.Empty;
        var v = value.Trim();
        v = StripTags.Replace(v, string.Empty); // remove tags
        // Remove common scripting/event chars if repeated suspiciously
        v = v.Replace("\"", string.Empty)
             .Replace("'", string.Empty)
             .Replace("`", string.Empty);
        v = MultiSpace.Replace(v, " ");
        return v.Length > 256 ? v[..256] : v; // length cap
    }

    /// <summary>
    /// Validates username against a strict allowlist pattern. Returns normalized username or throws.
    /// </summary>
    public static string ValidateUsername(string? username)
    {
        if (string.IsNullOrWhiteSpace(username)) throw new ArgumentException("Username required");
        username = username.Trim();
        if (!AllowedUsername.IsMatch(username))
            throw new ArgumentException("Username contains invalid characters. Use letters, digits, underscore, dash, or dot (3-50 chars).");
        return username;
    }

    /// <summary>
    /// Basic email format validation (does NOT guarantee deliverability).
    /// </summary>
    public static string ValidateEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email required");
        email = email.Trim();
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address;
        }
        catch
        {
            throw new ArgumentException("Invalid email format");
        }
    }
}
