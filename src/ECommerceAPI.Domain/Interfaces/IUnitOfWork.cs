namespace ECommerceAPI.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IProductRepository Products { get; }
    ICategoryRepository Categories { get; }
    IOrderRepository Orders { get; }
    ICartRepository Cart { get; }
    IUserRepository Users { get; }
    Task<int> SaveChangesAsync();
}
