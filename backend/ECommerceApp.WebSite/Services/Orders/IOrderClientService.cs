using ECommerceApp.Application.Common;
using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Dtos.Common;
using ECommerceApp.Domain.Enums;

namespace ECommerceApp.WebSite.Services.Orders;

public interface IOrderClientService
{
    Task<Result<List<OrderDto>>> GetUserOrdersAsync(Guid userId);
    Task<Result<OrderDto>> CreateOrderAsync(CreateOrderDto createOrderDto);
    Task<Result<OrderDto>> GetOrderByIdAsync(Guid userId);
    Task<Result<PaginatedList<OrderDto>>> GetAllOrdersAsync(int pageIndex = 1, int pageSize = 10);
    Task<Result<OrderDto>> UpdateOrderStatusAsync(Guid orderId, OrderStatus status);
    Task<Result<OrderDto>> UpdatePaymentStatusAsync(Guid orderId, PaymentStatus status);
    Task<Result<bool>> CancelOrderAsync(Guid orderId);
}