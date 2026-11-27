using ECommerceApp.Application.Settings;
using ECommerceApp.Domain.Enums;
using ECommerceApp.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ECommerceApp.Infrastructure.Services
{
    public sealed class AdminBootstrapService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly AdminBootstrapSettings _settings;
        private readonly ILogger<AdminBootstrapService> _logger;

        public AdminBootstrapService(
            IServiceScopeFactory scopeFactory,
            AdminBootstrapSettings settings,
            ILogger<AdminBootstrapService> logger)
        {
            _scopeFactory = scopeFactory;
            _settings = settings;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var emails = (_settings.Emails ?? Array.Empty<string>())
                .Where(email => !string.IsNullOrWhiteSpace(email))
                .Select(email => email.Trim().ToLowerInvariant())
                .Distinct()
                .ToArray();

            if (emails.Length == 0)
                return;

            for (var attempt = 1; attempt <= 12 && !stoppingToken.IsCancellationRequested; attempt++)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                    var promoted = 0;

                    foreach (var email in emails)
                    {
                        var user = await unitOfWork.Users.GetUserByEmailAsync(email);
                        if (user == null || user.Role == UserRole.Admin)
                            continue;

                        user.Role = UserRole.Admin;
                        promoted++;
                    }

                    if (promoted > 0)
                        await unitOfWork.SaveChangesAsync();

                    if (promoted > 0)
                        _logger.LogInformation("Promoted {Count} bootstrap admin account(s).", promoted);

                    return;
                }
                catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
                {
                    _logger.LogWarning(ex, "Admin bootstrap attempt {Attempt} failed; retrying.", attempt);
                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                }
            }
        }
    }
}
