using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos.Contact;
using ECommerceApp.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceApp.API.Controllers;

/// <summary>
/// Public runtime contact channels. No secrets — everything is public by nature.
/// Cached client-side; empty fields hide their links everywhere.
/// </summary>
[ApiController]
[Route("api/Contact")]
[AllowAnonymous]
public class ContactPublicController : ControllerBase
{
    private readonly IContactSettingsService _settingsService;
    private readonly ILogger<ContactPublicController> _logger;

    public ContactPublicController(
        IContactSettingsService settingsService,
        ILogger<ContactPublicController> logger)
    {
        _settingsService = settingsService;
        _logger = logger;
    }

    [HttpGet("public")]
    public async Task<IActionResult> GetPublic(CancellationToken cancellationToken)
    {
        try
        {
            var settings = await _settingsService.GetPublicAsync(cancellationToken);
            return Ok(Result<ContactPublicDto>.SuccessResult(settings));
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not load public contact settings");
            return Ok(Result<ContactPublicDto>.SuccessResult(new ContactPublicDto()));
        }
    }
}
