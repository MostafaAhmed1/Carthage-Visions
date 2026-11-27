using System.Security.Claims;
using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos.StorePaymentSettings;
using ECommerceApp.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class StoreSettingsController : ControllerBase
{
    private readonly IStorePaymentSettingsService _settingsService;
    private readonly ILogger<StoreSettingsController> _logger;

    public StoreSettingsController(
        IStorePaymentSettingsService settingsService,
        ILogger<StoreSettingsController> logger)
    {
        _settingsService = settingsService;
        _logger = logger;
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("owner/amwalpay")]
    public async Task<IActionResult> GetOwnerAmwalPay(CancellationToken cancellationToken)
    {
        try
        {
            var settings = await _settingsService.GetAsync(cancellationToken);
            return Ok(Result<StorePaymentSettingsDto>.SuccessResult(settings));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not load owner AmwalPay settings");
            return StatusCode(500, Result<StorePaymentSettingsDto>.FailureResult("تعذر تحميل إعدادات الدفع."));
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("owner/amwalpay")]
    public async Task<IActionResult> SaveOwnerAmwalPay(
        [FromBody] UpdateStorePaymentSettingsDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            var updatedBy = User.FindFirstValue(ClaimTypes.Name)
                            ?? User.FindFirstValue("sub")
                            ?? User.Identity?.Name;
            var settings = await _settingsService.SaveAsync(request, updatedBy, cancellationToken);
            return Ok(Result<StorePaymentSettingsDto>.SuccessResult(settings, "تم حفظ إعدادات الدفع بنجاح."));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(Result<StorePaymentSettingsDto>.FailureResult(ex.Message));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(Result<StorePaymentSettingsDto>.FailureResult(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not save owner AmwalPay settings");
            return StatusCode(500, Result<StorePaymentSettingsDto>.FailureResult("تعذر حفظ إعدادات الدفع."));
        }
    }
}
