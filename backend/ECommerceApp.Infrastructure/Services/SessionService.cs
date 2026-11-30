using ECommerceApp.Application.Dtos.Auth;
using ECommerceApp.Application.Interfaces;
using ECommerceApp.Domain.Entities;
using ECommerceApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace ECommerceApp.Infrastructure.Services;

/// <summary>
/// Reads and writes the single authoritative session row. The cookie value is
/// an opaque bearer; it is never treated as an identity or a role source.
/// </summary>
public class SessionService : ISessionService
{
    private readonly ApplicationDbContext _db;

    public SessionService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<SessionTicketDto> CreateAsync(Guid userId, string role, string lang, CancellationToken cancellationToken = default)
    {
        var session = new Session
        {
            Sid = NewSid(),
            UserId = userId,
            Role = NormalizeRole(role),
            Lang = NormalizeLang(lang),
            Revision = Guid.NewGuid().ToString("N"),
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };

        _db.Sessions.Add(session);
        await _db.SaveChangesAsync(cancellationToken);

        return new SessionTicketDto
        {
            Sid = session.Sid,
            UserId = session.UserId,
            Role = session.Role,
            Lang = session.Lang,
            Revision = session.Revision,
            ExpiresAt = session.ExpiresAt
        };
    }

    public async Task<SessionSnapshotDto?> GetAsync(string sid, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(sid)) return null;

        var session = await _db.Sessions
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Sid == sid && s.ExpiresAt > DateTime.UtcNow, cancellationToken);

        return session is null ? null : ToSnapshot(session);
    }

    public async Task<bool> TryRenewAsync(string sid, string? expectedRevision, CancellationToken cancellationToken = default)
    {
        var session = await FindForWriteAsync(sid, expectedRevision, cancellationToken);
        if (session is null) return false;

        session.Revision = NewRevision();
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> TryUpdateLanguageAsync(
        string sid,
        string? expectedRevision,
        string lang,
        CancellationToken cancellationToken = default)
    {
        var session = await FindForWriteAsync(sid, expectedRevision, cancellationToken);
        if (session is null) return false;

        session.Lang = NormalizeLang(lang);
        session.Revision = NewRevision();
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async Task<Session?> FindForWriteAsync(
        string sid,
        string? expectedRevision,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(sid)) return null;

        var session = await _db.Sessions
            .FirstOrDefaultAsync(s => s.Sid == sid && s.ExpiresAt > DateTime.UtcNow, cancellationToken);

        if (session is null) return null;

        var supplied = (expectedRevision ?? string.Empty).Trim().Trim('"');
        if (!string.IsNullOrEmpty(supplied) &&
            !string.Equals(supplied, session.Revision, StringComparison.Ordinal))
        {
            return null;
        }

        return session;
    }

    public async Task RevokeAsync(string sid, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(sid)) return;

        var session = await _db.Sessions.FirstOrDefaultAsync(s => s.Sid == sid, cancellationToken);
        if (session is null) return;

        _db.Sessions.Remove(session);
        await _db.SaveChangesAsync(cancellationToken);
    }

    private static SessionSnapshotDto ToSnapshot(Session session) => new()
    {
        UserId = session.UserId,
        Role = session.Role,
        Lang = session.Lang,
        Revision = session.Revision,
        ExpiresAt = session.ExpiresAt
    };

    private static string NewSid() =>
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            .TrimEnd('=').Replace('/', '_').Replace('+', '-');

    private static string NewRevision() => Guid.NewGuid().ToString("N");

    private static string NormalizeRole(string role) =>
        string.IsNullOrWhiteSpace(role) ? "Customer" : role.Trim();

    private static string NormalizeLang(string lang)
    {
        var primary = (lang ?? string.Empty).Split(',')[0].Split(';')[0].Trim();
        return primary.StartsWith("en", StringComparison.OrdinalIgnoreCase) ? "en" : "ar";
    }
}
