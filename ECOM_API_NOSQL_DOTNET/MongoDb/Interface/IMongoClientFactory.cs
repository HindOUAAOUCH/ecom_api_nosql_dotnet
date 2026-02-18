using MongoDB.Bson;
using MongoDB.Driver;

namespace ECOM_API_NOSQL_DOTNET.MongoDb.Interface
{
    public interface IMongoClientFactory
    {
        IMongoCollection<TDocument> GetMongoCollection<TDocument>(string collectionName) where TDocument : class, new();
    }
}
