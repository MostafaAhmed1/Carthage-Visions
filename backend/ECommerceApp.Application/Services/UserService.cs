using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Dtos.Auth;
using ECommerceApp.Application.Interfaces;
using ECommerceApp.Application.Settings;
using ECommerceApp.Domain.Entities;
using ECommerceApp.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace ECommerceApp.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IEmailService _emailService;
        private readonly ILogger<UserService> _logger;

        public UserService(IUnitOfWork unitOfWork, IPasswordHasher passwordHasher, IEmailService emailService, ILogger<UserService> logger)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _emailService = emailService;
            _logger = logger;
        }

        public async Task<Result<UserDto>> GetByIdAsync(Guid id)
        {
            try
            {
                var user = await _unitOfWork.Users.GetUserWithAddressesAsync(id);
                if (user == null)
                    return Result<UserDto>.FailureResult("المستخدم غير موجود");

                var refreshTokens = await _unitOfWork.Users.GetUserRefreshTokensAsync(id);
                if (refreshTokens != null)
                {
                    user.RefreshTokens = refreshTokens.ToList();
                }

                user.PasswordHash = null;

                return Result<UserDto>.SuccessResult(MapToDto(user), "تم العثور على المستخدم بنجاح");
            }
            catch (Exception ex)
            {
                return Result<UserDto>.FailureResult($"خطأ في استرجاع المستخدم: {ex.Message}");
            }
        }

        public async Task<Result<UserDto>> CheckExistanceEmailOrPhone(string phoneOrEmail)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(phoneOrEmail))
                    return Result<UserDto>.FailureResult("البريد الإلكتروني او الهاتف مطلوب");

                var user = await _unitOfWork.Users.CheckExistanceEmailOrPhone(phoneOrEmail, phoneOrEmail);
                if (user == null)
                    return Result<UserDto>.FailureResult("المستخدم غير موجود");

                return Result<UserDto>.SuccessResult(MapToDto(user), "تم العثور على المستخدم بنجاح");
            }
            catch (Exception ex)
            {
                return Result<UserDto>.FailureResult($"خطأ في استرجاع المستخدم: {ex.Message}");
            }
        }

        public async Task<Result<UserDto>> GetByEmailAsync(string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                    return Result<UserDto>.FailureResult("البريد الإلكتروني مطلوب");

                var user = await _unitOfWork.Users.GetUserByEmailAsync(email);
                if (user == null)
                    return Result<UserDto>.FailureResult("المستخدم غير موجود");

                return Result<UserDto>.SuccessResult(MapToDto(user), "تم العثور على المستخدم بنجاح");
            }
            catch (Exception ex)
            {
                return Result<UserDto>.FailureResult($"خطأ في استرجاع المستخدم: {ex.Message}");
            }
        }

        public async Task<Result<IEnumerable<UserDto>>> GetAllAsync()
        {
            try
            {
                var users = await _unitOfWork.Users.GetAllAsync();
                var userDtos = users.Select(MapToDto);
                return Result<IEnumerable<UserDto>>.SuccessResult(userDtos.ToList(), "تم استرجاع جميع المستخدمين بنجاح");
            }
            catch (Exception ex)
            {
                return Result<IEnumerable<UserDto>>.FailureResult($"خطأ في استرجاع المستخدمين: {ex.Message}");
            }
        }

        public async Task<Result<UserDto>> CreateAsync(CreateUserDto createUserDto)
        {
            try
            {
                if (createUserDto == null)
                    return Result<UserDto>.FailureResult("بيانات المستخدم مطلوبة");

                // التحقق من وجود المستخدم مسبقاً
                var existingUser = await _unitOfWork.Users
                    .CheckExistanceEmailOrPhone(createUserDto.Email, createUserDto.PhoneNumber);
                if (existingUser != null)
                    return Result<UserDto>.FailureResult("بيانات التسجيل مستخدمه مسبقاً");

                var user = new User
                {
                    FirstName = createUserDto.FirstName,
                    Email = createUserDto.Email,
                    PhoneNumber = createUserDto.PhoneNumber,
                    PasswordHash = _passwordHasher.HashPassword(createUserDto.Password),
                    Role = Domain.Enums.UserRole.Customer,
                };

                await _unitOfWork.Users.AddAsync(user);
                await _unitOfWork.SaveChangesAsync();

                // إرسال بريد الترحيب للمستخدم الجديد
                try
                {
                    await _emailService.SendWelcomeEmailAsync(user.Email, user.FirstName);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to send welcome email to user {Email}", user.Email);
                }

                return Result<UserDto>.SuccessResult(MapToDto(user), "تم إنشاء المستخدم بنجاح");
            }
            catch (Exception ex)
            {
                return Result<UserDto>.FailureResult($"خطأ في إنشاء المستخدم: {ex.Message}");
            }
        }

        public async Task<Result<UserDto>> UpdateAsync(Guid id, UpdateUserDto updateUserDto)
        {
            try
            {
                if (updateUserDto == null)
                    return Result<UserDto>.FailureResult("بيانات التحديث مطلوبة");

                var user = await _unitOfWork.Users.GetByIdAsync(id);
                if (user == null)
                    return Result<UserDto>.FailureResult("المستخدم غير موجود");

                user.FirstName = updateUserDto.FirstName;
                user.PhoneNumber = updateUserDto.PhoneNumber;
                // Role changes are intentionally excluded here; use the admin-only role endpoint.

                await _unitOfWork.SaveChangesAsync();

                return Result<UserDto>.SuccessResult(MapToDto(user), "تم تحديث المستخدم بنجاح");
            }
            catch (Exception ex)
            {
                return Result<UserDto>.FailureResult($"خطأ في تحديث المستخدم: {ex.Message}");
            }
        }

        public async Task<Result<UserDto>> UpdateRoleAsync(Guid id, bool isAdmin)
        {
            try
            {
                var user = await _unitOfWork.Users.GetByIdAsync(id);
                if (user == null)
                    return Result<UserDto>.FailureResult("المستخدم غير موجود");

                user.Role = isAdmin ? Domain.Enums.UserRole.Admin : Domain.Enums.UserRole.Customer;
                await _unitOfWork.SaveChangesAsync();

                return Result<UserDto>.SuccessResult(MapToDto(user), "تم تحديث دور المستخدم بنجاح");
            }
            catch (Exception ex)
            {
                return Result<UserDto>.FailureResult($"خطأ في تحديث دور المستخدم: {ex.Message}");
            }
        }

        public async Task<Result<bool>> DeleteAsync(Guid id)
        {
            try
            {
                var user = await _unitOfWork.Users.GetByIdAsync(id);
                if (user == null)
                    return Result<bool>.FailureResult("المستخدم غير موجود");

                // التحقق من وجود عناوين للمستخدم قبل الحذف
                //if (user.Addresses.Any())
                //{
                //await _unitOfWork.Addresses.DeleteRangeAsync(user.Addresses);
                //}

                _unitOfWork.Users.DeleteAsync(user);
                await _unitOfWork.SaveChangesAsync();

                return Result<bool>.SuccessResult(true, "تم حذف المستخدم بنجاح");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult($"خطأ في حذف المستخدم: {ex.Message}");
            }
        }

        public async Task<Result<UserDto>> AddAddressAsync(Guid userId, AddressDto addressDto)
        {
            try
            {
                if (addressDto == null)
                    return Result<UserDto>.FailureResult("بيانات العنوان مطلوبة");

                var user = await _unitOfWork.Users.GetUserWithAddressesAsync(userId);
                if (user == null)
                    return Result<UserDto>.FailureResult("المستخدم غير موجود");

                var address = new Address
                {
                    Street = addressDto.Street,
                    City = addressDto.City,
                    Governorate = addressDto.Governorate,
                    Description = addressDto.Description,
                    Phone = addressDto.Phone,
                    Country = addressDto.Country,
                    PostalCode = addressDto.PostalCode,
                    IsDefault = addressDto.IsDefault,
                    UserId = userId
                };

                user.Addresses.Add(address);
                await _unitOfWork.SaveChangesAsync();

                if (address.IsDefault)
                {
                    var defaultAddress = await SetDefaultAddressAsync(userId, address.Id);
                    if (!defaultAddress.Success)
                    {
                        return Result<UserDto>.FailureResult(defaultAddress.Message);
                    }
                }

                return Result<UserDto>.SuccessResult(MapToDto(user), "تم إضافة العنوان بنجاح");
            }
            catch (Exception ex)
            {
                return Result<UserDto>.FailureResult($"خطأ في إضافة العنوان: {ex.Message}");
            }
        }

        public async Task<Result<UserDto>> UpdateAddressAsync(Guid userId, Guid addressId, AddressDto addressDto)
        {
            try
            {
                if (addressDto == null)
                    return Result<UserDto>.FailureResult("بيانات العنوان مطلوبة");

                var user = await _unitOfWork.Users.GetUserWithAddressesAsync(userId);
                if (user == null)
                    return Result<UserDto>.FailureResult("المستخدم غير موجود");

                var address = user.Addresses.FirstOrDefault(a => a.Id == addressId);
                if (address == null)
                    return Result<UserDto>.FailureResult("العنوان غير موجود");

                address.Street = addressDto.Street;
                address.City = addressDto.City;
                address.Governorate = addressDto.Governorate;
                address.Description = addressDto.Description;
                address.Phone = addressDto.Phone;
                address.Country = addressDto.Country;
                address.PostalCode = addressDto.PostalCode;
                address.IsDefault = addressDto.IsDefault;

                await _unitOfWork.SaveChangesAsync();

                if (address.IsDefault)
                {
                    var defaultResult = await SetDefaultAddressAsync(userId, addressId);
                    if (!defaultResult.Success)
                        return Result<UserDto>.FailureResult(defaultResult.Message);
                }

                return Result<UserDto>.SuccessResult(MapToDto(user), "تم تحديث العنوان بنجاح");
            }
            catch (Exception ex)
            {
                return Result<UserDto>.FailureResult($"خطأ في تحديث العنوان: {ex.Message}");
            }
        }

        public async Task<Result<bool>> RemoveAddressAsync(Guid userId, Guid addressId)
        {
            try
            {
                var user = await _unitOfWork.Users.GetUserWithAddressesAsync(userId);
                if (user == null)
                    return Result<bool>.FailureResult("المستخدم غير موجود");

                var address = user.Addresses.FirstOrDefault(a => a.Id == addressId);
                if (address == null)
                    return Result<bool>.FailureResult("العنوان غير موجود");

                user.Addresses.Remove(address);
                await _unitOfWork.SaveChangesAsync();

                return Result<bool>.SuccessResult(true, "تم حذف العنوان بنجاح");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult($"خطأ في حذف العنوان: {ex.Message}");
            }
        }

        public async Task<Result<bool>> SetDefaultAddressAsync(Guid userId, Guid addressId)
        {
            try
            {
                var user = await _unitOfWork.Users.GetUserWithAddressesAsync(userId);
                if (user == null)
                    return Result<bool>.FailureResult("المستخدم غير موجود");

                var targetAddress = user.Addresses.FirstOrDefault(a => a.Id == addressId);
                if (targetAddress == null)
                    return Result<bool>.FailureResult("العنوان غير موجود");

                foreach (var address in user.Addresses)
                {
                    address.IsDefault = address.Id == addressId;
                }

                await _unitOfWork.SaveChangesAsync();
                return Result<bool>.SuccessResult(true, "تم تعيين العنوان الافتراضي بنجاح");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult($"خطأ في تعيين العنوان الافتراضي: {ex.Message}");
            }
        }

        public async Task<Result<UserDto>> GetUserByRefreshTokenAsync(string refreshToken)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(refreshToken))
                    return Result<UserDto>.FailureResult("رمز التحديث مطلوب");

                var user = await _unitOfWork.Users.GetUserByRefreshTokenAsync(refreshToken);
                if (user == null)
                    return Result<UserDto>.FailureResult("رمز التحديث غير صالح");

                return Result<UserDto>.SuccessResult(MapToDto(user), "تم العثور على المستخدم بنجاح");
            }
            catch (Exception ex)
            {
                return Result<UserDto>.FailureResult($"خطأ في استرجاع المستخدم: {ex.Message}");
            }
        }

        public async Task<Result<bool>> AddRefreshTokenAsync(Guid userId, string token, DateTime expiryDate)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(token))
                    return Result<bool>.FailureResult("رمز التحديث مطلوب");

                var refreshToken = new RefreshToken
                {
                    Token = token,
                    ExpiryDate = expiryDate,
                    IsRevoked = false,
                    IsUsed = false,
                    UserId = userId
                };

                await _unitOfWork.Users.AddRefreshTokenAsync(refreshToken);
                await _unitOfWork.SaveChangesAsync();

                return Result<bool>.SuccessResult(true, "تم إضافة رمز التحديث بنجاح");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult($"خطأ في إضافة رمز التحديث: {ex.Message}");
            }
        }

        public async Task<Result<bool>> UpdateRefreshTokenAsync(RefreshTokenDto refreshTokenDto)
        {
            try
            {
                if (refreshTokenDto == null || string.IsNullOrWhiteSpace(refreshTokenDto.Token))
                    return Result<bool>.FailureResult("بيانات رمز التحديث مطلوبة");

                var refreshToken = await _unitOfWork.Users.GetRefreshTokenAsync(refreshTokenDto.Token);
                if (refreshToken == null)
                    return Result<bool>.FailureResult("رمز التحديث غير موجود");

                refreshToken.IsUsed = refreshTokenDto.IsUsed;
                refreshToken.IsRevoked = refreshTokenDto.IsRevoked;
                refreshToken.ExpiryDate = refreshTokenDto.ExpiryDate;

                await _unitOfWork.SaveChangesAsync();

                return Result<bool>.SuccessResult(true, "تم تحديث رمز التحديث بنجاح");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult($"خطأ في تحديث رمز التحديث: {ex.Message}");
            }
        }

        private static UserDto MapToDto(User user)
        {
            if (user == null) return null;

            return new UserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                PasswordHash = user.PasswordHash,
                Role = user.Role,
                Addresses = user.Addresses?.Select(a => new AddressDto
                {
                    Id = a.Id,
                    Street = a.Street,
                    City = a.City,
                    Governorate = a.Governorate,
                    Description = a.Description,
                    Phone = a.Phone,
                    Country = a.Country,
                    PostalCode = a.PostalCode,
                    IsDefault = a.IsDefault
                }).ToList(),
                RefreshTokens = user.RefreshTokens?.Select(rt => new RefreshTokenDto
                {
                    Token = rt.Token,
                    ExpiryDate = rt.ExpiryDate,
                    IsUsed = rt.IsUsed,
                    IsRevoked = rt.IsRevoked
                }).ToList(),
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };
        }
        
        public async Task<Result<bool>> ChangePasswordAsync(Guid userId, ChangePasswordDto changePasswordDto)
        {
            try
            {
                if (changePasswordDto == null)
                    return Result<bool>.FailureResult("بيانات تغيير كلمة المرور مطلوبة");

                var user = await _unitOfWork.Users.GetByIdAsync(userId);
                if (user == null)
                    return Result<bool>.FailureResult("المستخدم غير موجود");

                // التحقق من كلمة المرور الحالية
                if (changePasswordDto.CurrentPassword != null) //<--- current pass is null ? means forget password
                {
                    if (!_passwordHasher.VerifyPassword(changePasswordDto.CurrentPassword, user.PasswordHash))
                        return Result<bool>.FailureResult("كلمة المرور الحالية غير صحيحة");
                }

                // تحديث كلمة المرور
                user.PasswordHash = _passwordHasher.HashPassword(changePasswordDto.NewPassword);
                await _unitOfWork.SaveChangesAsync();

                // إرسال بريد تأكيد تغيير كلمة المرور
                try
                {
                    await _emailService.SendPasswordChangedConfirmationEmailAsync(user.Email, user.FirstName);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to send password change confirmation email to user {Email}", user.Email);
                }

                return Result<bool>.SuccessResult(true, "تم تغيير كلمة المرور بنجاح");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult($"خطأ في تغيير كلمة المرور: {ex.Message}");
            }
        }
    }
}
