namespace ECommerceApp.WebSite.Helpers
{
    /// <summary>
    /// API routes for the Blazor client. The base URL is configurable through the
    /// Blazor WASM "ApiBaseUrl" setting (wwwroot/appsettings.json by default).
    /// </summary>
    public static class ApiRoutes
    {
        public const string DefaultBaseUrl = "http://localhost:5080/";

        private static string _baseUrl = DefaultBaseUrl;

        public static string BaseUrl => _baseUrl;

        public static void Configure(string? baseUrl)
        {
            var candidate = string.IsNullOrWhiteSpace(baseUrl) ? DefaultBaseUrl : baseUrl.Trim();

            if (!Uri.TryCreate(candidate, UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                candidate = DefaultBaseUrl;
            }

            _baseUrl = candidate.EndsWith('/') ? candidate : $"{candidate}/";
        }

        public static class Auth
        {
            public static string Register => $"{BaseUrl}api/Auth/register";
            public static string Login => $"{BaseUrl}api/Auth/login";
            public static string RefreshToken => $"{BaseUrl}api/Auth/refresh-token";
            public static string RevokeToken => $"{BaseUrl}api/Auth/revoke-token";
            public static string Session => $"{BaseUrl}api/Auth/session";
            public static string SessionLanguage => $"{BaseUrl}api/Auth/session/lang";
            public static string SessionRevoke => $"{BaseUrl}api/Auth/session/revoke";

            // Password Reset Routes
            public static string ForgotPassword => $"{BaseUrl}api/Auth/forgot-password";
            public static string VerifyResetCode => $"{BaseUrl}api/Auth/verify-reset-code";
            public static string ResetPassword => $"{BaseUrl}api/Auth/reset-password";
            public static string ResetPasswordWithToken => $"{BaseUrl}api/Auth/reset-password-with-token";
        }

        public static class Products
        {
            public static string GetAll => $"{BaseUrl}api/Product?pageIndex={{pi}}&pageSize={{ps}}";
            public static string GetById => $"{BaseUrl}api/Product/{{id}}";
            public static string GetByCategory => $"{BaseUrl}api/Product/category/{{categoryId}}";
            public static string Search => $"{BaseUrl}api/Product/search/{{searchTerm}}";
            public static string GetByFilters => $"{BaseUrl}api/Product/filter";
            public static string Create => $"{BaseUrl}api/Product";
            public static string Update => $"{BaseUrl}api/Product/{{id}}";
            public static string Delete => $"{BaseUrl}api/Product/{{id}}";
        }

        public static class Cart
        {
            public static string GetCart => $"{BaseUrl}api/Cart";
            public static string AddItem => $"{BaseUrl}api/Cart/items";
            public static string UpdateItem => $"{BaseUrl}api/Cart/items/{{cartItemId}}";
            public static string RemoveItem => $"{BaseUrl}api/Cart/items/{{cartItemId}}";
            public static string ClearCart => $"{BaseUrl}api/Cart";
            public static string GetHistory => $"{BaseUrl}api/Cart/history";
            public static string IsProductInCart => $"{BaseUrl}api/Cart/products/{{productId}}";
        }

        public static class Users
        {
            public static string GetAll => $"{BaseUrl}api/Users";
            public static string GetById => $"{BaseUrl}api/Users/{{id}}";
            public static string Create => $"{BaseUrl}api/Users";
            public static string Update => $"{BaseUrl}api/Users/{{id}}";
            public static string Delete => $"{BaseUrl}api/Users/{{id}}";
            public static string AddAddress => $"{BaseUrl}api/Users/{{userId}}/addresses";
            public static string RemoveAddress => $"{BaseUrl}api/Users/{{userId}}/addresses/{{addressId}}";
            public static string SetDefaultAddress => $"{BaseUrl}api/Users/{{userId}}/addresses/{{addressId}}/default";
            public static string ChangePassword => $"{BaseUrl}api/Users/{{userId}}/change-password";
        }

        public static class Orders
        {
            public static string GetById => $"{BaseUrl}api/orders/{{orderId}}";
            public static string GetUserOrders => $"{BaseUrl}api/orders/user/{{userId}}";
            public static string CreateOrder => $"{BaseUrl}api/orders";
            public static string GetAllOrders => $"{BaseUrl}api/orders";
            public static string UpdateOrderStatus => $"{BaseUrl}api/orders/{{id}}/status";
            public static string UpdatePaymentStatus => $"{BaseUrl}api/orders/{{id}}/payment-status";
            public static string CancelOrder => $"{BaseUrl}api/orders/{{id}}/cancel";
        }

        public static class Payments
        {
            public static string GetUserPayments => $"{BaseUrl}api/payments/user/{{userId}}";
            public static string AmwalPayRequest => $"{BaseUrl}api/payments/request";
            public static string VerifyPayment => $"{BaseUrl}api/payments/verify/{{transactionRef}}";
            public static string RefundPayment => $"{BaseUrl}api/payments/refund/{{transactionRef}}";
        }

        public static class StoreSettings
        {
            public static string OwnerAmwalPay => $"{BaseUrl}api/StoreSettings/owner/amwalpay";
        }

        public static class Analytics
        {
            public static string OwnerAnalytics => $"{BaseUrl}api/AnalyticsSettings/owner/analytics";
        }

        public static class Contact
        {
            public static string OwnerContact => $"{BaseUrl}api/ContactSettings/owner/contact";
        }

        public static class DirectTransfer
        {
            public static string Submit => $"{BaseUrl}api/DirectTransfer/submit";
            public static string GetByOrderId => $"{BaseUrl}api/DirectTransfer/order/{{orderId}}";
            public static string GetPending => $"{BaseUrl}api/DirectTransfer/pending";
            public static string Verify => $"{BaseUrl}api/DirectTransfer/verify";
            public static string GetActiveWallets => $"{BaseUrl}api/DirectTransfer/wallets/active";
            public static string GetAllWallets => $"{BaseUrl}api/DirectTransfer/wallets/all";
            public static string CreateWallet => $"{BaseUrl}api/DirectTransfer/wallets";
            public static string UpdateWallet => $"{BaseUrl}api/DirectTransfer/wallets";
            public static string DeleteWallet => $"{BaseUrl}api/DirectTransfer/wallets/{{id}}";
        }

        public static class Wishlist
        {
            public static string GetByUserId => $"{BaseUrl}api/wishlists/user/{{userId}}";
            public static string AddProduct => $"{BaseUrl}api/wishlists/user/{{userId}}/products/{{productId}}";
            public static string RemoveProduct => $"{BaseUrl}api/wishlists/user/{{userId}}/products/{{productId}}";
            public static string RemoveItem => $"{BaseUrl}api/wishlists/items/{{itemId}}";
            public static string IsProductInWishlist => $"{BaseUrl}api/wishlists/user/{{userId}}/products/{{productId}}";
            public static string ClearWishlist => $"{BaseUrl}api/wishlists/user/{{userId}}";
        }

        public static class Categories
        {
            public static string GetAll => $"{BaseUrl}api/Category";
            public static string GetById => $"{BaseUrl}api/Category/{{id}}";
            public static string GetMainCategories => $"{BaseUrl}api/Category/main";
            public static string GetMainCategoriesWithProducts => $"{BaseUrl}api/Category/mainWithProducts/{{count}}";
            public static string GetSubCategories => $"{BaseUrl}api/Category/sub/{{parentId}}";
            public static string Create => $"{BaseUrl}api/Category";
            public static string Update => $"{BaseUrl}api/Category/{{id}}";
            public static string Delete => $"{BaseUrl}api/Category/{{id}}";
        }

        public static class Email
        {
            public static string Contact => $"{BaseUrl}api/Email/contact";
        }

        public static class Reports
        {
            public static string DashboardStats => $"{BaseUrl}api/Reports/dashboard-stats";
            public static string MonthlyRevenue => $"{BaseUrl}api/Reports/monthly-revenue";
            public static string TopSellingProducts => $"{BaseUrl}api/Reports/top-selling-products";
            public static string RecentOrders => $"{BaseUrl}api/Reports/recent-orders";
            public static string CustomerStats => $"{BaseUrl}api/Reports/customer-stats";
            public static string SalesReport => $"{BaseUrl}api/Reports/sales-report";
        }
    }
}
