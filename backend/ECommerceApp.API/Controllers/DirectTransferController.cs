using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Interfaces;
using ECommerceApp.Application.Settings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerceApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DirectTransferController : ControllerBase
{
    private readonly IDirectTransferService _directTransferService;

    public DirectTransferController(IDirectTransferService directTransferService)
    {
        _directTransferService = directTransferService;
    }

    [HttpPost("submit")]
    [Authorize]
    public async Task<ActionResult<Result<DirectTransferProofDto>>> SubmitProof([FromForm] CreateDirectTransferProofDto dto, IFormFile proofImage)
    {
        try
        {
            byte[] imageBytes = null;
            if (proofImage != null && proofImage.Length > 0)
            {
                using var memoryStream = new MemoryStream();
                await proofImage.CopyToAsync(memoryStream);
                imageBytes = memoryStream.ToArray();
            }

            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            dto.UserId = userId;

            dto.ImageFile = new CreateImageDto()
            {
                FileName = proofImage?.FileName,
                ContentType = proofImage?.ContentType,
                FileContent = imageBytes
            };

            var result = await _directTransferService.SubmitProofAsync(dto);
            return Ok(Result<DirectTransferProofDto>.SuccessResult(result, "تم إرسال إثبات التحويل بنجاح"));
        }
        catch (Exception ex)
        {
            return Ok(Result<DirectTransferProofDto>.FailureResult($"خطأ في إرسال إثبات التحويل: {ex.Message}"));
        }
    }

    [HttpGet("order/{orderId}")]
    [Authorize]
    public async Task<ActionResult<Result<DirectTransferProofDto>>> GetProofByOrderId(Guid orderId)
    {
        try
        {
            var result = await _directTransferService.GetProofByOrderIdAsync(orderId);
            if (result == null)
                return Ok(Result<DirectTransferProofDto>.FailureResult("لم يتم العثور على إثبات التحويل"));
                
            return Ok(Result<DirectTransferProofDto>.SuccessResult(result));
        }
        catch (Exception ex)
        {
            return Ok(Result<DirectTransferProofDto>.FailureResult($"خطأ في جلب إثبات التحويل: {ex.Message}"));
        }
    }

    [HttpGet("pending")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Result<List<DirectTransferProofDto>>>> GetPendingProofs()
    {
        try
        {
            var result = await _directTransferService.GetPendingProofsAsync();
            return Ok(Result<List<DirectTransferProofDto>>.SuccessResult(result));
        }
        catch (Exception ex)
        {
            return Ok(Result<List<DirectTransferProofDto>>.FailureResult($"خطأ في جلب الإثباتات المعلقة: {ex.Message}"));
        }
    }

    [HttpPost("verify")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Result<DirectTransferProofDto>>> VerifyProof([FromBody] VerifyProofRequest request)
    {
        try
        {
            var result = await _directTransferService.VerifyProofAsync(request.ProofId, request.IsApproved, request.AdminNotes);
            return Ok(Result<DirectTransferProofDto>.SuccessResult(result, "تم التحقق من إثبات التحويل بنجاح"));
        }
        catch (Exception ex)
        {
            return Ok(Result<DirectTransferProofDto>.FailureResult($"خطأ في التحقق من إثبات التحويل: {ex.Message}"));
        }
    }

    [HttpGet("wallets/active")]
    public async Task<ActionResult<Result<List<WalletAddressDto>>>> GetActiveWalletAddresses()
    {
        try
        {
            var result = await _directTransferService.GetActiveWalletAddressesAsync();
            return Ok(Result<List<WalletAddressDto>>.SuccessResult(result));
        }
        catch (Exception ex)
        {
            return Ok(Result<List<WalletAddressDto>>.FailureResult($"خطأ في جلب عناوين المحافظ: {ex.Message}"));
        }
    }

    [HttpGet("wallets/all")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Result<List<WalletAddressDto>>>> GetAllWalletAddresses()
    {
        try
        {
            var result = await _directTransferService.GetAllWalletAddressesAsync();
            return Ok(Result<List<WalletAddressDto>>.SuccessResult(result));
        }
        catch (Exception ex)
        {
            return Ok(Result<List<WalletAddressDto>>.FailureResult($"خطأ في جلب جميع عناوين المحافظ: {ex.Message}"));
        }
    }

    [HttpPost("wallets")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Result<WalletAddressDto>>> CreateWalletAddress([FromBody] CreateWalletAddressDto dto)
    {
        try
        {
            var result = await _directTransferService.CreateWalletAddressAsync(dto);
            return Ok(Result<WalletAddressDto>.SuccessResult(result, "تم إنشاء المحفظة بنجاح"));
        }
        catch (Exception ex)
        {
            return Ok(Result<WalletAddressDto>.FailureResult($"خطأ في إنشاء المحفظة: {ex.Message}"));
        }
    }

    [HttpPut("wallets")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Result<WalletAddressDto>>> UpdateWalletAddress([FromBody] UpdateWalletAddressDto dto)
    {
        try
        {
            var result = await _directTransferService.UpdateWalletAddressAsync(dto);
            return Ok(Result<WalletAddressDto>.SuccessResult(result, "تم تحديث المحفظة بنجاح"));
        }
        catch (Exception ex)
        {
            return Ok(Result<WalletAddressDto>.FailureResult($"خطأ في تحديث المحفظة: {ex.Message}"));
        }
    }

    [HttpDelete("wallets/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Result<bool>>> DeleteWalletAddress(Guid id)
    {
        try
        {
            var result = await _directTransferService.DeleteWalletAddressAsync(id);
            if (result)
                return Ok(Result<bool>.SuccessResult(true, "تم حذف المحفظة بنجاح"));
            else
                return Ok(Result<bool>.FailureResult("المحفظة غير موجودة"));
        }
        catch (Exception ex)
        {
            return Ok(Result<bool>.FailureResult($"خطأ في حذف المحفظة: {ex.Message}"));
        }
    }
}

public class VerifyProofRequest
{
    public Guid ProofId { get; set; }
    public bool IsApproved { get; set; }
    public string? AdminNotes { get; set; }
}