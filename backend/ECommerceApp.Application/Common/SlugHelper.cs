using System.Text;

namespace ECommerceApp.Application.Common;

/// <summary>
/// Produces stable, URL-safe slugs. Arabic-only names fall back to an id-based slug
/// so that routing never depends on transliteration.
/// </summary>
public static class SlugHelper
{
    public static string Slugify(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return string.Empty;

        var normalized = value.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder();

        foreach (var character in normalized)
        {
            var category = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(character);
            if (category == System.Globalization.UnicodeCategory.NonSpacingMark) continue;

            if (char.IsAsciiLetterOrDigit(character))
            {
                builder.Append(char.ToLowerInvariant(character));
                continue;
            }

            if (character is ' ' or '-' or '_' or '/') builder.Append('-');
        }

        var slug = builder.ToString();
        while (slug.Contains("--", StringComparison.Ordinal)) slug = slug.Replace("--", "-");
        return slug.Trim('-');
    }

    public static string Resolve(string? primary, string? fallback, Guid id, string prefix)
    {
        var slug = Slugify(primary);
        if (string.IsNullOrEmpty(slug)) slug = Slugify(fallback);
        return string.IsNullOrEmpty(slug) ? $"{prefix}-{id:N}" : slug;
    }
}
