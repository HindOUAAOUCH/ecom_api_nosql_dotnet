using ECOM_API_NOSQL_DOTNET.Models;

namespace ECOM_API_NOSQL_DOTNET.Services.Interface
{
    public interface ICustomerService
    {
        Task<List<Customer>> GetAllCustomersAsync();
        Task<Customer?> GetCustomerByIdAsync(string id);
        Task<Customer?> GetCustomerByEmailAsync(string email);
        Task<Customer> CreateCustomerAsync(Customer customer);
        Task<Customer?> UpdateCustomerAsync(string id, Customer customer);
        Task<bool> DeleteCustomerAsync(string id);
        Task<PagedResult<Customer>> GetCustomersPagedAsync(int pageNumber, int pageSize);

    }
}