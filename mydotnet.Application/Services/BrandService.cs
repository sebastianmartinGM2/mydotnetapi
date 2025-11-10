using mydotnet.Application.Services.Interfaces;
using mydotnet.Domain.Entities;
using mydotnet.Repository.Repositories.Interfaces;

namespace mydotnet.Application.Services
{
    public class BrandService(IMongoRepository<Brand> mongoRepository) : IBrandService
    {
        private readonly IMongoRepository<Brand> _mongoRepository = mongoRepository;
        public async Task<IReadOnlyList<Brand>> GetAllAsync(CancellationToken ct = default)
        {
            return await _mongoRepository.FindAsync(_ => true, ct);
        }
        public async Task<Brand?> GetByIdAsync(string id, CancellationToken ct = default)
        {
            return await _mongoRepository.GetByIdAsync(id, ct);
        }
        public async Task InsertAsync(Brand entity, CancellationToken ct = default)
        {
            await _mongoRepository.InsertAsync(entity, ct);
        }
        public async Task<bool> UpdateAsync(string id, Brand entity, CancellationToken ct = default)
        {
            return await _mongoRepository.UpdateAsync(id, entity, ct);
        }
        public async Task<long> DeleteAsync(string id, CancellationToken ct = default)
        {
            return await _mongoRepository.DeleteAsync(id, ct);
        }
    }
}
