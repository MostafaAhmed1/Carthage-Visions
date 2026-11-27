using ECommerceApp.Application.DTOs;
using ECommerceApp.Application.Common;

namespace ECommerceApp.WebSite.Services.Email
{
    public interface IEmailClientService
    {
        Task<Result<bool>> SendContactFormAsync(ContactEmailDto contactDto);
    }
}