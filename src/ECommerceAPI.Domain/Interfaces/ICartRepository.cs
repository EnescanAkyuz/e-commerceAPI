using ECommerceAPI.Domain.Entities;

namespace ECommerceAPI.Domain.Interfaces;

public interface ICartRepository : IGenericRepository<CartItem>
{
    Task<IEnumerable<CartItem>> GetCartItemsByUserIdAsync(int userId);
    Task<CartItem?> GetCartItemAsync(int userId, int productId);
    Task ClearCartAsync(int userId);
}
