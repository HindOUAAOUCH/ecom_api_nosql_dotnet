using ECOM_API_NOSQL_DOTNET.Models;

namespace ECOM_API_NOSQL_DOTNET.MongoDb.Interface
{
    public interface IOrderRepository
    {
        Task<List<Order>> GetAllAsync();
        Task<Order?> GetByIdAsync(string id);
        Task<List<Order>> GetByCustomerIdAsync(string customerId);
        Task<List<Order>> GetByStatusAsync(string status);
        Task<Order> CreateAsync(Order order);
        Task<bool> UpdateAsync(string id, Order order);
        Task<bool> DeleteAsync(string id);
        Task<bool> ExistsAsync(string id);
        Task<PagedResult<Order>> GetPagedAsync(int pageNumber, int pageSize);
    }
}