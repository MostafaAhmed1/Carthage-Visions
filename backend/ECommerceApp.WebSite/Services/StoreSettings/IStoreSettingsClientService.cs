using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos.StorePaymentSettings;

namespace ECommerceApp.WebSite.Services.StoreSettings;

public interface IStoreSettingsClientService
{
    Task<Result<StorePaymentSettingsDto>?> GetOwnerAmwalPayAsync();
    Task<Result<StorePaymentSettingsDto>?> SaveOwnerAmwalPayAsync(UpdateStorePaymentSettingsDto request);
}
