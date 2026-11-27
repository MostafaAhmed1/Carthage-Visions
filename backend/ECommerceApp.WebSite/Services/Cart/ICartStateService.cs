using ECommerceApp.Application.Dtos;

namespace ECommerceApp.WebSite.Services.Cart;

public interface ICartStateService
{
    event Action<int> OnCartItemCountChanged;
    event Action<CartDto?> OnCartChanged;
    
    int CartItemCount { get; }
    CartDto? CurrentCart { get; }
    
    Task LoadCartAsync();
    Task RefreshCartAsync();
    void NotifyCartChanged(CartDto? cart);
    void NotifyItemAdded();
    void NotifyItemRemoved();
    void ClearCart();
}