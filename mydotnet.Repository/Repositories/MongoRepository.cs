using System.Linq.Expressions;
using MongoDB.Driver;
using mydotnet.Repository.Database;
using mydotnet.Domain.Entities.Interfaces;
using mydotnet.Repository.Repositories.Interfaces;

namespace mydotnet.Repository.Repositories;

public sealed class MongoRepository<T> : IMongoRepository<T> where T : IEntityBase
{
    private readonly IMongoCollection<T> _collection;

    public MongoRepository(MongoDbContext context)
    {
        _collection = context.GetCollection<T>();
    }

    public async Task<T?> GetByIdAsync(string id, CancellationToken ct = default)
    {
        var guid = Guid.Parse(id);
        var filter = Builders<T>.Filter.Eq(e => e.Id, guid);
        return await _collection.Find(filter).FirstOrDefaultAsync(ct);
    }

    public async Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
    {
        return await _collection.Find(predicate).ToListAsync(ct);
    }

    public async Task<(IReadOnlyList<T> Items, long Total)> FindPagedAsync(Expression<Func<T, bool>> predicate, int skip, int take, CancellationToken ct = default)
    {
        var query = _collection.Find(predicate);
        var total = await query.CountDocumentsAsync(ct);
        var items = await query.Skip(skip).Limit(take).ToListAsync(ct);
        return (items, total);
    }

    public async Task InsertAsync(T entity, CancellationToken ct = default)
    {
        if (entity.Id == Guid.Empty)
        {
            entity.Id = Guid.NewGuid();
        }
        entity.CreatedAt = DateTime.UtcNow;
        entity.ModifiedAt = entity.CreatedAt;
        await _collection.InsertOneAsync(entity, cancellationToken: ct);
    }

    public async Task InsertManyAsync(IEnumerable<T> entities, CancellationToken ct = default)
    {
        var utcNow = DateTime.UtcNow;
        foreach (var e in entities)
        {
            if (e.Id == Guid.Empty)
            {
                e.Id = Guid.NewGuid();
            }
            e.CreatedAt = utcNow;
            e.ModifiedAt = utcNow;
        }
        await _collection.InsertManyAsync(entities, cancellationToken: ct);
    }

    public async Task<bool> UpdateAsync(string id, T entity, CancellationToken ct = default)
    {
        var guid = Guid.Parse(id);
        // Ensure the replacement document keeps the same _id to avoid immutable field errors.
        if (entity.Id == Guid.Empty)
        {
            entity.Id = guid;
        }
        else if (entity.Id != guid)
        {
            // Prevent accidental change of Id
            throw new InvalidOperationException("Entity Id does not match the id parameter.");
        }
        entity.ModifiedAt = DateTime.UtcNow;
        var filter = Builders<T>.Filter.Eq(e => e.Id, guid);
        var result = await _collection.ReplaceOneAsync(filter, entity, cancellationToken: ct);
        return result.ModifiedCount == 1;
    }

    public async Task<long> DeleteAsync(string id, CancellationToken ct = default)
    {
        var guid = Guid.Parse(id);
        var filter = Builders<T>.Filter.Eq(e => e.Id, guid);
        var result = await _collection.DeleteOneAsync(filter, ct);
        return result.DeletedCount;
    }

    public async Task<long> DeleteManyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
    {
        var result = await _collection.DeleteManyAsync(predicate, ct);
        return result.DeletedCount;
    }
}
