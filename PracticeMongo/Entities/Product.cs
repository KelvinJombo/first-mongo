using MongoDB.Bson.Serialization.Attributes;

namespace PracticeMongo.Entities
{
    public class Product
    {
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string? Id { get; set; }
        public string? ProductName { get; set; }
        public decimal Price { get; set; }
    }
}
