using mydotnet.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mydotnet.Application.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken ct = default);
        Task<Category?> GetByIdAsync(string id, CancellationToken ct = default);
        Task InsertAsync(Category entity, CancellationToken ct = default);
        Task<bool> UpdateAsync(string id, Category entity, CancellationToken ct = default);
        Task<long> DeleteAsync(string id, CancellationToken ct = default);
    }
}
