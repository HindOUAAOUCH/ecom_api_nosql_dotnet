using ECOM_API_NOSQL_DOTNET.Models;
using ECOM_API_NOSQL_DOTNET.MongoDb.Interface;
using ECOM_API_NOSQL_DOTNET.Settings;
using Microsoft.Extensions.Options; 
using MongoDB.Driver;

namespace ECOM_API_NOSQL_DOTNET.MongoDb.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly IMongoCollection<Product> _productsCollection;

        public ProductRepository(IMongoClientFactory mongoClientFactory, IOptions<MongoDbConfiguration> options)
        {
            var collectionName = options.Value.Collections?["Products"] ?? "Products";
            _productsCollection = mongoClientFactory.GetMongoCollection<Product>(collectionName);
        }
        public async Task<List<Product>> GetAllAsync()
        {
            return await _productsCollection.Find(_ => true).ToListAsync()
                .ConfigureAwait(false);
        }
        public async Task<Product?> GetByIdAsync(string id)
        {
            return await _productsCollection.Find(p => p.Id == id).FirstOrDefaultAsync()
                .ConfigureAwait(false);
        }
        public async Task<List<Product>> GetByCategorieAsync(string categorie)
        {
            return await _productsCollection.Find(p => p.Categorie == categorie).ToListAsync()
                .ConfigureAwait(false);
        }
        public async Task<Product> CreateAsync(Product product)
        {
            product.DateAjout = DateTime.UtcNow;
            await _productsCollection.InsertOneAsync(product)
                .ConfigureAwait(false);
            return product;
        }
        public async Task<bool> UpdateAsync(string id, Product product)
        {
            var result = await _productsCollection.ReplaceOneAsync(p => p.Id == id, product)
                .ConfigureAwait(false);
            return result.ModifiedCount > 0;
        }
        public async Task<bool> DeleteAsync(string id)
        {
            var result = await _productsCollection.DeleteOneAsync(p => p.Id == id)
                .ConfigureAwait(false);
            return result.DeletedCount > 0;
        }
        public async Task<bool> ExistsAsync(string id)
        {
            var count = await _productsCollection.CountDocumentsAsync(p => p.Id == id)
                .ConfigureAwait(false);
            return count > 0;
        }
        public async Task<PagedResult<Product>> GetPagedAsync(int pageNumber, int pageSize)
        {
            var totalCount = await _productsCollection.CountDocumentsAsync(_ => true)
                .ConfigureAwait(false);

            var skip = (pageNumber - 1) * pageSize;

            var products = await _productsCollection
                .Find(_ => true)
                .Skip(skip)
                .Limit(pageSize)
                .ToListAsync()
                .ConfigureAwait(false);

            return new PagedResult<Product>
            {
                Items = products,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = (int)totalCount
            };
        }
    }
}
