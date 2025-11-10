using MongoDB.Driver;

namespace mydotnet.Repository.Database;

public sealed class MongoDbContext
{
    public IMongoDatabase Database { get; }

    public MongoDbContext(MongoSettings settings)
    {
        var client = new MongoClient(settings.ConnectionString);
        Database = client.GetDatabase(settings.Database);
    }

    public IMongoCollection<T> GetCollection<T>() =>
        Database.GetCollection<T>(CollectionName(typeof(T)));

    private static string CollectionName(Type t)
    {
        // Use the exact type name as the collection name to avoid incorrect pluralization
        return t.Name;
    }
}
