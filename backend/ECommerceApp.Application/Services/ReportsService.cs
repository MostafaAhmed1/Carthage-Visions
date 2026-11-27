using ECommerceApp.Application.DTOs;
using ECommerceApp.Application.Interfaces;
using ECommerceApp.Domain.Enums;
using ECommerceApp.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace ECommerceApp.Application.Services
{
    public class ReportsService : IReportsService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ReportsService> _logger;

        public ReportsService(IUnitOfWork unitOfWork, ILogger<ReportsService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<DashboardStatsDto> GetDashboardStatsAsync()
        {
            try
            {
                var users = await _unitOfWork.Users.GetAllAsync();
                var products = await _unitOfWork.Products.GetAllAsync();
                var orders = await _unitOfWork.Orders.GetAllOrdersAsync();

                var currentMonth = DateTime.Now.Month;
                var currentYear = DateTime.Now.Year;

                var monthlyOrders = orders.Where(o => o.CreatedAt.Month == currentMonth && o.CreatedAt.Year == currentYear);
                var completedOrders = orders.Where(o => o.Status == OrderStatus.Delivered);
                var monthlyRevenue = monthlyOrders.Where(o => o.Status == OrderStatus.Delivered).Sum(o => o.TotalAmount);

                var newCustomersThisMonth = users.Count(u => u.CreatedAt.Month == currentMonth && u.CreatedAt.Year == currentYear);
                var lowStockProducts = products.Count(p => p.StockQuantity <= 2);

                return new DashboardStatsDto
                {
                    TotalUsers = users.Count(),
                    TotalProducts = products.Count(),
                    TotalOrders = orders.Count(),
                    TotalRevenue = completedOrders.Sum(o => o.TotalAmount),
                    PendingOrders = orders.Count(o => o.Status == OrderStatus.Pending),
                    CompletedOrders = orders.Count(o => o.Status == OrderStatus.Delivered),
                    CancelledOrders = orders.Count(o => o.Status == OrderStatus.Cancelled),
                    MonthlyRevenue = monthlyRevenue,
                    MonthlyOrders = monthlyOrders.Count(),
                    NewCustomersThisMonth = newCustomersThisMonth,
                    LowStockProducts = lowStockProducts
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting dashboard stats");
                throw;
            }
        }

        public async Task<MonthlyRevenueDto> GetMonthlyRevenueAsync()
        {
            try
            {
                var orders = await _unitOfWork.Orders.GetAllOrdersAsync();
                var completedOrders = orders.Where(o => o.Status == OrderStatus.Delivered);

                var currentMonth = DateTime.Now.Month;
                var currentYear = DateTime.Now.Year;
                var previousMonth = currentMonth == 1 ? 12 : currentMonth - 1;
                var previousYear = currentMonth == 1 ? currentYear - 1 : currentYear;

                var currentMonthOrders = completedOrders.Where(o => o.CreatedAt.Month == currentMonth && o.CreatedAt.Year == currentYear);
                var previousMonthOrders = completedOrders.Where(o => o.CreatedAt.Month == previousMonth && o.CreatedAt.Year == previousYear);

                var currentMonthRevenue = currentMonthOrders.Sum(o => o.TotalAmount);
                var previousMonthRevenue = previousMonthOrders.Sum(o => o.TotalAmount);

                var growthPercentage = previousMonthRevenue > 0 
                    ? ((currentMonthRevenue - previousMonthRevenue) / previousMonthRevenue) * 100 
                    : 0;

                return new MonthlyRevenueDto
                {
                    CurrentMonthRevenue = currentMonthRevenue,
                    PreviousMonthRevenue = previousMonthRevenue,
                    GrowthPercentage = growthPercentage,
                    CurrentMonthOrders = currentMonthOrders.Count(),
                    PreviousMonthOrders = previousMonthOrders.Count()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting monthly revenue");
                throw;
            }
        }

        public async Task<List<TopSellingProductDto>> GetTopSellingProductsAsync(int count = 10)
        {
            try
            {
                var orders = await _unitOfWork.Orders.GetAllOrdersAsync();
                var completedOrders = orders.Where(o => o.Status == OrderStatus.Delivered);

                var productSales = completedOrders
                    .SelectMany(o => o.Items)
                    .Where(oi => oi.Product != null)
                    .GroupBy(oi => new { oi.ProductId, ProductName = oi.Product.Name, CategoryName = oi.Product.Category?.Name })
                    .Select(g => new TopSellingProductDto
                    {
                        ProductId = g.Key.ProductId,
                        ProductName = g.Key.ProductName,
                        CategoryName = g.Key.CategoryName ?? "غير محدد",
                        TotalSold = g.Sum(oi => oi.Quantity),
                        TotalRevenue = g.Sum(oi => oi.UnitPrice * oi.Quantity),
                        ImageUrl = g.First().Product.Images?.FirstOrDefault()?.Url
                    })
                    .OrderByDescending(p => p.TotalSold)
                    .Take(count)
                    .ToList();

                return productSales;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting top selling products");
                throw;
            }
        }

        public async Task<List<RecentOrderDto>> GetRecentOrdersAsync(int count = 10)
        {
            try
            {
                var orders = await _unitOfWork.Orders.GetAllOrdersAsync();

                var recentOrders = orders
                    .Where(o => o.User != null)
                    .OrderByDescending(o => o.CreatedAt)
                    .Take(count)
                    .Select(o => new RecentOrderDto
                    {
                        OrderId = o.Id,
                        OrderNumber = o.OrderNumber,
                        CustomerName = o.User.FirstName ?? "غير محدد",
                        CustomerEmail = o.User.Email ?? "",
                        TotalAmount = o.TotalAmount,
                        Status = o.Status,
                        OrderDate = o.CreatedAt,
                        ItemsCount = o.Items?.Count ?? 0
                    })
                    .ToList();

                return recentOrders;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting recent orders");
                throw;
            }
        }

        public async Task<CustomerStatsDto> GetCustomerStatsAsync()
        {
            try
            {
                var users = await _unitOfWork.Users.GetAllAsync();
                var orders = await _unitOfWork.Orders.GetAllOrdersAsync();
                var completedOrders = orders.Where(o => o.Status == OrderStatus.Delivered);

                var currentMonth = DateTime.Now.Month;
                var currentYear = DateTime.Now.Year;

                var newCustomersThisMonth = users.Count(u => u.CreatedAt.Month == currentMonth && u.CreatedAt.Year == currentYear);
                var activeCustomers = orders.Select(o => o.UserId).Distinct().Count();
                var averageOrderValue = completedOrders.Any() ? completedOrders.Average(o => o.TotalAmount) : 0;
                var repeatCustomers = orders.GroupBy(o => o.UserId).Count(g => g.Count() > 1);

                return new CustomerStatsDto
                {
                    TotalCustomers = users.Count(),
                    NewCustomersThisMonth = newCustomersThisMonth,
                    ActiveCustomers = activeCustomers,
                    AverageOrderValue = averageOrderValue,
                    RepeatCustomers = repeatCustomers
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting customer stats");
                throw;
            }
        }

        public async Task<SalesReportDto> GetSalesReportAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            try
            {
                startDate ??= DateTime.Now.AddDays(-30);
                endDate ??= DateTime.Now;

                var orders = await _unitOfWork.Orders.GetAllOrdersAsync();
                var filteredOrders = orders.Where(o => o.CreatedAt >= startDate && o.CreatedAt <= endDate && o.Status == OrderStatus.Delivered);

                var totalRevenue = filteredOrders.Sum(o => o.TotalAmount);
                var totalOrders = filteredOrders.Count();
                var totalItemsSold = filteredOrders.SelectMany(o => o.Items).Sum(oi => oi.Quantity);
                var averageOrderValue = totalOrders > 0 ? totalRevenue / totalOrders : 0;

                var dailySales = filteredOrders
                    .GroupBy(o => o.CreatedAt.Date)
                    .Select(g => new DailySalesDto
                    {
                        Date = g.Key,
                        Revenue = g.Sum(o => o.TotalAmount),
                        OrdersCount = g.Count()
                    })
                    .OrderBy(d => d.Date)
                    .ToList();

                var categorySales = filteredOrders
                    .SelectMany(o => o.Items)
                    .Where(oi => oi.Product.CategoryId.HasValue && oi.Product.Category != null)
                    .GroupBy(oi => new { oi.Product.CategoryId.Value, oi.Product.Category.Name })
                    .Select(g => new CategorySalesDto
                    {
                        CategoryId = g.Key.Value,
                        CategoryName = g.Key.Name,
                        Revenue = g.Sum(oi => oi.UnitPrice * oi.Quantity),
                        ProductsSold = g.Sum(oi => oi.Quantity)
                    })
                    .OrderByDescending(c => c.Revenue)
                    .ToList();

                return new SalesReportDto
                {
                    TotalRevenue = totalRevenue,
                    TotalOrders = totalOrders,
                    TotalItemsSold = totalItemsSold,
                    AverageOrderValue = averageOrderValue,
                    DailySales = dailySales,
                    CategorySales = categorySales
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting sales report");
                throw;
            }
        }
    }
}