using ECOM_API_NOSQL_DOTNET.Models;
using ECOM_API_NOSQL_DOTNET.MongoDb.Interface;
using ECOM_API_NOSQL_DOTNET.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace ECOM_API_NOSQL_DOTNET.MongoDb.Repository
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly IMongoCollection<Customer> _customersCollection;

        public CustomerRepository(IMongoClientFactory mongoClientFactory, IOptions<MongoDbConfiguration> options)
        {
            var collectionName = options.Value.Collections?["Customers"] ?? "Customers";
            _customersCollection = mongoClientFactory.GetMongoCollection<Customer>(collectionName);
        }

        public async Task<List<Customer>> GetAllAsync()
        {
            return await _customersCollection.Find(_ => true).ToListAsync()
                .ConfigureAwait(false);
        }

        public async Task<Customer?> GetByIdAsync(string id)
        {
            return await _customersCollection.Find(c => c.Id == id).FirstOrDefaultAsync()
                .ConfigureAwait(false);
        }

        public async Task<Customer?> GetByEmailAsync(string email)
        {
            return await _customersCollection.Find(c => c.Email == email).FirstOrDefaultAsync()
                .ConfigureAwait(false);
        }

        public async Task<Customer> CreateAsync(Customer customer)
        {
            customer.RegistrationDate = DateTime.UtcNow;
            await _customersCollection.InsertOneAsync(customer)
                .ConfigureAwait(false);
            return customer;
        }

        public async Task<bool> UpdateAsync(string id, Customer customer)
        {
            var result = await _customersCollection.ReplaceOneAsync(c => c.Id == id, customer)
                .ConfigureAwait(false);
            return result.ModifiedCount > 0;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var result = await _customersCollection.DeleteOneAsync(c => c.Id == id)
                .ConfigureAwait(false);
            return result.DeletedCount > 0;
        }

        public async Task<bool> ExistsAsync(string id)
        {
            var count = await _customersCollection.CountDocumentsAsync(c => c.Id == id)
                .ConfigureAwait(false);
            return count > 0;
        }
        public async Task<PagedResult<Customer>> GetPagedAsync(int pageNumber, int pageSize)
        {
            var totalCount = await _customersCollection.CountDocumentsAsync(_ => true)
                .ConfigureAwait(false);

            var skip = (pageNumber - 1) * pageSize;

            var customers = await _customersCollection
                .Find(_ => true)
                .Skip(skip)           
                .Limit(pageSize)      
                .ToListAsync()
                .ConfigureAwait(false);

            return new PagedResult<Customer>
            {
                Items = customers,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = (int)totalCount
            };
        }
    }
}