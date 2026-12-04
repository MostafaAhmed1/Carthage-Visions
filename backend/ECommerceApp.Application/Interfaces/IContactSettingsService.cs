using ECommerceApp.Application.Dtos.Contact;

namespace ECommerceApp.Application.Interfaces;

/// <summary>
/// Owner-controlled contact channels. The persisted row is authoritative once it
/// exists; before the first save the shop.js fallback values apply.
/// </summary>
public interface IContactSettingsService
{
    Task InitializeAsync(CancellationToken cancellationToken = default);

    Task<ContactSettingsDto> GetAsync(CancellationToken cancellationToken = default);

    Task<ContactPublicDto> GetPublicAsync(CancellationToken cancellationToken = default);

    Task<ContactSettingsDto> SaveAsync(
        UpdateContactSettingsDto request,
        string? updatedBy = null,
        CancellationToken cancellationToken = default);

    ContactPublicDto ResolveLive();
}
