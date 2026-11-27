namespace ECommerceApp.Application.Common;

/// <summary>
/// Supplies bilingual display strings for technical specification values stored
/// in the catalogue. Numbers stay LTR; the surrounding labels are localized.
/// </summary>
public static class SpecificationLocalizer
{
    private static readonly Dictionary<string, string> Names = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Resolution"] = "الدقة",
        ["Channels"] = "القنوات",
        ["Length"] = "الطول",
        ["Storage"] = "التخزين",
        ["Power"] = "الطاقة",
    };

    private static readonly Dictionary<string, string> Values = new(StringComparer.OrdinalIgnoreCase)
    {
        ["4 MP"] = "4 ميجابكسل",
        ["8"] = "8",
        ["30"] = "30",
    };

    private static readonly Dictionary<string, string> Units = new(StringComparer.OrdinalIgnoreCase)
    {
        ["MP"] = "ميجابكسل",
        ["m"] = "م",
        ["GB"] = "جيجابايت",
        ["W"] = "واط",
    };

    public static string ArabicName(string? value) => Lookup(Names, value);

    public static string ArabicValue(string? value) => Lookup(Values, value);

    public static string ArabicUnit(string? value) => Lookup(Units, value);

    private static string Lookup(Dictionary<string, string> map, string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return value ?? string.Empty;
        return map.TryGetValue(value.Trim(), out var localized) ? localized : value;
    }
}
