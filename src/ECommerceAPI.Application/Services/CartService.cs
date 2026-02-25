using AutoMapper;
using ECommerceAPI.Application.DTOs.Cart;
using ECommerceAPI.Application.Interfaces;
using ECommerceAPI.Domain.Entities;
using ECommerceAPI.Domain.Interfaces;

namespace ECommerceAPI.Application.Services;

public class CartService : ICartService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CartService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CartItemDto>> GetCartItemsAsync(int userId)
    {
        var items = await _unitOfWork.Cart.GetCartItemsByUserIdAsync(userId);
        return _mapper.Map<IEnumerable<CartItemDto>>(items);
    }

    public async Task<CartItemDto> AddToCartAsync(int userId, AddToCartDto dto)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(dto.ProductId);
        if (product == null)
            throw new InvalidOperationException("Ürün bulunamadı.");

        if (product.Stock < dto.Quantity)
            throw new InvalidOperationException($"Yetersiz stok. Mevcut: {product.Stock}");

        // Check if already in cart
        var existingItem = await _unitOfWork.Cart.GetCartItemAsync(userId, dto.ProductId);
        if (existingItem != null)
        {
            existingItem.Quantity += dto.Quantity;
            _unitOfWork.Cart.Update(existingItem);
        }
        else
        {
            existingItem = new CartItem
            {
                UserId = userId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity
            };
            await _unitOfWork.Cart.AddAsync(existingItem);
        }

        await _unitOfWork.SaveChangesAsync();

        // Reload with product info
        var item = await _unitOfWork.Cart.GetCartItemAsync(userId, dto.ProductId);
        return _mapper.Map<CartItemDto>(item!);
    }

    public async Task<CartItemDto?> UpdateCartItemAsync(int userId, int cartItemId, UpdateCartItemDto dto)
    {
        var item = await _unitOfWork.Cart.GetByIdAsync(cartItemId);
        if (item == null || item.UserId != userId) return null;

        if (dto.Quantity <= 0)
        {
            _unitOfWork.Cart.Remove(item);
            await _unitOfWork.SaveChangesAsync();
            return null;
        }

        item.Quantity = dto.Quantity;
        _unitOfWork.Cart.Update(item);
        await _unitOfWork.SaveChangesAsync();

        var updated = await _unitOfWork.Cart.GetCartItemAsync(userId, item.ProductId);
        return _mapper.Map<CartItemDto>(updated!);
    }

    public async Task<bool> RemoveFromCartAsync(int userId, int cartItemId)
    {
        var item = await _unitOfWork.Cart.GetByIdAsync(cartItemId);
        if (item == null || item.UserId != userId) return false;

        _unitOfWork.Cart.Remove(item);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task ClearCartAsync(int userId)
    {
        await _unitOfWork.Cart.ClearCartAsync(userId);
        await _unitOfWork.SaveChangesAsync();
    }
}
