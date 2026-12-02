using System.Globalization;

namespace ECommerceApp.WebSite.Helpers;

/// <summary>
/// Amounts are always in Omani rials. The active admin language only decides
/// the culture used for digits and the currency symbol, never the currency.
/// </summary>
public static class AdminMoney
{
    private static readonly CultureInfo Arabic = CultureInfo.GetCultureInfo("ar-OM");
    private static readonly CultureInfo English = CultureInfo.GetCultureInfo("en-OM");

    public static string Format(decimal amount, IAdminLanguageService lang, string format = "C") =>
        amount.ToString(format, lang.IsRtl ? Arabic : English);
}
