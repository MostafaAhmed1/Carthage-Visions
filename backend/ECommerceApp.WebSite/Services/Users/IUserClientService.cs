using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Dtos.Auth;

namespace ECommerceApp.WebSite.Services.Users
{
    public interface IUserClientService
    {
        Task<Result<UserDto>> GetByIdAsync(Guid id);
        Task<Result<IEnumerable<UserDto>>> GetAllAsync();
        Task<Result<UserDto>> CreateAsync(CreateUserDto createUserDto);
        Task<Result<UserDto>> UpdateAsync(Guid id, UpdateUserDto updateUserDto);
        Task<Result<UserDto>> UpdateRoleAsync(Guid id, bool isAdmin);
        Task<Result<bool>> DeleteAsync(Guid id);
        Task<Result<bool>> AddAddressAsync(Guid userId, AddressDto addressDto);
        Task<Result<bool>> RemoveAddressAsync(Guid userId, Guid addressId);
        Task<Result<bool>> SetDefaultAddressAsync(Guid userId, Guid addressId);
        // إضافة طريقة تغيير كلمة المرور
        Task<Result<bool>> ChangePasswordAsync(Guid userId, ChangePasswordDto changePasswordDto);
    }
}