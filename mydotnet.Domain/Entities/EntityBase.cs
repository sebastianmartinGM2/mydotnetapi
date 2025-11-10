using MongoDB.Bson.Serialization.Attributes;
using mydotnet.Domain.Entities.Interfaces;

namespace mydotnet.Domain.Entities
{
    public class EntityBase : IEntityBase
    {
        [BsonId]
        public Guid Id { get; set; } = default!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ModifiedAt { get; set; } = DateTime.UtcNow;
    }
}
