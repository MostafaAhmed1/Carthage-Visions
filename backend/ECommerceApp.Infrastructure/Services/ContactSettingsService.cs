using System.Text.RegularExpressions;
using ECommerceApp.Application.Dtos.Contact;
using ECommerceApp.Application.Interfaces;
using ECommerceApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ContactEntity = ECommerceApp.Domain.Entities.ContactSettings;

namespace ECommerceApp.Infrastructure.Services;

/// <summary>
/// Loads owner contact channels once and keeps an immutable in-memory snapshot.
/// Reads for the admin UI go to the database so the owner always sees the
/// authoritative persisted values. Empty fields are preserved as-is — the
/// storefront treats them as "hidden".
/// </summary>
public sealed class ContactSettingsService : IContactSettingsService
{
    private static readonly Regex DigitsPattern = new(@"^\d{7,16}$", RegexOptions.Compiled);
    private static readonly Regex E164Pattern = new(@"^\+\d{7,16}$", RegexOptions.Compiled);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ContactSettingsService> _logger;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private ContactPublicDto? _live;

    public ContactSettingsService(
        IServiceScopeFactory scopeFactory,
        ILogger<ContactSettingsService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        if (Volatile.Read(ref _live) != null)
            return;

        await _gate.WaitAsync(cancellationToken);
        try
        {
            if (Volatile.Read(ref _live) != null)
                return;

            Publish(await ReadRowAsync(cancellationToken));
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<ContactSettingsDto> GetAsync(CancellationToken cancellationToken = default)
        => MapToDto(await ReadRowAsync(cancellationToken));

    public async Task<ContactPublicDto> GetPublicAsync(CancellationToken cancellationToken = default)
    {
        await InitializeAsync(cancellationToken);
        return ResolveLive();
    }

    public async Task<ContactSettingsDto> SaveAsync(
        UpdateContactSettingsDto request,
        string? updatedBy = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        Validate(request);

        await _gate.WaitAsync(cancellationToken);
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var row = await db.ContactSettings
                .OrderByDescending(s => s.UpdatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            if (row == null)
            {
                row = new ContactEntity { Id = Guid.NewGuid() };
                await db.ContactSettings.AddAsync(row, cancellationToken);
            }

            row.WhatsappDigits = request.WhatsappDigits?.Trim() ?? string.Empty;
            row.WhatsappDisplay = request.WhatsappDisplay?.Trim() ?? string.Empty;
            row.PhoneE164 = request.PhoneE164?.Trim() ?? string.Empty;
            row.PhoneDisplay = request.PhoneDisplay?.Trim() ?? string.Empty;
            row.Email = request.Email?.Trim() ?? string.Empty;
            row.InstagramUrl = NormalizeUrl(request.InstagramUrl);
            row.FacebookUrl = NormalizeUrl(request.FacebookUrl);
            row.TiktokUrl = NormalizeUrl(request.TiktokUrl);
            row.XUrl = NormalizeUrl(request.XUrl);
            row.UpdatedAt = DateTime.UtcNow;
            row.UpdatedBy = string.IsNullOrWhiteSpace(updatedBy)
                ? null
                : updatedBy[..Math.Min(updatedBy.Length, 256)];

            await db.SaveChangesAsync(cancellationToken);
            var dto = MapToDto(row);
            Publish(row);
            return dto;
        }
        finally
        {
            _gate.Release();
        }
    }

    public ContactPublicDto ResolveLive()
        => Volatile.Read(ref _live) ?? new ContactPublicDto();

    private async Task<ContactEntity?> ReadRowAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            return await db.ContactSettings
                .AsNoTracking()
                .OrderByDescending(s => s.UpdatedAt)
                .FirstOrDefaultAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not load persisted contact settings; falling back to shop.js defaults.");
            return null;
        }
    }

    private static void Validate(UpdateContactSettingsDto request)
    {
        var digits = request.WhatsappDigits?.Trim() ?? string.Empty;
        if (!string.IsNullOrEmpty(digits) && !DigitsPattern.IsMatch(digits))
            throw new ArgumentException("contact.validation.whatsappInvalid");

        var phone = request.PhoneE164?.Trim() ?? string.Empty;
        if (!string.IsNullOrEmpty(phone) && !E164Pattern.IsMatch(phone))
            throw new ArgumentException("contact.validation.phoneInvalid");

        foreach (var (field, value) in new[]
                 {
                     ("InstagramUrl", request.InstagramUrl),
                     ("FacebookUrl", request.FacebookUrl),
                     ("TiktokUrl", request.TiktokUrl),
                     ("XUrl", request.XUrl),
                 })
        {
            var url = value?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(url))
                continue;
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps) ||
                string.IsNullOrWhiteSpace(uri.Host))
            {
                throw new ArgumentException("contact.validation.urlInvalid");
            }
        }

        if ((request.Email?.Trim() ?? string.Empty).Length > 320)
            throw new ArgumentException("contact.validation.emailTooLong");
    }

    private static string NormalizeUrl(string? value) => value?.Trim() ?? string.Empty;

    private static ContactSettingsDto MapToDto(ContactEntity? row) => new()
    {
        Id = row?.Id ?? Guid.Empty,
        WhatsappDigits = row?.WhatsappDigits ?? string.Empty,
        WhatsappDisplay = row?.WhatsappDisplay ?? string.Empty,
        PhoneE164 = row?.PhoneE164 ?? string.Empty,
        PhoneDisplay = row?.PhoneDisplay ?? string.Empty,
        Email = row?.Email ?? string.Empty,
        InstagramUrl = row?.InstagramUrl ?? string.Empty,
        FacebookUrl = row?.FacebookUrl ?? string.Empty,
        TiktokUrl = row?.TiktokUrl ?? string.Empty,
        XUrl = row?.XUrl ?? string.Empty,
        UpdatedAt = row?.UpdatedAt,
        UpdatedBy = row?.UpdatedBy,
    };

    private static ContactPublicDto MapToPublic(ContactEntity? row) => new()
    {
        HasRow = row != null,
        WhatsappDigits = row?.WhatsappDigits ?? string.Empty,
        WhatsappDisplay = row?.WhatsappDisplay ?? string.Empty,
        PhoneE164 = row?.PhoneE164 ?? string.Empty,
        PhoneDisplay = row?.PhoneDisplay ?? string.Empty,
        Email = row?.Email ?? string.Empty,
        InstagramUrl = row?.InstagramUrl ?? string.Empty,
        FacebookUrl = row?.FacebookUrl ?? string.Empty,
        TiktokUrl = row?.TiktokUrl ?? string.Empty,
        XUrl = row?.XUrl ?? string.Empty,
    };

    private void Publish(ContactEntity? row)
        => Volatile.Write(ref _live, MapToPublic(row));
}
