using ECommerceApp.Application.DTOs;
using ECommerceApp.WebSite.Helpers;
using System.Net.Http.Headers;
using System.Text.Json;

namespace ECommerceApp.WebSite.Services.Reports
{
    public class ReportsService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ReportsService> _logger;

        public ReportsService(HttpClient httpClient, ILogger<ReportsService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<DashboardStatsDto?> GetDashboardStatsAsync(string token)
        {
            try
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                var response = await _httpClient.GetAsync(ApiRoutes.Reports.DashboardStats);
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<DashboardStatsDto>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
                
                _logger.LogWarning("Failed to get dashboard stats. Status: {StatusCode}", response.StatusCode);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting dashboard stats");
                return null;
            }
        }

        public async Task<MonthlyRevenueDto?> GetMonthlyRevenueAsync(string token)
        {
            try
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                var response = await _httpClient.GetAsync(ApiRoutes.Reports.MonthlyRevenue);
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<MonthlyRevenueDto>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
                
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting monthly revenue");
                return null;
            }
        }

        public async Task<List<TopSellingProductDto>?> GetTopSellingProductsAsync(string token, int count = 10)
        {
            try
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                var response = await _httpClient.GetAsync($"{ApiRoutes.Reports.TopSellingProducts}?count={count}");
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<TopSellingProductDto>>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
                
                return new List<TopSellingProductDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting top selling products");
                return new List<TopSellingProductDto>();
            }
        }

        public async Task<List<RecentOrderDto>?> GetRecentOrdersAsync(string token, int count = 10)
        {
            try
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                var response = await _httpClient.GetAsync($"{ApiRoutes.Reports.RecentOrders}?count={count}");
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<RecentOrderDto>>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
                
                return new List<RecentOrderDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting recent orders");
                return new List<RecentOrderDto>();
            }
        }

        public async Task<CustomerStatsDto?> GetCustomerStatsAsync(string token)
        {
            try
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                var response = await _httpClient.GetAsync(ApiRoutes.Reports.CustomerStats);
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<CustomerStatsDto>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
                
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting customer stats");
                return null;
            }
        }

        public async Task<SalesReportDto?> GetSalesReportAsync(string token, DateTime? startDate = null, DateTime? endDate = null)
        {
            try
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                
                var queryParams = new List<string>();
                if (startDate.HasValue)
                    queryParams.Add($"startDate={startDate.Value:yyyy-MM-dd}");
                if (endDate.HasValue)
                    queryParams.Add($"endDate={endDate.Value:yyyy-MM-dd}");
                
                var queryString = queryParams.Any() ? "?" + string.Join("&", queryParams) : "";
                var response = await _httpClient.GetAsync($"{ApiRoutes.Reports.SalesReport}{queryString}");
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<SalesReportDto>(content, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
                
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting sales report");
                return null;
            }
        }
    }
}