using System.Security.Claims;
using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos.Analytics;
using ECommerceApp.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AnalyticsSettingsController : ControllerBase
{
    private readonly IAnalyticsSettingsService _settingsService;
    private readonly ILogger<AnalyticsSettingsController> _logger;

    public AnalyticsSettingsController(
        IAnalyticsSettingsService settingsService,
        ILogger<AnalyticsSettingsController> logger)
    {
        _settingsService = settingsService;
        _logger = logger;
    }

    [HttpGet("owner/analytics")]
    public async Task<IActionResult> GetOwnerAnalytics(CancellationToken cancellationToken)
    {
        try
        {
            var settings = await _settingsService.GetAsync(cancellationToken);
            return Ok(Result<AnalyticsSettingsDto>.SuccessResult(settings));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not load owner analytics settings");
            return StatusCode(500, Result<AnalyticsSettingsDto>.FailureResult("analytics.server.loadFailed"));
        }
    }

    [HttpPut("owner/analytics")]
    public async Task<IActionResult> SaveOwnerAnalytics(
        [FromBody] UpdateAnalyticsSettingsDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            var updatedBy = User.FindFirstValue(ClaimTypes.Name)
                            ?? User.FindFirstValue("sub")
                            ?? User.Identity?.Name;
            var settings = await _settingsService.SaveAsync(request, updatedBy, cancellationToken);
            return Ok(Result<AnalyticsSettingsDto>.SuccessResult(settings, "analytics.server.saved"));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(Result<AnalyticsSettingsDto>.FailureResult(ex.Message));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(Result<AnalyticsSettingsDto>.FailureResult(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not save owner analytics settings");
            return StatusCode(500, Result<AnalyticsSettingsDto>.FailureResult("analytics.server.saveFailed"));
        }
    }
}
