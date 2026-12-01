using System.Globalization;
using System.Text;

namespace Shop.Api.Services;

public static class SlugHelper
{
    // اسلاگ فقط از حروف لاتین ساخته می‌شود؛ اگر نام فارسی بود یک شناسه‌ی کوتاه جایگزین می‌شود
    public static string Create(string? input, string fallbackPrefix = "item")
    {
        if (string.IsNullOrWhiteSpace(input))
            return $"{fallbackPrefix}-{ShortId()}";

        var normalized = input.Trim().ToLowerInvariant();
        var sb = new StringBuilder(normalized.Length);
        var lastWasDash = false;

        foreach (var ch in normalized)
        {
            if (ch is >= 'a' and <= 'z' or >= '0' and <= '9')
            {
                sb.Append(ch);
                lastWasDash = false;
            }
            else if (ch is ' ' or '-' or '_' or '.' or '/')
            {
                if (!lastWasDash && sb.Length > 0)
                {
                    sb.Append('-');
                    lastWasDash = true;
                }
            }
        }

        var slug = sb.ToString().Trim('-');
        if (slug.Length > 80)
            slug = slug[..80].Trim('-');

        return slug.Length >= 2 ? slug : $"{fallbackPrefix}-{ShortId()}";
    }

    private static string ShortId()
        => DateTime.UtcNow.Ticks.ToString("x", CultureInfo.InvariantCulture)[^6..];
}
