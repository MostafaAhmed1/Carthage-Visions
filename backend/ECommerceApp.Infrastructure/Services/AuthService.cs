using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Dtos.Auth;
using ECommerceApp.Application.Interfaces;
using ECommerceApp.Application.Settings;
using ECommerceApp.Domain.Entities;
using ECommerceApp.Domain.Enums;
using ECommerceApp.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace ECommerceApp.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserService _userService;
        private readonly IPasswordHasher _passwordHasher;
        private readonly AuthSettings _authSettings;
        private readonly AdminBootstrapSettings _adminBootstrapSettings;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailService _emailService;

        public AuthService(
            IUserService userService,
            IPasswordHasher passwordHasher,
            AuthSettings authSettings,
            AdminBootstrapSettings adminBootstrapSettings,
            IUnitOfWork unitOfWork,
            IEmailService emailService)
        {
            _userService = userService;
            _passwordHasher = passwordHasher;
            _authSettings = authSettings;
            _adminBootstrapSettings = adminBootstrapSettings;
            _unitOfWork = unitOfWork;
            _emailService = emailService;
        }

        public async Task<Result<AuthResponseDto>> LoginAsync(LoginDto loginDto)
        {
            try
            {
                if (loginDto == null || string.IsNullOrWhiteSpace(loginDto.EmailOrPhone) || string.IsNullOrWhiteSpace(loginDto.Password))
                    return Result<AuthResponseDto>.FailureResult("البريد الإلكتروني وكلمة المرور مطلوبان");

                var userResult = await _userService.CheckExistanceEmailOrPhone(loginDto.EmailOrPhone);
                if (!userResult.Success || userResult.Data == null)
                {
                    return Result<AuthResponseDto>.FailureResult("بيانات الدخول غير صحيحة");
                }

                if (string.IsNullOrEmpty(userResult.Data?.PasswordHash))
                {
                    return Result<AuthResponseDto>.FailureResult("بيانات الدخول غير صحيحة");
                }

                if (!_passwordHasher.VerifyPassword(loginDto.Password, userResult.Data.PasswordHash))
                {
                    return Result<AuthResponseDto>.FailureResult("بيانات الدخول غير صحيحة");
                }

                var token = GenerateJwtToken(userResult.Data);
                var refreshToken = GenerateRefreshToken();
                
                // Add refresh token to user
                var addTokenResult = await _userService.AddRefreshTokenAsync(userResult.Data.Id, refreshToken, 
                    DateTime.UtcNow.AddDays(_authSettings.RefreshTokenExpirationInDays));

                if (!addTokenResult.Success)
                {
                    return Result<AuthResponseDto>.FailureResult($"حدث خطأ أثناء حفظ رمز التحديث\n{addTokenResult.Message}");
                }

                userResult.Data.PasswordHash = null;

                var authResponse = new AuthResponseDto
                {
                    Token = token,
                    RefreshToken = refreshToken,
                    Expiration = DateTime.UtcNow.AddMinutes(_authSettings.ExpirationInMinutes),
                    User = userResult.Data
                };

                return Result<AuthResponseDto>.SuccessResult(authResponse, "Login successful");
            }
            catch (Exception ex)
            {
                return Result<AuthResponseDto>.FailureResult($"Login error: {ex.Message}");
            }
        }

        public async Task<Result<AuthResponseDto>> RegisterAsync(CreateUserDto registerDto)
        {
            try
            {
                if (registerDto == null)
                    return Result<AuthResponseDto>.FailureResult("بيانات التسجيل مطلوبة");

                if (string.IsNullOrWhiteSpace(registerDto.Email) || string.IsNullOrWhiteSpace(registerDto.Password))
                    return Result<AuthResponseDto>.FailureResult("البريد الإلكتروني وكلمة المرور مطلوبان");

                // Create user
                var userResult = await _userService.CreateAsync(registerDto);
                if (!userResult.Success || userResult.Data == null)
                {
                    return Result<AuthResponseDto>.FailureResult($"فشل في إنشاء المستخدم: {userResult.Message}");
                }

                if (IsBootstrapAdmin(registerDto.Email))
                {
                    var user = await _unitOfWork.Users.GetByIdAsync(userResult.Data.Id);
                    if (user != null && user.Role != UserRole.Admin)
                    {
                        user.Role = UserRole.Admin;
                        await _unitOfWork.SaveChangesAsync();
                        userResult.Data.Role = UserRole.Admin;
                    }
                }

                registerDto.Password = userResult.Data.PasswordHash;

                // Generate tokens
                var token = GenerateJwtToken(userResult.Data);
                var refreshToken = GenerateRefreshToken();

                // Add refresh token to database
                var addTokenResult = await _userService.AddRefreshTokenAsync(userResult.Data.Id, refreshToken, 
                    DateTime.UtcNow.AddDays(_authSettings.RefreshTokenExpirationInDays));

                if (!addTokenResult.Success)
                {
                    return Result<AuthResponseDto>.FailureResult($"تم إنشاء المستخدم ولكن فشل في حفظ رمز التحديث: {addTokenResult.Message}");
                }

                userResult.Data.PasswordHash = null;

                var authResponse = new AuthResponseDto
                {
                    Token = token,
                    RefreshToken = refreshToken,
                    IssuedAt = DateTime.UtcNow,
                    Expiration = DateTime.UtcNow.AddMinutes(_authSettings.ExpirationInMinutes),
                    User = userResult.Data
                };

                return Result<AuthResponseDto>.SuccessResult(authResponse, "تم التسجيل بنجاح");
            }
            catch (Exception ex)
            {
                return Result<AuthResponseDto>.FailureResult($"خطأ في التسجيل: {ex.Message}");
            }
        }

        public async Task<Result<AuthResponseDto>> RefreshTokenAsync(string refreshToken)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(refreshToken))
                    return Result<AuthResponseDto>.FailureResult("رمز التحديث مطلوب");

                var userResult = await _userService.GetUserByRefreshTokenAsync(refreshToken);
                if (!userResult.Success || userResult.Data == null)
                {
                    return Result<AuthResponseDto>.FailureResult("رمز التحديث غير صالح");
                }

                var existingRefreshToken = userResult.Data.RefreshTokens?.FirstOrDefault(x => x.Token == refreshToken);
                if (existingRefreshToken == null || !existingRefreshToken.IsActive)
                {
                    return Result<AuthResponseDto>.FailureResult("رمز التحديث غير نشط أو منتهي الصلاحية");
                }

                // Revoke the current refresh token
                var updateTokenResult = await _userService.UpdateRefreshTokenAsync(new RefreshTokenDto
                {
                    Token = existingRefreshToken.Token,
                    IsUsed = true,
                    IsRevoked = false,
                    ExpiryDate = existingRefreshToken.ExpiryDate
                });

                if (!updateTokenResult.Success)
                {
                    return Result<AuthResponseDto>.FailureResult($"خطأ في تحديث رمز التحديث: {updateTokenResult.Message}");
                }

                // Generate new tokens
                var refreshTokenExpireDate = DateTime.UtcNow.AddDays(_authSettings.RefreshTokenExpirationInDays);
                var newRefreshToken = GenerateRefreshToken();
                var addNewTokenResult = await _userService.AddRefreshTokenAsync(
                    userResult.Data.Id,
                    newRefreshToken,
                    refreshTokenExpireDate
                    );

                if (!addNewTokenResult.Success)
                {
                    return Result<AuthResponseDto>.FailureResult($"خطأ في إنشاء رمز التحديث الجديد: {addNewTokenResult.Message}");
                }

                var token = GenerateJwtToken(userResult.Data);

                var authResponse = new AuthResponseDto
                {
                    Token = token,
                    RefreshToken = newRefreshToken,
                    Expiration = refreshTokenExpireDate,
                    User = userResult.Data
                };

                return Result<AuthResponseDto>.SuccessResult(authResponse, "تم تحديث الرمز المميز بنجاح");
            }
            catch (Exception ex)
            {
                return Result<AuthResponseDto>.FailureResult($"خطأ في تحديث الرمز المميز: {ex.Message}");
            }
        }

        public async Task<Result<bool>> RevokeTokenAsync(string refreshToken)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(refreshToken))
                    return Result<bool>.FailureResult("Refresh token is required");

                var userResult = await _userService.GetUserByRefreshTokenAsync(refreshToken);
                if (!userResult.Success || userResult.Data == null)
                {
                    return Result<bool>.FailureResult("Invalid refresh token");
                }

                var existingRefreshToken = userResult.Data.RefreshTokens?.FirstOrDefault(x => x.Token == refreshToken);
                if (existingRefreshToken == null)
                {
                    return Result<bool>.FailureResult("Refresh token not found");
                }

                var updateResult = await _userService.UpdateRefreshTokenAsync(new RefreshTokenDto
                {
                    Token = existingRefreshToken.Token,
                    IsUsed = existingRefreshToken.IsUsed,
                    IsRevoked = true,
                    ExpiryDate = existingRefreshToken.ExpiryDate
                });

                if (!updateResult.Success)
                {
                    return Result<bool>.FailureResult($"Error revoking refresh token: {updateResult.Message}");
                }

                return Result<bool>.SuccessResult(true, "Refresh token revoked successfully");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult($"Token revocation error: {ex.Message}");
            }
        }

        private bool IsBootstrapAdmin(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            var normalized = email.Trim().ToLowerInvariant();
            return (_adminBootstrapSettings.Emails ?? Array.Empty<string>())
                .Any(candidate => string.Equals(candidate?.Trim(), normalized, StringComparison.OrdinalIgnoreCase));
        }

        private string GenerateJwtToken(UserDto user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_authSettings.SecretKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _authSettings.Issuer,
                audience: _authSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_authSettings.ExpirationInMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        public async Task<Result<bool>> ForgotPasswordAsync(ForgotPasswordDto forgotPasswordDto)
        {
            try
            {
                var userResult = await _userService.GetByEmailAsync(forgotPasswordDto.Email);
                var user = userResult.Success ? userResult.Data : null;
                if (user == null)
                {
                    return Result<bool>.FailureResult("المستخدم غير موجود");
                }

                // إنشاء كود إعادة تعيين مكون من 6 أرقام
                var resetCode = new Random().Next(100000, 999999).ToString();
                
                // إنشاء رابط إعادة تعيين
                var resetToken = Guid.NewGuid().ToString();

                // إلغاء جميع الرموز السابقة للمستخدم
                await _unitOfWork.PasswordResetTokens.RevokeAllUserTokensAsync(user.Id);

                // حفظ الرمز والرابط في قاعدة البيانات
                var passwordResetToken = new PasswordResetToken
                {
                    UserId = user.Id,
                    ResetCode = resetCode, // سنحفظ الكود مباشرة بدون تشفير للمقارنة
                    Token = resetToken,
                    ExpiryDate = DateTime.UtcNow.AddMinutes(15), // صالح لمدة 15 دقيقة
                    IsUsed = false,
                    CreatedAt = DateTime.UtcNow
                };

                await _unitOfWork.PasswordResetTokens.AddAsync(passwordResetToken);
                await _unitOfWork.SaveChangesAsync();

                // إرسال البريد الإلكتروني مع الكود والرابط
                await _emailService.SendPasswordResetWithCodeEmailAsync(forgotPasswordDto.Email, user.FirstName, resetCode, resetToken);

                return Result<bool>.SuccessResult(true, "تم إرسال رابط إعادة تعيين كلمة المرور إلى بريدك الإلكتروني");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult($"حدث خطأ: {ex.Message}");
            }
        }

        public async Task<Result<bool>> VerifyResetCodeAsync(VerifyResetCodeDto verifyResetCodeDto)
        {
            try
            {
                var userResult = await _userService.GetByEmailAsync(verifyResetCodeDto.Email);
                var user = userResult.Success ? userResult.Data : null;
                if (user == null)
                {
                    return Result<bool>.FailureResult("المستخدم غير موجود");
                }

                var resetToken = await _unitOfWork.PasswordResetTokens
                    .GetByResetCodeAsync(verifyResetCodeDto.Email, verifyResetCodeDto.ResetCode);

                if (resetToken == null || !resetToken.IsActive)
                {
                    return Result<bool>.FailureResult("الكود غير صالح أو منتهي الصلاحية");
                }

                return Result<bool>.SuccessResult(true, "تم التحقق من الكود بنجاح");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult($"حدث خطأ: {ex.Message}");
            }
        }

        public async Task<Result<bool>> ResetPasswordAsync(ResetPasswordDto resetPasswordDto)
        {
            try
            {
                var userResult = await _userService.GetByEmailAsync(resetPasswordDto.Email);
                var user = userResult.Success ? userResult.Data : null;
                if (user == null)
                {
                    return Result<bool>.FailureResult("المستخدم غير موجود");
                }

                var resetToken = await _unitOfWork.PasswordResetTokens
                    .GetByResetCodeAsync(resetPasswordDto.Email, resetPasswordDto.ResetCode);

                if (resetToken == null || !resetToken.IsActive)
                {
                    return Result<bool>.FailureResult("الكود غير صالح أو منتهي الصلاحية");
                }

                // تحديث كلمة المرور
                var updatePasswordDto = new ChangePasswordDto
                {
                    NewPassword = resetPasswordDto.NewPassword,
                    ConfirmNewPassword = resetPasswordDto.ConfirmNewPassword
                };
                
                var updateResult = await _userService.ChangePasswordAsync(user.Id, updatePasswordDto);
                if (!updateResult.Success)
                {
                    return Result<bool>.FailureResult($"فشل في تحديث كلمة المرور: {updateResult.Message}");
                }

                // تعيين الرمز كمستخدم
                resetToken.IsUsed = true;
                resetToken.UsedAt = DateTime.UtcNow;
                await _unitOfWork.PasswordResetTokens.UpdateAsync(resetToken);
                await _unitOfWork.SaveChangesAsync();

                return Result<bool>.SuccessResult(true, "تم إعادة تعيين كلمة المرور بنجاح");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult($"حدث خطأ: {ex.Message}");
            }
        }

        public async Task<Result<bool>> ResetPasswordWithTokenAsync(ResetPasswordWithTokenDto resetPasswordWithTokenDto)
        {
            try
            {
                var resetToken = await _unitOfWork.PasswordResetTokens
                    .GetByTokenAsync(resetPasswordWithTokenDto.ResetToken);

                if (resetToken == null || !resetToken.IsActive)
                {
                    return Result<bool>.FailureResult("الرابط غير صالح أو منتهي الصلاحية");
                }

                var userResult = await _userService.GetByIdAsync(resetToken.UserId);
                if (!userResult.Success || userResult.Data == null)
                {
                    return Result<bool>.FailureResult("المستخدم غير موجود");
                }

                // تحديث كلمة المرور - سنحتاج لإضافة طريقة تحديث كلمة المرور
                var updatePasswordDto = new ChangePasswordDto
                {
                    NewPassword = resetPasswordWithTokenDto.NewPassword,
                    ConfirmNewPassword = resetPasswordWithTokenDto.ConfirmNewPassword
                };
                
                var updateResult = await _userService.ChangePasswordAsync(userResult.Data.Id, updatePasswordDto);
                if (!updateResult.Success)
                {
                    return Result<bool>.FailureResult($"فشل في تحديث كلمة المرور: {updateResult.Message}");
                }

                // تعيين الرمز كمستخدم
                resetToken.IsUsed = true;
                resetToken.UsedAt = DateTime.UtcNow;
                await _unitOfWork.PasswordResetTokens.UpdateAsync(resetToken);
                await _unitOfWork.SaveChangesAsync();

                return Result<bool>.SuccessResult(true, "تم إعادة تعيين كلمة المرور بنجاح");
            }
            catch (Exception ex)
            {
                return Result<bool>.FailureResult($"حدث خطأ: {ex.Message}");
            }
        }
    }
}