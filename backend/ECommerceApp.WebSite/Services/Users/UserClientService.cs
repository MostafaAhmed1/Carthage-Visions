using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Dtos.Auth;
using System.Net.Http.Json;
using System.Text.Json;
using ECommerceApp.WebSite.Helpers;

namespace ECommerceApp.WebSite.Services.Users;

public class UserClientService : BaseClientService, IUserClientService
{
    public UserClientService(HttpClient httpClient, JsonSerializerOptions jsonOptions) : base(httpClient, jsonOptions)
    {
    }

    public async Task<Result<UserDto>> GetByIdAsync(Guid userId)
    {
        try
        {
            var response = await _httpClient.GetAsync(ApiRoutes.Users.GetById.Replace("{id}", userId.ToString()));
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<UserDto>.FailureResult($"Failed to get user: {errorText}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<UserDto>>(content, _jsonOptions);

            return result ?? Result<UserDto>.FailureResult("Failed to deserialize response.");
        }
        catch (Exception ex)
        {
            return Result<UserDto>.FailureResult($"Error getting user: {ex.Message}");
        }
    }

    public async Task<Result<UserDto>> UpdateAsync(Guid userId, UpdateUserDto updateModel)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync(
                ApiRoutes.Users.Update.Replace("{id}", userId.ToString()), 
                updateModel);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<UserDto>.FailureResult($"Failed to update user: {errorText}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<UserDto>>(content, _jsonOptions);

            return result ?? Result<UserDto>.FailureResult("Failed to deserialize response.");
        }
        catch (Exception ex)
        {
            return Result<UserDto>.FailureResult($"Error updating user: {ex.Message}");
        }
    }

    public async Task<Result<UserDto>> UpdateRoleAsync(Guid userId, bool isAdmin)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync(
                $"api/users/{userId}/role",
                new { isAdmin });

            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<UserDto>.FailureResult($"Failed to update user role: {errorText}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<UserDto>>(content, _jsonOptions);

            return result ?? Result<UserDto>.FailureResult("Failed to deserialize response.");
        }
        catch (Exception ex)
        {
            return Result<UserDto>.FailureResult($"Error updating user role: {ex.Message}");
        }
    }

    public async Task<Result<bool>> AddAddressAsync(Guid userId, AddressDto address)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(
                ApiRoutes.Users.AddAddress.Replace("{userId}", userId.ToString()), 
                address);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<bool>.FailureResult($"Failed to add address: {errorText}");
            }

            return Result<bool>.SuccessResult(true);
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult($"Error adding address: {ex.Message}");
        }
    }

    public async Task<Result<bool>> RemoveAddressAsync(Guid userId, Guid addressId)
    {
        try
        {
            var response = await _httpClient.DeleteAsync(
                ApiRoutes.Users.RemoveAddress
                    .Replace("{userId}", userId.ToString())
                    .Replace("{addressId}", addressId.ToString()));
            
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<bool>.FailureResult($"Failed to remove address: {errorText}");
            }

            return Result<bool>.SuccessResult(true);
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult($"Error removing address: {ex.Message}");
        }
    }

    public async Task<Result<bool>> SetDefaultAddressAsync(Guid userId, Guid addressId)
    {
        try
        {
            var response = await _httpClient.PutAsync(
                ApiRoutes.Users.SetDefaultAddress
                    .Replace("{userId}", userId.ToString())
                    .Replace("{addressId}", addressId.ToString()), 
                null);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<bool>.FailureResult($"Failed to set default address: {errorText}");
            }

            return Result<bool>.SuccessResult(true);
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult($"Error setting default address: {ex.Message}");
        }
    }

    public async Task<Result<IEnumerable<UserDto>>> GetAllAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync(ApiRoutes.Users.GetAll);
            if (response.IsSuccessStatusCode)
            {
                var users = await response.Content.ReadFromJsonAsync<Result<IEnumerable<UserDto>>>(_jsonOptions);
                return Result<IEnumerable<UserDto>>.SuccessResult(users?.Data!);
            }
            return Result<IEnumerable<UserDto>>.FailureResult("فشل في جلب المستخدمين");
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<UserDto>>.FailureResult($"خطأ: {ex.Message}");
        }
    }

    public async Task<Result<UserDto>> CreateAsync(CreateUserDto createUserDto)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(ApiRoutes.Users.Create, createUserDto, _jsonOptions);
            if (response.IsSuccessStatusCode)
            {
                var user = await response.Content.ReadFromJsonAsync<UserDto>(_jsonOptions);
                return Result<UserDto>.SuccessResult(user!);
            }
            
            var errorContent = await response.Content.ReadAsStringAsync();
            return Result<UserDto>.FailureResult($"فشل في إنشاء المستخدم: {errorContent}");
        }
        catch (Exception ex)
        {
            return Result<UserDto>.FailureResult($"خطأ: {ex.Message}");
        }
    }

    public async Task<Result<bool>> DeleteAsync(Guid id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync(ApiRoutes.Users.Delete.Replace("{id}", id.ToString()));
            if (response.IsSuccessStatusCode)
            {
                return Result<bool>.SuccessResult(true);
            }
            return Result<bool>.FailureResult("فشل في حذف المستخدم");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult($"خطأ: {ex.Message}");
        }
    }

    public async Task<Result<bool>> ChangePasswordAsync(Guid userId, ChangePasswordDto changePasswordDto)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(ApiRoutes.Users.ChangePassword.Replace("{userId}", userId.ToString()), changePasswordDto);
            
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<Result<bool>>(_jsonOptions);
                return result;
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                var result = await response.Content.ReadFromJsonAsync<Result<bool>>(_jsonOptions);
                if (result is not null)
                {
                    return Result<bool>.FailureResult($"فشل في تغيير كلمة المرور: {result.Message}");
                }

                return Result<bool>.FailureResult($"فشل في تغيير كلمة المرور: {errorContent}");
            }
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult($"خطأ في تغيير كلمة المرور: {ex.Message}");
        }
    }

}