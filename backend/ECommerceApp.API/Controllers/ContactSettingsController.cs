using System.Security.Claims;
using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos.Contact;
using ECommerceApp.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class ContactSettingsController : ControllerBase
{
    private readonly IContactSettingsService _settingsService;
    private readonly ILogger<ContactSettingsController> _logger;

    public ContactSettingsController(
        IContactSettingsService settingsService,
        ILogger<ContactSettingsController> logger)
    {
        _settingsService = settingsService;
        _logger = logger;
    }

    [HttpGet("owner/contact")]
    public async Task<IActionResult> GetOwnerContact(CancellationToken cancellationToken)
    {
        try
        {
            var settings = await _settingsService.GetAsync(cancellationToken);
            return Ok(Result<ContactSettingsDto>.SuccessResult(settings));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not load owner contact settings");
            return StatusCode(500, Result<ContactSettingsDto>.FailureResult("contact.server.loadFailed"));
        }
    }

    [HttpPut("owner/contact")]
    public async Task<IActionResult> SaveOwnerContact(
        [FromBody] UpdateContactSettingsDto request,
        CancellationToken cancellationToken)
    {
        try
        {
            var updatedBy = User.FindFirstValue(ClaimTypes.Name)
                            ?? User.FindFirstValue("sub")
                            ?? User.Identity?.Name;
            var settings = await _settingsService.SaveAsync(request, updatedBy, cancellationToken);
            return Ok(Result<ContactSettingsDto>.SuccessResult(settings, "contact.server.saved"));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(Result<ContactSettingsDto>.FailureResult(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not save owner contact settings");
            return StatusCode(500, Result<ContactSettingsDto>.FailureResult("contact.server.saveFailed"));
        }
    }
}
