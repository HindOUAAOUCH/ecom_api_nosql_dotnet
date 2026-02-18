using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ECOM_API_NOSQL_DOTNET.Models
{
    public class Product
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("nom")]
        public string Nom { get; set; } = string.Empty;

        [BsonElement("categorie")]
        public string Categorie { get; set; } = string.Empty;

        [BsonElement("prix")]
        public decimal Prix { get; set; }

        [BsonElement("stock")]
        public int Stock { get; set; }

        [BsonElement("specifications")]
        public ProductSpecifications? Specifications { get; set; }

        [BsonElement("tags")]
        public List<String> Tags { get; set; } = new();

        [BsonElement("dateAjout")]
        public DateTime DateAjout { get; set; }

    }
    public class ProductSpecifications
    {
        [BsonElement("processeur")]
        public string? Processeur { get; set; }

        [BsonElement("ram")]
        public string? Ram { get; set; }

        [BsonElement("stockage")]
        public string? Stockage { get; set; }
    }
}
