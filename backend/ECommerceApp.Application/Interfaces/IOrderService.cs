using ECommerceApp.Application.Dtos;
using ECommerceApp.Application.Dtos.Common;
using ECommerceApp.Domain.Enums;

namespace ECommerceApp.Application.Interfaces
{
    public interface IOrderService
    {
        Task<OrderDto> GetByIdAsync(Guid id);
        Task<PaginatedList<OrderDto>> GetAllOrdersAsync(int pageIndex = 1, int pageSize = 10);
        Task<IEnumerable<OrderDto>> GetUserOrdersAsync(Guid userId);
        Task<OrderDto> CreateAsync(CreateOrderDto createOrderDto);
        Task<OrderDto> UpdateStatusAsync(Guid id, OrderStatus status);
        Task<OrderDto> UpdatePaymentStatusAsync(Guid id, PaymentStatus status);
        Task<bool> CancelOrderAsync(Guid id);
    }
}