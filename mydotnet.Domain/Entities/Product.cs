using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using mydotnet.Domain.Entities.Interfaces;

namespace mydotnet.Domain.Entities
{
    public class Product : EntityBase, IEntityBase
    {
        [BsonRepresentation(BsonType.String)]
        public string Name { get; set; }

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal Price { get; set; }

        public Guid CategoryId { get; set; }

        [BsonIgnore]
        public Category? Category { get; set; }

        public Guid BrandId { get; set; }

        [BsonIgnore]
        public Brand? Brand { get; set; }

        public string Color { get; set; }
    }
}


