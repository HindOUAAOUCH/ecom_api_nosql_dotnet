using ECOM_API_NOSQL_DOTNET.Models;
using ECOM_API_NOSQL_DOTNET.MongoDb.Interface;
using ECOM_API_NOSQL_DOTNET.MongoDb.Repository;
using ECOM_API_NOSQL_DOTNET.Services.Interface;

namespace ECOM_API_NOSQL_DOTNET.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ILogger<OrderService> _logger;

        public OrderService(IOrderRepository orderRepository, ILogger<OrderService> logger)
        {
            _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<List<Order>> GetAllOrdersAsync()
        {
            try
            {
                _logger.LogInformation("Retrieving all orders");
                return await _orderRepository.GetAllAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all orders");
                throw;
            }
        }

        public async Task<Order?> GetOrderByIdAsync(string id)
        {
            try
            {
                _logger.LogInformation("Retrieving order with ID: {OrderId}", id);
                return await _orderRepository.GetByIdAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving order with ID: {OrderId}", id);
                throw;
            }
        }

        public async Task<List<Order>> GetOrdersByCustomerIdAsync(string customerId)
        {
            try
            {
                _logger.LogInformation("Retrieving orders for customer: {CustomerId}", customerId);
                return await _orderRepository.GetByCustomerIdAsync(customerId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving orders for customer: {CustomerId}", customerId);
                throw;
            }
        }

        public async Task<List<Order>> GetOrdersByStatusAsync(string status)
        {
            try
            {
                _logger.LogInformation("Retrieving orders with status: {Status}", status);
                return await _orderRepository.GetByStatusAsync(status);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving orders with status: {Status}", status);
                throw;
            }
        }

        public async Task<Order> CreateOrderAsync(Order order)
        {
            try
            {
                _logger.LogInformation("Creating new order for customer: {CustomerId}", order.CustomerId);
                return await _orderRepository.CreateAsync(order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating order");
                throw;
            }
        }

        public async Task<Order?> UpdateOrderAsync(string id, Order order)
        {
            try
            {
                _logger.LogInformation("Updating order with ID: {OrderId}", id);

                var existing = await _orderRepository.GetByIdAsync(id);
                if (existing == null)
                {
                    _logger.LogWarning("Order with ID: {OrderId} not found", id);
                    return null;
                }

                order.Id = id;
                var updated = await _orderRepository.UpdateAsync(id, order);
                return updated ? order : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating order with ID: {OrderId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteOrderAsync(string id)
        {
            try
            {
                _logger.LogInformation("Deleting order with ID: {OrderId}", id);

                var exists = await _orderRepository.ExistsAsync(id);
                if (!exists)
                {
                    _logger.LogWarning("Order with ID: {OrderId} not found", id);
                    return false;
                }

                return await _orderRepository.DeleteAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting order with ID: {OrderId}", id);
                throw;
            }
        }
     
        public async Task<PagedResult<Order>> GetOrdersPagedAsync(int pageNumber, int pageSize)
        {
            try
            {
                _logger.LogInformation("Retrieving page {Page} with {Size} orders", pageNumber, pageSize);
                return await _orderRepository.GetPagedAsync(pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving paged orders");
                throw;
            }
        }
    }
}