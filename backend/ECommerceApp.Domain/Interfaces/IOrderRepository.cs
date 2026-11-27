using ECommerceApp.Domain.Entities;
using ECommerceApp.Domain.Enums;

namespace ECommerceApp.Domain.Interfaces;

public interface IOrderRepository : IGenericRepository<Order>
{
    Task<IReadOnlyList<Order>> GetAllOrdersAsync();
    Task<IReadOnlyList<Order>> GetUserOrdersAsync(Guid userId);
    Task<Order> GetOrderWithItemsAsync(Guid orderId);
    Task<IReadOnlyList<Order>> GetOrdersByStatusAsync(Guid userId, OrderStatus status);
    Task<IReadOnlyList<Order>> GetOrdersByEmailAsync(string email);
}