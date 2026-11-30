using ECommerceApp.Application.Dtos.Auth;

namespace ECommerceApp.Application.Interfaces;

public interface ITrustEventStore
{
    void Record(TrustBreakEventDto @event);
    TrustBreakEventDto? Find(string requestId);
}
