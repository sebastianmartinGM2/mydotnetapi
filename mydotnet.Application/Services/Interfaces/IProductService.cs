using mydotnet.Domain.Entities;

namespace mydotnet.Application.Services.Interfaces
{
    public interface IProductService
    {
        Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default);
        Task<Product?> GetByIdAsync(string id, CancellationToken ct = default);
        Task InsertAsync(Product entity, CancellationToken ct = default);
        Task<bool> UpdateAsync(string id, Product entity, CancellationToken ct = default);
        Task<long> DeleteAsync(string id, CancellationToken ct = default);
    }
}
