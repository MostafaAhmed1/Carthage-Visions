using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos.Contact;

namespace ECommerceApp.WebSite.Services.Contact;

public interface IContactSettingsClientService
{
    Task<Result<ContactSettingsDto>?> GetOwnerContactAsync();
    Task<Result<ContactSettingsDto>?> SaveOwnerContactAsync(UpdateContactSettingsDto request);
}
