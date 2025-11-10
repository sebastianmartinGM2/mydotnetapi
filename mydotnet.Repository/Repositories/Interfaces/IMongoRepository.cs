using mydotnet.Domain.Entities.Interfaces;
using System.Linq.Expressions;

namespace mydotnet.Repository.Repositories.Interfaces;

public interface IMongoRepository<T> where T : IEntityBase
{
    Task<T?> GetByIdAsync(string id, CancellationToken ct = default);
    Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
    Task<(IReadOnlyList<T> Items, long Total)> FindPagedAsync(Expression<Func<T, bool>> predicate, int skip, int take, CancellationToken ct = default);
    Task InsertAsync(T entity, CancellationToken ct = default);
    Task InsertManyAsync(IEnumerable<T> entities, CancellationToken ct = default);
    Task<bool> UpdateAsync(string id, T entity, CancellationToken ct = default);
    Task<long> DeleteAsync(string id, CancellationToken ct = default);
    Task<long> DeleteManyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
}
