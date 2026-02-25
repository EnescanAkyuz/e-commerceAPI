using AutoMapper;
using ECommerceAPI.Application.DTOs.Order;
using ECommerceAPI.Application.Interfaces;
using ECommerceAPI.Domain.Entities;
using ECommerceAPI.Domain.Interfaces;

namespace ECommerceAPI.Application.Services;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public OrderService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<OrderDto> CreateOrderAsync(int userId, CreateOrderDto dto)
    {
        // Get user's cart items
        var cartItems = await _unitOfWork.Cart.GetCartItemsByUserIdAsync(userId);
        var cartList = cartItems.ToList();

        if (!cartList.Any())
            throw new InvalidOperationException("Sepetiniz boş. Sipariş oluşturmak için sepete ürün ekleyin.");

        // Create order
        var order = new Order
        {
            UserId = userId,
            OrderDate = DateTime.UtcNow,
            ShippingAddress = dto.ShippingAddress,
            OrderItems = new List<OrderItem>()
        };

        decimal totalAmount = 0;

        foreach (var cartItem in cartList)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(cartItem.ProductId);
            if (product == null)
                throw new InvalidOperationException($"Ürün bulunamadı: {cartItem.ProductId}");

            if (product.Stock < cartItem.Quantity)
                throw new InvalidOperationException($"Yetersiz stok: '{product.Name}' için {cartItem.Quantity} adet istendi, {product.Stock} adet mevcut.");

            order.OrderItems.Add(new OrderItem
            {
                ProductId = cartItem.ProductId,
                Quantity = cartItem.Quantity,
                UnitPrice = product.Price
            });

            totalAmount += product.Price * cartItem.Quantity;

            // Reduce stock
            product.Stock -= cartItem.Quantity;
            _unitOfWork.Products.Update(product);
        }

        order.TotalAmount = totalAmount;

        await _unitOfWork.Orders.AddAsync(order);

        // Clear the cart
        await _unitOfWork.Cart.ClearCartAsync(userId);

        await _unitOfWork.SaveChangesAsync();

        var createdOrder = await _unitOfWork.Orders.GetOrderWithItemsAsync(order.Id);
        return _mapper.Map<OrderDto>(createdOrder!);
    }

    public async Task<IEnumerable<OrderDto>> GetAllOrdersAsync()
    {
        var orders = await _unitOfWork.Orders.GetAllOrdersAsync();
        return _mapper.Map<IEnumerable<OrderDto>>(orders);
    }

    public async Task<IEnumerable<OrderDto>> GetUserOrdersAsync(int userId)
    {
        var orders = await _unitOfWork.Orders.GetOrdersByUserIdAsync(userId);
        return _mapper.Map<IEnumerable<OrderDto>>(orders);
    }

    public async Task<OrderDto?> GetOrderByIdAsync(int id, int userId)
    {
        var order = await _unitOfWork.Orders.GetOrderWithItemsAsync(id);
        if (order == null || order.UserId != userId) return null;
        return _mapper.Map<OrderDto>(order);
    }

    public async Task<OrderDto?> UpdateOrderStatusAsync(int id, UpdateOrderStatusDto dto)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(id);
        if (order == null) return null;

        order.Status = dto.Status;
        _unitOfWork.Orders.Update(order);
        await _unitOfWork.SaveChangesAsync();

        var updated = await _unitOfWork.Orders.GetOrderWithItemsAsync(id);
        return _mapper.Map<OrderDto>(updated!);
    }
}
