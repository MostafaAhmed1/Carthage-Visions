using ECommerceApp.Application.DTOs;

namespace ECommerceApp.Application.Interfaces
{
    public interface IReportsService
    {
        Task<DashboardStatsDto> GetDashboardStatsAsync();
        Task<MonthlyRevenueDto> GetMonthlyRevenueAsync();
        Task<List<TopSellingProductDto>> GetTopSellingProductsAsync(int count = 10);
        Task<List<RecentOrderDto>> GetRecentOrdersAsync(int count = 10);
        Task<CustomerStatsDto> GetCustomerStatsAsync();
        Task<SalesReportDto> GetSalesReportAsync(DateTime? startDate = null, DateTime? endDate = null);
    }
}