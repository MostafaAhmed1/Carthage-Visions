using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos.Analytics;
using ECommerceApp.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ECommerceApp.API.Controllers;

/// <summary>
/// Public runtime analytics identifiers (no secrets). Cached client-side; the
/// storefront merges these over the shop.js fallback after cookie consent.
/// </summary>
[ApiController]
[Route("api/Analytics")]
[AllowAnonymous]
public class AnalyticsPublicController : ControllerBase
{
    private readonly IAnalyticsSettingsService _settingsService;
    private readonly ILogger<AnalyticsPublicController> _logger;

    public AnalyticsPublicController(
        IAnalyticsSettingsService settingsService,
        ILogger<AnalyticsPublicController> logger)
    {
        _settingsService = settingsService;
        _logger = logger;
    }

    [HttpGet("public")]
    [EnableRateLimiting("ContactFormPolicy")]
    public async Task<IActionResult> GetPublic(CancellationToken cancellationToken)
    {
        try
        {
            var settings = await _settingsService.GetPublicAsync(cancellationToken);
            return Ok(Result<AnalyticsPublicDto>.SuccessResult(settings));
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not load public analytics settings");
            return Ok(Result<AnalyticsPublicDto>.SuccessResult(new AnalyticsPublicDto()));
        }
    }
}
