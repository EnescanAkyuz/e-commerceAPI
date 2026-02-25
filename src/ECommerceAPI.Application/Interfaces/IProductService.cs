using ECommerceAPI.Application.DTOs.Product;
using ECommerceAPI.Application.DTOs.Common;

namespace ECommerceAPI.Application.Interfaces;

public interface IProductService
{
    Task<PagedResultDto<ProductDto>> GetProductsAsync(
        int pageNumber = 1, int pageSize = 10, int? categoryId = null,
        string? searchTerm = null, decimal? minPrice = null, decimal? maxPrice = null,
        string? sortBy = null, bool sortDescending = false);
    Task<ProductDto?> GetProductByIdAsync(int id);
    Task<ProductDto> CreateProductAsync(CreateProductDto dto);
    Task<ProductDto?> UpdateProductAsync(int id, UpdateProductDto dto);
    Task<bool> DeleteProductAsync(int id);
}
