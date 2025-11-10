using mydotnet.Application.Services.Interfaces;
using mydotnet.Domain.Entities;
using mydotnet.Repository.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mydotnet.Application.Services
{
    public class CategoryService(IMongoRepository<Category> mongoRepository) : ICategoryService
    {
        private readonly IMongoRepository<Category> _mongoRepository = mongoRepository;
        public async Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken ct = default)
        {
            return await _mongoRepository.FindAsync(_ => true, ct);
        }
        public async Task<Category?> GetByIdAsync(string id, CancellationToken ct = default)
        {
            return await _mongoRepository.GetByIdAsync(id, ct);
        }
        public async Task InsertAsync(Category entity, CancellationToken ct = default)
        {
            await _mongoRepository.InsertAsync(entity, ct);
        }
        public async Task<bool> UpdateAsync(string id, Category entity, CancellationToken ct = default)
        {
            return await _mongoRepository.UpdateAsync(id, entity, ct);
        }
        public async Task<long> DeleteAsync(string id, CancellationToken ct = default)
        {
            return await _mongoRepository.DeleteAsync(id, ct);
        }
    }
}
