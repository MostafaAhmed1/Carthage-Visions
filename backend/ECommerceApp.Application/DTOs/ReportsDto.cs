using ECommerceApp.Domain.Enums;

namespace ECommerceApp.Application.DTOs
{
    public class DashboardStatsDto
    {
        public int TotalUsers { get; set; }
        public int TotalProducts { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int PendingOrders { get; set; }
        public int CompletedOrders { get; set; }
        public int CancelledOrders { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public int MonthlyOrders { get; set; }
        public int NewCustomersThisMonth { get; set; }
        public int LowStockProducts { get; set; }
    }

    public class MonthlyRevenueDto
    {
        public decimal CurrentMonthRevenue { get; set; }
        public decimal PreviousMonthRevenue { get; set; }
        public decimal GrowthPercentage { get; set; }
        public int CurrentMonthOrders { get; set; }
        public int PreviousMonthOrders { get; set; }
    }

    public class TopSellingProductDto
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; }
        public string CategoryName { get; set; }
        public int TotalSold { get; set; }
        public decimal TotalRevenue { get; set; }
        public string? ImageUrl { get; set; }
    }

    public class RecentOrderDto
    {
        public Guid OrderId { get; set; }
        public string OrderNumber { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; }
        public DateTime OrderDate { get; set; }
        public int ItemsCount { get; set; }
    }

    public class CustomerStatsDto
    {
        public int TotalCustomers { get; set; }
        public int NewCustomersThisMonth { get; set; }
        public int ActiveCustomers { get; set; }
        public decimal AverageOrderValue { get; set; }
        public int RepeatCustomers { get; set; }
    }

    public class SalesReportDto
    {
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public int TotalItemsSold { get; set; }
        public decimal AverageOrderValue { get; set; }
        public List<DailySalesDto> DailySales { get; set; } = new();
        public List<CategorySalesDto> CategorySales { get; set; } = new();
    }

    public class DailySalesDto
    {
        public DateTime Date { get; set; }
        public decimal Revenue { get; set; }
        public int OrdersCount { get; set; }
    }

    public class CategorySalesDto
    {
        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; }
        public decimal Revenue { get; set; }
        public int ProductsSold { get; set; }
    }
}