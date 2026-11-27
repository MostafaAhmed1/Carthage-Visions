using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Settings;
using ECommerceApp.WebSite.Helpers;
using System.Globalization;
using Microsoft.AspNetCore.Components.Forms;
using System.Text;
using System.Text.Json;

namespace ECommerceApp.WebSite.Services.Payments;

public class DirectTransferClientService : BaseClientService, IDirectTransferClientService
{
    public DirectTransferClientService(HttpClient httpClient, JsonSerializerOptions jsonOptions) : base(httpClient, jsonOptions)
    {
    }

    public async Task<Result<DirectTransferProofDto>> SubmitProofAsync(CreateDirectTransferProofDto dto, CreateImageDto proofImage)
    {
        try
        {
            using var content = new MultipartFormDataContent();

            // بيانات النموذج
            content.Add(new StringContent(dto.OrderId.ToString()), "OrderId");
            content.Add(new StringContent(dto.WalletId.ToString()), "WalletId");
            content.Add(new StringContent(dto.Amount.ToString("G", CultureInfo.InvariantCulture)), "Amount");
            content.Add(new StringContent(dto.CustomerNotes ?? ""), "CustomerNotes");

            // الصورة
            if (proofImage != null)
            {
                var imageContent = new ByteArrayContent(proofImage.FileContent);
                imageContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(proofImage.ContentType ?? "image/jpeg");
                content.Add(imageContent, "proofImage", proofImage.FileName ?? "proof.jpg");
            }

            var response = await _httpClient.PostAsync(ApiRoutes.DirectTransfer.Submit, content);

            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<DirectTransferProofDto>.FailureResult($"خطأ في إرسال إثبات التحويل: {errorText}");
            }

            var jsonResponse = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<DirectTransferProofDto>>(jsonResponse, _jsonOptions);

            return result ?? Result<DirectTransferProofDto>.FailureResult("فشل في تحليل الاستجابة");
        }
        catch (Exception ex)
        {
            return Result<DirectTransferProofDto>.FailureResult($"خطأ في إرسال إثبات التحويل: {ex.Message}");
        }
    }

    public async Task<Result<DirectTransferProofDto>> GetProofByOrderIdAsync(Guid orderId)
    {
        try
        {
            var response = await _httpClient.GetAsync(
                ApiRoutes.DirectTransfer.GetByOrderId.Replace("{orderId}", orderId.ToString()));
            
            if (!response.IsSuccessStatusCode)
            {
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    return Result<DirectTransferProofDto>.FailureResult("لم يتم العثور على إثبات التحويل");
                    
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<DirectTransferProofDto>.FailureResult($"خطأ في جلب إثبات التحويل: {errorText}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<DirectTransferProofDto>>(content, _jsonOptions);
            
            return result ?? Result<DirectTransferProofDto>.FailureResult("فشل في تحليل الاستجابة");
        }
        catch (Exception ex)
        {
            return Result<DirectTransferProofDto>.FailureResult($"خطأ في جلب إثبات التحويل: {ex.Message}");
        }
    }

    public async Task<Result<List<DirectTransferProofDto>>> GetPendingProofsAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync(ApiRoutes.DirectTransfer.GetPending);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<List<DirectTransferProofDto>>.FailureResult($"خطأ في جلب الإثباتات الدفع المعلقة: {errorText}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<List<DirectTransferProofDto>>>(content, _jsonOptions);
            
            return result ?? Result<List<DirectTransferProofDto>>.FailureResult("فشل في تحليل الاستجابة");
        }
        catch (Exception ex)
        {
            return Result<List<DirectTransferProofDto>>.FailureResult($"خطأ في جلب الإثباتات المعلقة: {ex.Message}");
        }
    }

    public async Task<Result<DirectTransferProofDto>> VerifyProofAsync(Guid proofId, bool isApproved, string? adminNotes = null)
    {
        try
        {
            var request = new
            {
                ProofId = proofId,
                IsApproved = isApproved,
                AdminNotes = adminNotes
            };

            var json = JsonSerializer.Serialize(request, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync(ApiRoutes.DirectTransfer.Verify, content);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<DirectTransferProofDto>.FailureResult($"خطأ في التحقق من إثبات التحويل: {errorText}");
            }

            var jsonResponse = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<DirectTransferProofDto>>(jsonResponse, _jsonOptions);
            
            return result ?? Result<DirectTransferProofDto>.FailureResult("فشل في تحليل الاستجابة");
        }
        catch (Exception ex)
        {
            return Result<DirectTransferProofDto>.FailureResult($"خطأ في التحقق من إثبات التحويل: {ex.Message}");
        }
    }

    public async Task<Result<List<WalletAddressDto>>> GetActiveWalletAddressesAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync(ApiRoutes.DirectTransfer.GetActiveWallets);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<List<WalletAddressDto>>.FailureResult($"خطأ في جلب عناوين المحافظ: {errorText}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<List<WalletAddressDto>>>(content, _jsonOptions);
            
            return result ?? Result<List<WalletAddressDto>>.FailureResult("فشل في تحليل الاستجابة");
        }
        catch (Exception ex)
        {
            return Result<List<WalletAddressDto>>.FailureResult($"خطأ في جلب جميع عناوين المحافظ: {ex.Message}");
        }
    }

    public async Task<Result<List<WalletAddressDto>>> GetAllWalletAddressesAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync(ApiRoutes.DirectTransfer.GetAllWallets);

            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<List<WalletAddressDto>>.FailureResult($"خطأ في جلب عناوين المحافظ: {errorText}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<List<WalletAddressDto>>>(content, _jsonOptions);

            return result ?? Result<List<WalletAddressDto>>.FailureResult("فشل في تحليل الاستجابة");
        }
        catch (Exception ex)
        {
            return Result<List<WalletAddressDto>>.FailureResult($"خطأ في جلب جميع عناوين المحافظ: {ex.Message}");
        }
    }

    public async Task<Result<WalletAddressDto>> CreateWalletAddressAsync(CreateWalletAddressDto dto)
    {
        try
        {
            var json = JsonSerializer.Serialize(dto, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync(ApiRoutes.DirectTransfer.CreateWallet, content);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<WalletAddressDto>.FailureResult($"خطأ في إنشاء المحفظة: {errorText}");
            }

            var jsonResponse = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<WalletAddressDto>>(jsonResponse, _jsonOptions);
            
            return result ?? Result<WalletAddressDto>.FailureResult("فشل في تحليل الاستجابة");
        }
        catch (Exception ex)
        {
            return Result<WalletAddressDto>.FailureResult($"خطأ في إنشاء المحفظة: {ex.Message}");
        }
    }

    public async Task<Result<WalletAddressDto>> UpdateWalletAddressAsync(UpdateWalletAddressDto dto)
    {
        try
        {
            var json = JsonSerializer.Serialize(dto, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PutAsync(ApiRoutes.DirectTransfer.UpdateWallet, content);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<WalletAddressDto>.FailureResult($"خطأ في تحديث المحفظة: {errorText}");
            }

            var jsonResponse = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<WalletAddressDto>>(jsonResponse, _jsonOptions);
            
            return result ?? Result<WalletAddressDto>.FailureResult("فشل في تحليل الاستجابة");
        }
        catch (Exception ex)
        {
            return Result<WalletAddressDto>.FailureResult($"خطأ في تحديث المحفظة: {ex.Message}");
        }
    }

    public async Task<Result<bool>> DeleteWalletAddressAsync(Guid id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync(
                ApiRoutes.DirectTransfer.DeleteWallet.Replace("{id}", id.ToString()));
            
            if (!response.IsSuccessStatusCode)
            {
                var errorText = await response.Content.ReadAsStringAsync();
                return Result<bool>.FailureResult($"خطأ في حذف المحفظة: {errorText}");
            }

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<Result<bool>>(content, _jsonOptions);
            
            return result ?? Result<bool>.FailureResult("فشل في تحليل الاستجابة");
        }
        catch (Exception ex)
        {
            return Result<bool>.FailureResult($"خطأ في حذف المحفظة: {ex.Message}");
        }
    }

}