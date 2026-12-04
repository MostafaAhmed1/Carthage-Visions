using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.AspNetCore.Components;
using ECommerceApp.WebSite;
using System.Globalization;
using Blazored.LocalStorage;
using ECommerceApp.WebSite.Services.Auth;
using ECommerceApp.WebSite.Helpers;
using System.Text.Json;
using ECommerceApp.WebSite.Services.Orders;
using ECommerceApp.WebSite.Services.Payments;
using ECommerceApp.WebSite.Services.Wishlist;
using ECommerceApp.WebSite.Services.Users;
using ECommerceApp.WebSite.Services.Categories;
using ECommerceApp.WebSite.Services.Products;
using ECommerceApp.WebSite.Extensions;
using ECommerceApp.WebSite.Services.Cart;
using ECommerceApp.Application.Interfaces;
using ECommerceApp.WebSite.Services.Email;
using ECommerceApp.WebSite.Services.ImageCleanup;
using ECommerceApp.WebSite.Services.Reports;
using ECommerceApp.WebSite.Services.CategorySpecificationTemplates;
using ECommerceApp.WebSite.Services.StoreSettings;
using ECommerceApp.WebSite.Services.Analytics;
using ECommerceApp.WebSite.Services.Contact;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// use local storage.
builder.Services.AddBlazoredLocalStorage();

// Localization support
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

// API base URL is configurable (wwwroot/appsettings.json by default).
ApiRoutes.Configure(builder.Configuration["ApiBaseUrl"]);

// Add HttpClientFactory
builder.Services.AddHttpClient();

// Add HttpClient with handlers
builder.Services.AddTransient<AuthHttpClientHandler>();
builder.Services.AddTransient<RefreshTokenHandler>();

builder.Services.AddHttpClient("AuthorizedClient", client =>
{
    client.BaseAddress = new Uri(ApiRoutes.BaseUrl);
})
.AddHttpMessageHandler<AuthHttpClientHandler>()
.AddHttpMessageHandler<RefreshTokenHandler>();

builder.Services.AddScoped(sp =>
{
    var factory = sp.GetRequiredService<IHttpClientFactory>();
    return factory.CreateClient("AuthorizedClient");
});

// Add JsonSerializerOptions as a singleton
builder.Services.AddSingleton(new JsonSerializerOptions
{
    PropertyNameCaseInsensitive = true
});

// Add services to the container.
// The session row is authoritative; token storage is only a cache of it.
builder.Services.AddScoped<ISessionStateService, SessionStateService>();
builder.Services.AddScoped<IAdminLanguageService, AdminLanguageService>();
builder.Services.AddScoped<ITokenStorageService, TokenStorageService>();

// Register User Services
builder.Services.AddApiClient<IAuthClientService, AuthClientService>();
builder.Services.AddApiClient<IUserClientService, UserClientService>();
builder.Services.AddApiClient<ICategoryClientService, CategoryClientService>();
builder.Services.AddApiClient<IPaymentClientService, PaymentClientService>();
builder.Services.AddApiClient<IProductClientService, ProductClientService>();
builder.Services.AddApiClient<IWishlistClientService, WishlistClientService>();
builder.Services.AddApiClient<ICartClientService, CartClientService>();
builder.Services.AddScoped<ICartStateService, CartStateService>();
builder.Services.AddApiClient<IOrderClientService, OrderClientService>();
builder.Services.AddApiClient<IDirectTransferClientService, DirectTransferClientService>();
builder.Services.AddApiClient<IEmailClientService, EmailClientService>();
builder.Services.AddApiClient<IImageCleanupClientService, ImageCleanupClientService>();
builder.Services.AddApiClient<ICategorySpecificationTemplateClientService, CategorySpecificationTemplateClientService>();
builder.Services.AddApiClient<IStoreSettingsClientService, StoreSettingsClientService>();
builder.Services.AddApiClient<IAnalyticsSettingsClientService, AnalyticsSettingsClientService>();
builder.Services.AddApiClient<IContactSettingsClientService, ContactSettingsClientService>();
builder.Services.AddScoped<ReportsService>();

var host = builder.Build();

AppHelper.Initialize(
    host.Services.GetRequiredService<NavigationManager>(),
    host.Services.GetRequiredService<ITokenStorageService>(),
    host.Services.GetRequiredService<IUserClientService>(),
    host.Services.GetRequiredService<IAuthClientService>(),
    host.Services.GetRequiredService<JsonSerializerOptions>()
);

// Set default culture manually (ar or en)
var defaultCulture = new CultureInfo("ar");
CultureInfo.DefaultThreadCurrentCulture = defaultCulture;
CultureInfo.DefaultThreadCurrentUICulture = defaultCulture;

await host.RunAsync();
