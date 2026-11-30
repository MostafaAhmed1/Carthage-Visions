using ECommerceApp.Application.Dtos.Auth;

namespace ECommerceApp.Application.Interfaces;

public interface ISessionService
{
    Task<SessionTicketDto> CreateAsync(Guid userId, string role, string lang, CancellationToken cancellationToken = default);
    Task<SessionSnapshotDto?> GetAsync(string sid, CancellationToken cancellationToken = default);
    Task<bool> TryRenewAsync(string sid, string? expectedRevision, CancellationToken cancellationToken = default);
    Task<bool> TryUpdateLanguageAsync(string sid, string? expectedRevision, string lang, CancellationToken cancellationToken = default);
    Task RevokeAsync(string sid, CancellationToken cancellationToken = default);
}
