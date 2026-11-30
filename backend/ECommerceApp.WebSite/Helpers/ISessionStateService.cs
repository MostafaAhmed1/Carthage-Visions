using ECommerceApp.Application.Dtos.Auth;

namespace ECommerceApp.WebSite.Helpers;

/// <summary>
/// Reads the authoritative session row through the single API container.
/// Local storage is only a revision cache for If-Match, never a source of truth.
/// </summary>
public interface ISessionStateService
{
    Task<SessionSnapshotDto?> EnsureAsync(CancellationToken cancellationToken = default);
    Task InvalidateAsync();
}
