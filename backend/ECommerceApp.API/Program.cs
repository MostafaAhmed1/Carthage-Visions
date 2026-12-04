using ECommerceApp.Application.Common;
using ECommerceApp.Application.Interfaces;
using ECommerceApp.Application.Mappings;
using ECommerceApp.Application.Services;
using ECommerceApp.Application.Settings;
using ECommerceApp.Domain.Interfaces;
using ECommerceApp.Infrastructure.Data;
using ECommerceApp.Infrastructure.ImageProcessing;
using ECommerceApp.Infrastructure.ImageProcessing.Interfaces;
using ECommerceApp.Infrastructure.Repositories;
using ECommerceApp.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Configure auth settings
var authSettings = builder.Configuration.GetSection("AuthSettings").Get<AuthSettings>();
builder.Services.AddSingleton(authSettings);
builder.Services.Configure<AuthSettings>(builder.Configuration.GetSection("AuthSettings"));

var adminBootstrapSettings = builder.Configuration.GetSection("AdminBootstrap").Get<AdminBootstrapSettings>()
    ?? new AdminBootstrapSettings();
builder.Services.AddSingleton(adminBootstrapSettings);
builder.Services.AddHostedService<AdminBootstrapService>();

// Configure JWT authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = authSettings.RequireHttpsMetadata;
    options.SaveToken = true; // Useful for refresh tokens
    
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = authSettings.ValidateIssuerSigningKey,
        ValidateIssuer = authSettings.ValidateIssuer,
        ValidateAudience = authSettings.ValidateAudience,
        ValidateLifetime = authSettings.ValidateLifetime,
        
        ValidIssuer = authSettings.Issuer,
        ValidAudience = authSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(authSettings.SecretKey)),
            
        // Add clock skew to account for server time differences
        ClockSkew = TimeSpan.Zero,
        
        // Ensure tokens are not accepted before they become valid
        RequireExpirationTime = true
    };
    
    options.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
            {
                context.Response.Headers.Add("Token-Expired", "true");
            }
            return Task.CompletedTask;
        },
        
        OnTokenValidated = context =>
        {
            var tokenValidated = context.Principal.Identity as ClaimsIdentity;
            if (tokenValidated == null || !tokenValidated.Claims.Any())
            {
                context.Fail("Unauthorized token");
            }
            return Task.CompletedTask;
        }
    };
});

// Register services
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ISessionService, SessionService>();
builder.Services.AddSingleton<ITrustEventStore, TrustEventStore>();
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<IImageStorageService, ImageStorageService>();
builder.Services.AddScoped<IVideoStorageService, VideoStorageService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IWishlistService, WishlistService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IDirectTransferService, DirectTransferService>();
// تسجيل خدمة البريد الإلكتروني
builder.Services.AddScoped<IEmailService, EmailService>();
// تسجيل خدمة تنظيف الصور
builder.Services.AddScoped<IImageCleanupService, ImageCleanupService>();
// تسجيل خدمة التقارير
builder.Services.AddScoped<IReportsService, ReportsService>();
// تسجيل خدمة قوالب المواصفات
builder.Services.AddScoped<CategorySpecificationTemplateService>();
// إعدادات الدفع التي يملكها صاحب المتجر (singleton to keep the live cached snapshot)
builder.Services.AddSingleton<IStorePaymentSettingsService, StorePaymentSettingsService>();
// إعدادات التحليلات التي يملكها صاحب المتجر (GA4 + Meta Pixel/CAPI — singleton snapshot)
builder.Services.AddSingleton<IAnalyticsSettingsService, AnalyticsSettingsService>();
// قنوات التواصل التي يملكها صاحب المتجر (واتساب/اتصال/سوشيال — singleton snapshot)
builder.Services.AddSingleton<IContactSettingsService, ContactSettingsService>();
// Conversions API (Meta CAPI) — server-side purchase/lead events, fire-and-forget
builder.Services.AddHttpClient<IMetaConversionsService, MetaConversionsService>();

builder.Services.AddControllers();

// Add swagger and OpenAPI support
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddAuthorization();

// إضافة Rate Limiting
builder.Services.AddRateLimiter(options =>
{
    options.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        context.HttpContext.Response.ContentType = "application/json; charset=utf-8";
        var payload = Result<string>.FailureResult("تم تجاوز الحد المسموح للطلبات، حاول مرة أخرى لاحقًا.");
        await context.HttpContext.Response.WriteAsJsonAsync(payload, cancellationToken);
    };

    options.AddFixedWindowLimiter("ContactFormPolicy", opt =>
    {
        opt.PermitLimit = 3; // 3 رسائل كحد أقصى
        opt.Window = TimeSpan.FromMinutes(10); // كل 10 دقائق
        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 2;
    });

    options.AddFixedWindowLimiter("PasswordResetPolicy", opt =>
    {
        opt.PermitLimit = 2; // طلبين كحد أقصى
        opt.Window = TimeSpan.FromHours(1); // كل ساعة
        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        opt.QueueLimit = 1;
    });
});

// Configure FormOptions for large file uploads
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 1024 * 1024 * 1024; // 1 GB
});

// Configure Kestrel limits
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 1024 * 1024 * 1024; // 1 GB
});

// إضافة FluentEmail
builder.Services
    .AddFluentEmail(builder.Configuration["EmailSettings:FromEmail"], builder.Configuration["EmailSettings:FromName"])
    .AddSmtpSender(builder.Configuration["EmailSettings:SmtpHost"],
                   int.Parse(builder.Configuration["EmailSettings:SmtpPort"]?? string.Empty),
                   builder.Configuration["EmailSettings:SmtpUsername"],
                   builder.Configuration["EmailSettings:SmtpPassword"])
    .AddRazorRenderer();

// قراءة القيم من الإعدادات
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Add DbContext configuration
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure CORS to allow Blazor client
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorClient", policy =>
    {
        policy
            .WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// إعدادات AmwalPay وخدمة الويب هوك الخاصة بها
builder.Services.Configure<AmwalPaySettings>(builder.Configuration.GetSection("AmwalPay"));
builder.Services.AddHttpClient<IAmwalPayService, AmwalPayService>();

builder.Services.AddScoped<IImageResizer, ImageResizer>();

builder.Services.AddAutoMapper(am => 
    am.AddProfile(typeof(CategorySpecificationTemplateMappingProfile))
);

var app = builder.Build();

// Warm the cached AmwalPay snapshot so synchronous webhook signature checks are ready.
try
{
    await app.Services.GetRequiredService<IStorePaymentSettingsService>().InitializeAsync();
}
catch (Exception ex)
{
    app.Logger.LogWarning(ex, "Persisted AmwalPay settings could not be loaded at startup; configuration defaults will be used until they are saved.");
}

// Warm the cached analytics snapshot (identifiers only on the public path).
try
{
    await app.Services.GetRequiredService<IAnalyticsSettingsService>().InitializeAsync();
}
catch (Exception ex)
{
    app.Logger.LogWarning(ex, "Persisted analytics settings could not be loaded at startup; analytics stays disabled until saved.");
}

// Warm the cached contact snapshot (public channels; shop.js fallback applies).
try
{
    await app.Services.GetRequiredService<IContactSettingsService>().InitializeAsync();
}
catch (Exception ex)
{
    app.Logger.LogWarning(ex, "Persisted contact settings could not be loaded at startup; shop.js fallback values will be used.");
}

// Force HTTPS first
app.UseHttpsRedirection();

// Enable serving static files
app.UseStaticFiles();

// Use CORS before authentication
app.UseCors("AllowBlazorClient");

app.UseRateLimiter();

// Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<ECommerceApp.API.Middleware.IdempotencyMiddleware>();

// Swagger config (optional)
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Map controllers
app.MapControllers();

await app.RunAsync();

