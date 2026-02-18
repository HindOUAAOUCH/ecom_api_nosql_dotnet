using ECOM_API_NOSQL_DOTNET.Models;
using ECOM_API_NOSQL_DOTNET.MongoDb.Interface;
using ECOM_API_NOSQL_DOTNET.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace ECOM_API_NOSQL_DOTNET.MongoDb.Repository
{
    public class OrderRepository : IOrderRepository
    {
        private readonly IMongoCollection<Order> _ordersCollection;

        public OrderRepository(IMongoClientFactory mongoClientFactory, IOptions<MongoDbConfiguration> options)
        {
            var collectionName = options.Value.Collections?["Orders"] ?? "Orders";
            _ordersCollection = mongoClientFactory.GetMongoCollection<Order>(collectionName);
        }

        public async Task<List<Order>> GetAllAsync()
        {
            return await _ordersCollection.Find(_ => true).ToListAsync()
                .ConfigureAwait(false);
        }

        public async Task<Order?> GetByIdAsync(string id)
        {
            return await _ordersCollection.Find(o => o.Id == id).FirstOrDefaultAsync()
                .ConfigureAwait(false);
        }

        public async Task<List<Order>> GetByCustomerIdAsync(string customerId)
        {
            return await _ordersCollection.Find(o => o.CustomerId == customerId).ToListAsync()
                .ConfigureAwait(false);
        }

        public async Task<List<Order>> GetByStatusAsync(string status)
        {
            return await _ordersCollection.Find(o => o.Status == status).ToListAsync()
                .ConfigureAwait(false);
        }

        public async Task<Order> CreateAsync(Order order)
        {
            order.DateOrder = DateTime.UtcNow;
            await _ordersCollection.InsertOneAsync(order)
                .ConfigureAwait(false);
            return order;
        }

        public async Task<bool> UpdateAsync(string id, Order order)
        {
            var result = await _ordersCollection.ReplaceOneAsync(o => o.Id == id, order)
                .ConfigureAwait(false);
            return result.ModifiedCount > 0;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var result = await _ordersCollection.DeleteOneAsync(o => o.Id == id)
                .ConfigureAwait(false);
            return result.DeletedCount > 0;
        }

        public async Task<bool> ExistsAsync(string id)
        {
            var count = await _ordersCollection.CountDocumentsAsync(o => o.Id == id)
                .ConfigureAwait(false);
            return count > 0;
        }
        public async Task<PagedResult<Order>> GetPagedAsync(int pageNumber, int pageSize)
        {
            var totalCount = await _ordersCollection.CountDocumentsAsync(_ => true)
                .ConfigureAwait(false);

            var skip = (pageNumber - 1) * pageSize;

            var orders = await _ordersCollection
                .Find(_ => true)
                .Skip(skip)
                .Limit(pageSize)
                .ToListAsync()
                .ConfigureAwait(false);

            return new PagedResult<Order>
            {
                Items = orders,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = (int)totalCount
            };
        }
    }
}