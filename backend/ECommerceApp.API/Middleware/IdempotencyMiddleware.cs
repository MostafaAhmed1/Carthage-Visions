using System.Collections.Concurrent;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using ECommerceApp.Domain.Entities;
using ECommerceApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerceApp.API.Middleware;

/// <summary>
/// Caches successful responses for money-moving POSTs so a repeated click returns the
/// original order/payment instead of creating a second one.
/// </summary>
public sealed class IdempotencyMiddleware
{
    private static readonly ConcurrentDictionary<string, SemaphoreSlim> Locks = new();
    private static readonly TimeSpan CacheTtl = TimeSpan.FromHours(24);

    private static readonly HashSet<string> ProtectedPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        "/api/orders",
        "/api/payments/request",
    };

    private readonly RequestDelegate _next;
    private readonly ILogger<IdempotencyMiddleware> _logger;

    public IdempotencyMiddleware(RequestDelegate next, ILogger<IdempotencyMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, ApplicationDbContext db)
    {
        var path = context.Request.Path.Value?.TrimEnd('/');
        if (string.IsNullOrEmpty(path) || !HttpMethods.IsPost(context.Request.Method) || !ProtectedPaths.Contains(path))
        {
            await _next(context);
            return;
        }

        var key = context.Request.Headers["Idempotency-Key"].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(key) || key.Length > 180)
        {
            await WriteJson(context, StatusCodes.Status400BadRequest, new
            {
                success = false,
                message = "مفتاح منع التكرار مطلوب لهذه العملية.",
            });
            return;
        }

        var subject = context.User.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? context.User.FindFirstValue("sub")
                      ?? context.Connection.RemoteIpAddress?.ToString()
                      ?? "anonymous";
        var scope = path.ToLowerInvariant();
        var fullKey = $"{scope}:{subject}:{key.Trim()}";
        var gate = Locks.GetOrAdd(fullKey, _ => new SemaphoreSlim(1, 1));

        await gate.WaitAsync(context.RequestAborted);
        try
        {
            var now = DateTime.UtcNow;
            var existing = await db.IdempotencyRecords.AsNoTracking()
                .FirstOrDefaultAsync(r => r.Scope == scope && r.Key == fullKey && r.ExpiresAt > now, context.RequestAborted);

            if (existing != null)
            {
                context.Response.StatusCode = existing.StatusCode;
                context.Response.ContentType = "application/json; charset=utf-8";
                await context.Response.WriteAsync(existing.ResponseJson, context.RequestAborted);
                return;
            }

            var originalBody = context.Response.Body;
            await using var buffer = new MemoryStream();
            context.Response.Body = buffer;
            string responseBody;
            try
            {
                await _next(context);
                buffer.Position = 0;
                using var reader = new StreamReader(buffer, Encoding.UTF8, leaveOpen: true);
                responseBody = await reader.ReadToEndAsync(context.RequestAborted);
            }
            finally
            {
                context.Response.Body = originalBody;
            }

            if (context.Response.StatusCode is >= 200 and < 300)
            {
                var stale = await db.IdempotencyRecords
                    .FirstOrDefaultAsync(r => r.Scope == scope && r.Key == fullKey, context.RequestAborted);
                if (stale != null) db.IdempotencyRecords.Remove(stale);

                db.IdempotencyRecords.Add(new IdempotencyRecord
                {
                    Id = Guid.NewGuid(),
                    Scope = scope,
                    Key = fullKey,
                    StatusCode = context.Response.StatusCode,
                    ResponseJson = responseBody,
                    ExpiresAt = now.Add(CacheTtl),
                    CreatedAt = now,
                });
                await db.SaveChangesAsync(context.RequestAborted);
                _logger.LogInformation("Cached idempotent response for {Scope} ({KeyPrefix})", scope, key[..Math.Min(8, key.Length)]);
            }

            buffer.Position = 0;
            await buffer.CopyToAsync(originalBody, context.RequestAborted);
        }
        finally
        {
            gate.Release();
        }
    }

    private static async Task WriteJson(HttpContext context, int statusCode, object payload)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json; charset=utf-8";
        await context.Response.WriteAsync(JsonSerializer.Serialize(payload), context.RequestAborted);
    }
}
