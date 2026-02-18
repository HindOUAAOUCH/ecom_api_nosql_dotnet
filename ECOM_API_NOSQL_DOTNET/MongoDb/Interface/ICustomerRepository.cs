using ECOM_API_NOSQL_DOTNET.Models;

namespace ECOM_API_NOSQL_DOTNET.MongoDb.Interface
{
    public interface ICustomerRepository
    {
        Task<List<Customer>> GetAllAsync();
        Task<Customer?> GetByIdAsync(string id);
        Task<Customer?> GetByEmailAsync(string email);
        Task<Customer> CreateAsync(Customer customer);
        Task<bool> UpdateAsync(string id, Customer customer);
        Task<bool> DeleteAsync(string id);
        Task<bool> ExistsAsync(string id);
        Task<PagedResult<Customer>> GetPagedAsync(int pageNumber, int pageSize);

    }
}