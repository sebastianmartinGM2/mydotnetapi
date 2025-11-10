using mydotnet.Domain.Entities;

namespace mydotnet.Application.Services.Interfaces
{
    public interface IBrandService
    {
        Task<IReadOnlyList<Brand>> GetAllAsync(CancellationToken ct = default);
        Task<Brand?> GetByIdAsync(string id, CancellationToken ct = default);
        Task InsertAsync(Brand entity, CancellationToken ct = default);
        Task<bool> UpdateAsync(string id, Brand entity, CancellationToken ct = default);
        Task<long> DeleteAsync(string id, CancellationToken ct = default);
    }
}
