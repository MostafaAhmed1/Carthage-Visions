using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos.Analytics;

namespace ECommerceApp.WebSite.Services.Analytics;

public interface IAnalyticsSettingsClientService
{
    Task<Result<AnalyticsSettingsDto>?> GetOwnerAnalyticsAsync();
    Task<Result<AnalyticsSettingsDto>?> SaveOwnerAnalyticsAsync(UpdateAnalyticsSettingsDto request);
}
