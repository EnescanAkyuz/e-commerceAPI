using ECommerceAPI.Application.DTOs.Order;

namespace ECommerceAPI.Application.Interfaces;

public interface IOrderService
{
    Task<OrderDto> CreateOrderAsync(int userId, CreateOrderDto dto);
    Task<IEnumerable<OrderDto>> GetAllOrdersAsync();
    Task<IEnumerable<OrderDto>> GetUserOrdersAsync(int userId);
    Task<OrderDto?> GetOrderByIdAsync(int id, int userId);
    Task<OrderDto?> UpdateOrderStatusAsync(int id, UpdateOrderStatusDto dto);
}
