using System.Security.Claims;
using ECommerceAPI.Application.DTOs.Cart;
using ECommerceAPI.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAPI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>
    /// Kullanıcının sepetini gösterir
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CartItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CartItemDto>>> GetCart()
    {
        var items = await _cartService.GetCartItemsAsync(GetUserId());
        return Ok(items);
    }

    /// <summary>
    /// Sepete ürün ekler
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(CartItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CartItemDto>> AddToCart([FromBody] AddToCartDto dto)
    {
        var item = await _cartService.AddToCartAsync(GetUserId(), dto);
        return Ok(item);
    }

    /// <summary>
    /// Sepet kalemini günceller
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(CartItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CartItemDto>> UpdateCartItem(int id, [FromBody] UpdateCartItemDto dto)
    {
        var item = await _cartService.UpdateCartItemAsync(GetUserId(), id, dto);
        if (item == null) return NotFound(new { message = "Sepet kalemi bulunamadı." });
        return Ok(item);
    }

    /// <summary>
    /// Sepetten ürün çıkarır
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveFromCart(int id)
    {
        var result = await _cartService.RemoveFromCartAsync(GetUserId(), id);
        if (!result) return NotFound(new { message = "Sepet kalemi bulunamadı." });
        return NoContent();
    }

    /// <summary>
    /// Sepeti temizler
    /// </summary>
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ClearCart()
    {
        await _cartService.ClearCartAsync(GetUserId());
        return NoContent();
    }
}
