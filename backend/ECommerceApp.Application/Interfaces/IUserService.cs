using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Dtos.Auth;

namespace ECommerceApp.Application.Interfaces
{
    public interface IUserService
    {
        Task<Result<UserDto>> CheckExistanceEmailOrPhone(string email);
        Task<Result<UserDto>> GetByIdAsync(Guid id);
        Task<Result<UserDto>> GetByEmailAsync(string email);
        Task<Result<IEnumerable<UserDto>>> GetAllAsync();
        Task<Result<UserDto>> CreateAsync(CreateUserDto createUserDto);
        Task<Result<UserDto>> UpdateAsync(Guid id, UpdateUserDto updateUserDto);
        Task<Result<UserDto>> UpdateRoleAsync(Guid id, bool isAdmin);
        Task<Result<bool>> DeleteAsync(Guid id);
        Task<Result<UserDto>> AddAddressAsync(Guid userId, AddressDto addressDto);
        Task<Result<UserDto>> UpdateAddressAsync(Guid userId, Guid addressId, AddressDto addressDto);
        Task<Result<bool>> RemoveAddressAsync(Guid userId, Guid addressId);
        Task<Result<bool>> SetDefaultAddressAsync(Guid userId, Guid addressId);
        Task<Result<UserDto>> GetUserByRefreshTokenAsync(string refreshToken);
        Task<Result<bool>> AddRefreshTokenAsync(Guid userId, string token, DateTime expiryDate);
        Task<Result<bool>> UpdateRefreshTokenAsync(RefreshTokenDto refreshTokenDto);
        // إضافة طريقة تغيير كلمة المرور
        Task<Result<bool>> ChangePasswordAsync(Guid userId, ChangePasswordDto changePasswordDto);
    }
}