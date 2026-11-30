using System.Collections.Concurrent;
using ECommerceApp.Application.Dtos.Auth;
using ECommerceApp.Application.Interfaces;

namespace ECommerceApp.Infrastructure.Services;

/// <summary>
/// Single in-process event log shared by the store and admin hostnames because
/// both proxy /api to this one container.
/// </summary>
public class TrustEventStore : ITrustEventStore
{
    private readonly ConcurrentDictionary<string, TrustBreakEventDto> _events = new();

    public void Record(TrustBreakEventDto @event)
    {
        if (string.IsNullOrWhiteSpace(@event.RequestId)) return;
        _events.AddOrUpdate(@event.RequestId, @event, (_, _) => @event);
    }

    public TrustBreakEventDto? Find(string requestId) =>
        !string.IsNullOrWhiteSpace(requestId) && _events.TryGetValue(requestId, out var @event)
            ? @event
            : null;
}
