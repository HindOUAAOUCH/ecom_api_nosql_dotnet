using ECOM_API_NOSQL_DOTNET.Models;
using ECOM_API_NOSQL_DOTNET.MongoDb.Interface;
using ECOM_API_NOSQL_DOTNET.Services.Interface;

namespace ECOM_API_NOSQL_DOTNET.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly ILogger<CustomerService> _logger;

        public CustomerService(ICustomerRepository customerRepository, ILogger<CustomerService> logger)
        {
            _customerRepository = customerRepository ?? throw new ArgumentNullException(nameof(customerRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<List<Customer>> GetAllCustomersAsync()
        {
            try
            {
                _logger.LogInformation("Retrieving all customers");
                return await _customerRepository.GetAllAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all customers");
                throw;
            }
        }

        public async Task<Customer?> GetCustomerByIdAsync(string id)
        {
            try
            {
                _logger.LogInformation("Retrieving customer with ID: {CustomerId}", id);
                return await _customerRepository.GetByIdAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving customer with ID: {CustomerId}", id);
                throw;
            }
        }

        public async Task<Customer?> GetCustomerByEmailAsync(string email)
        {
            try
            {
                _logger.LogInformation("Retrieving customer with email: {Email}", email);
                return await _customerRepository.GetByEmailAsync(email);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving customer with email: {Email}", email);
                throw;
            }
        }

        public async Task<Customer> CreateCustomerAsync(Customer customer)
        {
            try
            {
                _logger.LogInformation("Creating new customer: {Email}", customer.Email);
                return await _customerRepository.CreateAsync(customer);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating customer");
                throw;
            }
        }

        public async Task<Customer?> UpdateCustomerAsync(string id, Customer customer)
        {
            try
            {
                _logger.LogInformation("Updating customer with ID: {CustomerId}", id);

                var existing = await _customerRepository.GetByIdAsync(id);
                if (existing == null)
                {
                    _logger.LogWarning("Customer with ID: {CustomerId} not found", id);
                    return null;
                }

                customer.Id = id;
                var updated = await _customerRepository.UpdateAsync(id, customer);
                return updated ? customer : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating customer with ID: {CustomerId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteCustomerAsync(string id)
        {
            try
            {
                _logger.LogInformation("Deleting customer with ID: {CustomerId}", id);

                var exists = await _customerRepository.ExistsAsync(id);
                if (!exists)
                {
                    _logger.LogWarning("Customer with ID: {CustomerId} not found", id);
                    return false;
                }

                return await _customerRepository.DeleteAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting customer with ID: {CustomerId}", id);
                throw;
            }
        }
        public async Task<PagedResult<Customer>> GetCustomersPagedAsync(int pageNumber, int pageSize)
        {
            try
            {
                _logger.LogInformation("Retrieving page {Page} with {Size} customers", pageNumber, pageSize);
                return await _customerRepository.GetPagedAsync(pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving paged customers");
                throw;
            }
        }
    }
}