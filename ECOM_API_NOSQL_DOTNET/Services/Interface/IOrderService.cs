using ECOM_API_NOSQL_DOTNET.Models;

namespace ECOM_API_NOSQL_DOTNET.Services.Interface
{
    public interface IOrderService
    {
        Task<List<Order>> GetAllOrdersAsync();
        Task<Order?> GetOrderByIdAsync(string id);
        Task<List<Order>> GetOrdersByCustomerIdAsync(string customerId);
        Task<List<Order>> GetOrdersByStatusAsync(string status);
        Task<Order> CreateOrderAsync(Order order);
        Task<Order?> UpdateOrderAsync(string id, Order order);
        Task<bool> DeleteOrderAsync(string id);
        Task<PagedResult<Order>> GetOrdersPagedAsync(int pageNumber, int pageSize);
    }
}