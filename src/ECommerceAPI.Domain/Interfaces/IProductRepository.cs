using ECommerceAPI.Domain.Entities;

namespace ECommerceAPI.Domain.Interfaces;

public interface IProductRepository : IGenericRepository<Product>
{
    Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId);
    Task<IEnumerable<Product>> GetProductsWithCategoryAsync();
    Task<Product?> GetProductWithCategoryAsync(int id);
    Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm);
    Task<(IEnumerable<Product> Products, int TotalCount)> GetPagedProductsAsync(
        int pageNumber, int pageSize, int? categoryId = null, string? searchTerm = null,
        decimal? minPrice = null, decimal? maxPrice = null, string? sortBy = null, bool sortDescending = false);
}
