using ECommerceApp.Application.DTOs;
using ECommerceApp.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class ReportsController : ControllerBase
    {
        private readonly IReportsService _reportsService;
        private readonly ILogger<ReportsController> _logger;

        public ReportsController(IReportsService reportsService, ILogger<ReportsController> logger)
        {
            _reportsService = reportsService;
            _logger = logger;
        }

        [HttpGet("dashboard-stats")]
        public async Task<ActionResult<DashboardStatsDto>> GetDashboardStats()
        {
            try
            {
                var stats = await _reportsService.GetDashboardStatsAsync();
                return Ok(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting dashboard stats");
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب إحصائيات لوحة التحكم" });
            }
        }

        [HttpGet("monthly-revenue")]
        public async Task<ActionResult<MonthlyRevenueDto>> GetMonthlyRevenue()
        {
            try
            {
                var revenue = await _reportsService.GetMonthlyRevenueAsync();
                return Ok(revenue);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting monthly revenue");
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب إيرادات الشهر" });
            }
        }

        [HttpGet("top-selling-products")]
        public async Task<ActionResult<List<TopSellingProductDto>>> GetTopSellingProducts([FromQuery] int count = 10)
        {
            try
            {
                var products = await _reportsService.GetTopSellingProductsAsync(count);
                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting top selling products");
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب المنتجات الأكثر مبيعاً" });
            }
        }

        [HttpGet("recent-orders")]
        public async Task<ActionResult<List<RecentOrderDto>>> GetRecentOrders([FromQuery] int count = 10)
        {
            try
            {
                var orders = await _reportsService.GetRecentOrdersAsync(count);
                return Ok(orders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting recent orders");
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب الطلبات الحديثة" });
            }
        }

        [HttpGet("customer-stats")]
        public async Task<ActionResult<CustomerStatsDto>> GetCustomerStats()
        {
            try
            {
                var stats = await _reportsService.GetCustomerStatsAsync();
                return Ok(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting customer stats");
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب إحصائيات العملاء" });
            }
        }

        [HttpGet("sales-report")]
        public async Task<ActionResult<SalesReportDto>> GetSalesReport(
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null)
        {
            try
            {
                var report = await _reportsService.GetSalesReportAsync(startDate, endDate);
                return Ok(report);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting sales report");
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب تقرير المبيعات" });
            }
        }
    }
}