using ECOM_API_NOSQL_DOTNET.MongoDb.Interface;
using ECOM_API_NOSQL_DOTNET.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using SharpCompress.Common;

namespace ECOM_API_NOSQL_DOTNET.MongoDb.Repository
{
    public class MongoClientFactory : IMongoClientFactory
    {
        protected readonly IMongoDatabase _database;

        protected readonly MongoClient _client;

        protected readonly IOptions<MongoDbConfiguration> _options;

        public MongoClientFactory(IOptions<MongoDbConfiguration> options)
        {
            _options = options ?? throw new ArgumentNullException(nameof(options));

            var connectionString = _options.Value.ConnectionString
                ?? throw new InvalidOperationException("MongoDB ConnectionString is not configured");

            var database = _options.Value.Database
                ?? throw new InvalidOperationException("MongoDB Database is not configured");

            _client = new MongoClient(connectionString);
            _database = _client.GetDatabase(database);

        }
        public IMongoCollection<TDocument> GetMongoCollection<TDocument>(string collectionName) where TDocument : class, new()
        {
            return _database.GetCollection<TDocument>(collectionName);
        }
    }
}
