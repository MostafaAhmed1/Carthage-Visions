using ECommerceApp.Application.Dtos.Auth;
using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Interfaces;
using ECommerceApp.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace ECommerceApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ISessionService _sessionService;
        private readonly IConfiguration _configuration;
        private readonly ITrustEventStore _trustEvents;

        private const string SessionCookieName = "cv_sid";
        // Presentation preference only. It never identifies a user; the signed
        // Sessions row stays the only identity source.
        private const string LanguageCookieName = "cv_lang";

        public AuthController(
            IAuthService authService,
            ISessionService sessionService,
            IConfiguration configuration,
            ITrustEventStore trustEvents)
        {
            _authService = authService;
            _sessionService = sessionService;
            _configuration = configuration;
            _trustEvents = trustEvents;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<ActionResult<AuthResponseDto>> Register(CreateUserDto registerDto)
        {
            try
            {
                var response = await _authService.RegisterAsync(registerDto);
                await IssueSessionAsync(response);
                return Ok(response);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<AuthResponseDto>> Login(LoginDto loginDto)
        {
            try
            {
                var response = await _authService.LoginAsync(loginDto);
                await IssueSessionAsync(response);
                return Ok(response);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
        }

        [HttpPost("refresh-token")]
        public async Task<ActionResult<AuthResponseDto>> RefreshToken([FromBody] string refreshToken)
        {
            try
            {
                var response = await _authService.RefreshTokenAsync(refreshToken);
                return Ok(response);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
        }

        [HttpPost("revoke-token")]
        [Authorize]
        public async Task<ActionResult> RevokeToken([FromBody] string refreshToken)
        {
            var result = await _authService.RevokeTokenAsync(refreshToken);

            // The cookie is the identity carrier, so sign-out must always drop
            // the server row and the cookie even when the refresh token is
            // already invalid. Otherwise a stale token would leave the browser
            // signed in on the next GET /api/Auth/session.
            await _sessionService.RevokeAsync(Request.Cookies[SessionCookieName] ?? string.Empty);
            Response.Cookies.Delete(SessionCookieName, BuildCookieOptions());

            return result.Data ? NoContent() : BadRequest();
        }

        /// <summary>
        /// Cookie-only sign-out. The HttpOnly cv_sid row is the only identity
        /// truth, so revoking it must never depend on a bearer token that the
        /// client may already have cleared.
        /// </summary>
        [HttpPost("session/revoke")]
        [AllowAnonymous]
        public async Task<ActionResult> RevokeSession(CancellationToken cancellationToken)
        {
            var requestId = GetRequestId();
            var sid = Request.Cookies[SessionCookieName];

            // Keep the presentation preference after sign-out; identity still
            // ends with the row deletion below.
            var session = await _sessionService.GetAsync(sid ?? string.Empty, cancellationToken);

            await _sessionService.RevokeAsync(sid ?? string.Empty, cancellationToken);
            Response.Cookies.Delete(SessionCookieName, BuildCookieOptions());
            if (session is not null) WriteLanguageCookie(session.Lang);

            RecordTrust(
                requestId,
                string.IsNullOrWhiteSpace(sid) ? "no_cookie" : "session_revoked",
                string.Empty,
                false);
            return NoContent();
        }

        /// <summary>
        /// The single authoritative session read. Clients may cache the answer;
        /// role, language and revision are never read from browser storage.
        /// </summary>
        [HttpGet("session")]
        [AllowAnonymous]
        public async Task<ActionResult<SessionSnapshotDto>> GetSession(CancellationToken cancellationToken)
        {
            var requestId = GetRequestId();
            var sid = Request.Cookies[SessionCookieName];
            if (string.IsNullOrWhiteSpace(sid))
            {
                RecordTrust(requestId, "no_cookie", string.Empty, false);
                return Unauthorized(AnonymousPayload("لا توجد جلسة"));
            }

            var session = await _sessionService.GetAsync(sid, cancellationToken);
            if (session is null)
            {
                RecordTrust(requestId, "expired_session", string.Empty, false);
                return Unauthorized(AnonymousPayload("انتهت الجلسة"));
            }

            var ifMatch = Request.Headers.IfMatch.ToString().Trim().Trim('"');
            if (!string.IsNullOrEmpty(ifMatch) &&
                !string.Equals(ifMatch, session.Revision, StringComparison.Ordinal))
            {
                RecordTrust(requestId, "revision_conflict", session.Revision, false);
                return Conflict(new { message = "تعارض في مراجعة الجلسة", revision = session.Revision, lang = session.Lang });
            }

            RecordTrust(requestId, "session_verified", session.Revision, true);
            Response.Headers.ETag = $"\"{session.Revision}\"";
            return Ok(session);
        }

        /// <summary>
        /// Optimistic write: rejects a stale client revision with 409 instead of
        /// silently overwriting the server row.
        /// </summary>
        [HttpPost("session/renew")]
        [AllowAnonymous]
        public async Task<ActionResult<SessionSnapshotDto>> RenewSession(CancellationToken cancellationToken)
        {
            var requestId = GetRequestId();
            var sid = Request.Cookies[SessionCookieName];
            if (string.IsNullOrWhiteSpace(sid))
            {
                RecordTrust(requestId, "no_cookie", string.Empty, false);
                return Unauthorized(AnonymousPayload("لا توجد جلسة"));
            }

            var renewed = await _sessionService.TryRenewAsync(sid, Request.Headers.IfMatch, cancellationToken);
            if (!renewed)
            {
                RecordTrust(requestId, "revision_conflict", Request.Headers.IfMatch.ToString().Trim('"'), false);
                return Conflict(new { message = "تعارض في مراجعة الجلسة" });
            }

            var session = await _sessionService.GetAsync(sid, cancellationToken);
            if (session is null)
            {
                RecordTrust(requestId, "expired_session", string.Empty, false);
                return Unauthorized(AnonymousPayload("انتهت الجلسة"));
            }

            RecordTrust(requestId, "session_renewed", session.Revision, true);
            Response.Headers.ETag = $"\"{session.Revision}\"";
            return Ok(session);
        }

        /// <summary>
        /// Language is a property of the session row, not of a local storage key.
        /// Changing it requires the current revision and produces a new one.
        /// Anonymous visitors keep a presentation-only `cv_lang` cookie instead.
        /// </summary>
        [HttpPost("session/lang")]
        [AllowAnonymous]
        public async Task<ActionResult<SessionSnapshotDto>> SetLanguage(
            [FromBody] SessionLanguageDto payload,
            CancellationToken cancellationToken)
        {
            var requestId = GetRequestId();
            var sid = Request.Cookies[SessionCookieName] ?? string.Empty;
            var current = string.IsNullOrWhiteSpace(sid)
                ? null
                : await _sessionService.GetAsync(sid, cancellationToken);

            if (current is null)
            {
                // No row owns the language (anonymous or expired carrier), so
                // the preference rides in its own presentation-only cookie. It
                // is never an identity or role source.
                var anonymousLang = NormalizeLang(payload?.Lang);
                WriteLanguageCookie(anonymousLang);
                RecordTrust(
                    requestId,
                    string.IsNullOrWhiteSpace(sid) ? "no_cookie" : "expired_session",
                    string.Empty,
                    false);
                return Ok(new
                {
                    message = string.Empty,
                    lang = anonymousLang,
                    revision = string.Empty,
                    anonymous = true
                });
            }

            var updated = await _sessionService.TryUpdateLanguageAsync(
                sid,
                Request.Headers.IfMatch,
                payload?.Lang ?? "ar",
                cancellationToken);

            if (!updated)
            {
                RecordTrust(requestId, "revision_conflict", Request.Headers.IfMatch.ToString().Trim('"'), false);
                return Conflict(new { message = "تعارض في مراجعة الجلسة" });
            }

            var session = await _sessionService.GetAsync(sid, cancellationToken);
            if (session is null)
            {
                RecordTrust(requestId, "expired_session", string.Empty, false);
                return Unauthorized(AnonymousPayload("انتهت الجلسة"));
            }

            RecordTrust(requestId, "language_updated", session.Revision, true);
            WriteLanguageCookie(session.Lang);
            Response.Headers.ETag = $"\"{session.Revision}\"";
            return Ok(session);
        }

        /// <summary>
        /// Trust decisions can be correlated to the X-Request-Id echoed on the
        /// response. This is a diagnostic read, never an identity source.
        /// </summary>
        [HttpGet("events")]
        [AllowAnonymous]
        public ActionResult<TrustBreakEventDto> GetTrustEvent([FromQuery] string requestId)
        {
            var @event = _trustEvents.Find(requestId);
            return @event is null ? NotFound() : Ok(@event);
        }

        [HttpPost("forgot-password")]
        [AllowAnonymous]
        public async Task<ActionResult> ForgotPassword([FromBody] ForgotPasswordDto forgotPasswordDto)
        {
            try
            {
                var result = await _authService.ForgotPasswordAsync(forgotPasswordDto);
                if (result.Success)
                {
                    return Ok(Result<bool>.SuccessResult(result.Data));
                }
                return BadRequest(Result<bool>.FailureResult(result.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, Result<bool>.FailureResult($"حدث خطأ: {ex.Message}"));
            }
        }

        [HttpPost("verify-reset-code")]
        [AllowAnonymous]
        public async Task<ActionResult> VerifyResetCode([FromBody] VerifyResetCodeDto verifyResetCodeDto)
        {
            try
            {
                var result = await _authService.VerifyResetCodeAsync(verifyResetCodeDto);
                if (result.Success)
                {
                    return Ok(Result<bool>.SuccessResult(result.Data));
                }
                return BadRequest(Result<bool>.FailureResult(result.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, Result<bool>.FailureResult($"حدث خطأ: {ex.Message}"));
            }
        }

        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<ActionResult> ResetPassword([FromBody] ResetPasswordDto resetPasswordDto)
        {
            try
            {
                var result = await _authService.ResetPasswordAsync(resetPasswordDto);
                if (result.Success)
                {
                    return Ok(Result<bool>.SuccessResult(result.Data));
                }
                return BadRequest(Result<bool>.FailureResult(result.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, Result<bool>.FailureResult($"حدث خطأ: {ex.Message}"));
            }
        }

        [HttpPost("reset-password-with-token")]
        [AllowAnonymous]
        public async Task<ActionResult> ResetPasswordWithToken([FromBody] ResetPasswordWithTokenDto resetPasswordWithTokenDto)
        {
            try
            {
                var result = await _authService.ResetPasswordWithTokenAsync(resetPasswordWithTokenDto);
                if (result.Success)
                {
                    return Ok(Result<bool>.SuccessResult(result.Data));
                }
                return BadRequest(Result<bool>.FailureResult(result.Message));
            }
            catch (Exception ex)
            {
                return StatusCode(500, Result<bool>.FailureResult($"حدث خطأ: {ex.Message}"));
            }
        }

        private async Task IssueSessionAsync(Result<AuthResponseDto> response)
        {
            if (!response.Success || response.Data?.User is null) return;

            var requestedLang = Request.Query["lang"].ToString();
            if (string.IsNullOrWhiteSpace(requestedLang))
            {
                requestedLang = Request.Cookies[LanguageCookieName];
            }
            if (string.IsNullOrWhiteSpace(requestedLang))
            {
                requestedLang = Request.Headers.AcceptLanguage.ToString().Split(',').FirstOrDefault()?.Trim() ?? "ar";
            }

            var ticket = await _sessionService.CreateAsync(
                response.Data.User.Id,
                response.Data.User.Role.ToString(),
                requestedLang,
                HttpContext.RequestAborted);

            Response.Cookies.Append(SessionCookieName, ticket.Sid, BuildCookieOptions(ticket.ExpiresAt));
            WriteLanguageCookie(ticket.Lang);
        }

        private string GetRequestId()
        {
            var supplied = Request.Headers["X-Request-Id"].ToString();
            var requestId = string.IsNullOrWhiteSpace(supplied) ? Guid.NewGuid().ToString("N") : supplied.Trim();
            Response.Headers["X-Request-Id"] = requestId;
            return requestId;
        }

        private void RecordTrust(string requestId, string reason, string revision, bool trusted) =>
            _trustEvents.Record(new TrustBreakEventDto
            {
                RequestId = requestId,
                Reason = reason,
                Revision = revision,
                OccurredAtUtc = DateTime.UtcNow,
                Trusted = trusted
            });

        private object AnonymousPayload(string message) => new
        {
            message,
            lang = RequestedLang(),
            revision = string.Empty,
            anonymous = true
        };

        private string RequestedLang()
        {
            var queryLang = Request.Query["lang"].ToString();
            var cookieLang = Request.Cookies[LanguageCookieName];
            var headerLang = Request.Headers.AcceptLanguage.ToString().Split(',').FirstOrDefault()?.Trim() ?? "ar";
            var requested = !string.IsNullOrWhiteSpace(queryLang)
                ? queryLang
                : !string.IsNullOrWhiteSpace(cookieLang)
                    ? cookieLang
                    : headerLang;
            return NormalizeLang(requested);
        }

        private static string NormalizeLang(string? lang)
        {
            var primary = (lang ?? string.Empty).Split(',')[0].Split(';')[0].Trim();
            return primary.StartsWith("en", StringComparison.OrdinalIgnoreCase) ? "en" : "ar";
        }

        private void WriteLanguageCookie(string lang) =>
            Response.Cookies.Append(LanguageCookieName, lang, BuildCookieOptions(DateTime.UtcNow.AddYears(1)));

        private CookieOptions BuildCookieOptions(DateTime? expires = null)
        {
            var options = new CookieOptions
            {
                Path = "/",
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax
            };

            if (expires.HasValue) options.Expires = expires.Value;

            // Opaque carrier for both store and admin subdomains. The production
            // value is configured, never hard-coded in source; local dev falls
            // back to a host cookie.
            var configured = _configuration["SessionCookie:Domain"];
            if (!string.IsNullOrWhiteSpace(configured))
            {
                options.Domain = configured.Trim();
            }
            else
            {
                var host = Request.Host.Host;
                var parts = host.Split('.');
                if (!IPAddress.TryParse(host, out _) && parts.Length >= 2)
                {
                    options.Domain = "." + string.Join('.', parts.Skip(parts.Length - 2));
                }
            }

            return options;
        }
    }
}
