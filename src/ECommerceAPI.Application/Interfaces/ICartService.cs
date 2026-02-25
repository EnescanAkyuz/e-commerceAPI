using ECommerceAPI.Application.DTOs.Cart;

namespace ECommerceAPI.Application.Interfaces;

public interface ICartService
{
    Task<IEnumerable<CartItemDto>> GetCartItemsAsync(int userId);
    Task<CartItemDto> AddToCartAsync(int userId, AddToCartDto dto);
    Task<CartItemDto?> UpdateCartItemAsync(int userId, int cartItemId, UpdateCartItemDto dto);
    Task<bool> RemoveFromCartAsync(int userId, int cartItemId);
    Task ClearCartAsync(int userId);
}
