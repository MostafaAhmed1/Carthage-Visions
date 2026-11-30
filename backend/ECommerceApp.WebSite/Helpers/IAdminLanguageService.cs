namespace ECommerceApp.WebSite.Helpers;

/// <summary>
/// UI language for the control panel. The signed session Lang is the only
/// source of truth; this service reads the value the document writer already
/// applied and never writes lang or dir itself.
/// </summary>
public interface IAdminLanguageService
{
    string Lang { get; }
    bool IsRtl { get; }
    string T(string key);
    string Display(string? message);
    Task InitializeAsync(CancellationToken cancellationToken = default);
    Task<bool> SetLanguageAsync(string lang, CancellationToken cancellationToken = default);
}
