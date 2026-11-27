using ECommerceApp.Application.Dtos;
using ECommerceApp.WebSite.Helpers;

namespace ECommerceApp.WebSite.Services.Cart;

public class CartStateService : ICartStateService
{
    private readonly ICartClientService _cartClientService;
    private CartDto? _currentCart;
    private int _cartItemCount = 0;

    public event Action<int>? OnCartItemCountChanged;
    public event Action<CartDto?>? OnCartChanged;

    public int CartItemCount => _cartItemCount;
    public CartDto? CurrentCart => _currentCart;

    public CartStateService(ICartClientService cartClientService)
    {
        _cartClientService = cartClientService;
    }

    public async Task LoadCartAsync()
    {
        try
        {
            var currentUserId = await AppHelper.GetCurrentUserIdFromToken();
            if (currentUserId == Guid.Empty)
            {
                ClearCart();
                return;
            }

            var result = await _cartClientService.GetCartAsync();
            if (result.Success && result.Data != null)
            {
                _currentCart = result.Data;
                _cartItemCount = _currentCart.Items?.Sum(item => item.Quantity) ?? 0;
            }
            else
            {
                _currentCart = null;
                _cartItemCount = 0;
            }

            OnCartChanged?.Invoke(_currentCart);
            OnCartItemCountChanged?.Invoke(_cartItemCount);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading cart: {ex.Message}");
            ClearCart();
        }
    }

    public async Task RefreshCartAsync()
    {
        await LoadCartAsync();
    }

    public void NotifyCartChanged(CartDto? cart)
    {
        _currentCart = cart;
        _cartItemCount = cart?.Items?.Sum(item => item.Quantity) ?? 0;
        
        OnCartChanged?.Invoke(_currentCart);
        OnCartItemCountChanged?.Invoke(_cartItemCount);
    }

    public void NotifyItemAdded()
    {
        _ = Task.Run(async () => await RefreshCartAsync());
    }

    public void NotifyItemRemoved()
    {
        _ = Task.Run(async () => await RefreshCartAsync());
    }

    public void ClearCart()
    {
        _currentCart = null;
        _cartItemCount = 0;
        
        OnCartChanged?.Invoke(_currentCart);
        OnCartItemCountChanged?.Invoke(_cartItemCount);
    }
}