using ECOM_API_NOSQL_DOTNET.Models;
using ECOM_API_NOSQL_DOTNET.MongoDb.Interface;
using ECOM_API_NOSQL_DOTNET.MongoDb.Repository;
using ECOM_API_NOSQL_DOTNET.Services.Interface;

namespace ECOM_API_NOSQL_DOTNET.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ILogger<ProductService> _logger;
        public ProductService(IProductRepository productRepository, ILogger<ProductService> logger)
        {
            _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }
        public async Task<List<Product>> GetAllProductsAsync()
        {
            try
            {
                _logger.LogInformation("Retrieving all products");
                return await _productRepository.GetAllAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all products");
                throw;
            }
        }
        public async Task<Product?> GetProductByIdAsync(string id)
        {
            try
            {
                _logger.LogInformation("Retrieving product with ID: {ProductId}", id);
                return await _productRepository.GetByIdAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving product with ID: {ProductId}", id);
                throw;
            }
        }
        public async Task<List<Product>> GetProductsByCategorieAsync(string categorie)
        {
            try
            {
                _logger.LogInformation("Retrieving products in category: {Category}", categorie);
                return await _productRepository.GetByCategorieAsync(categorie);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving products in category: {Category}", categorie);
                throw;
            }
        }
        public async Task<Product> CreateProductAsync(Product product)
        {
            try
            {
                _logger.LogInformation("Creating new product: {ProductName}", product.Nom);

                return await _productRepository.CreateAsync(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating product: {ProductName}", product.Nom);
                throw;
            }
        }
        public async Task<Product?> UpdateProductAsync(string id, Product product)
        {
            try
            {
                _logger.LogInformation("Updating product with ID: {ProductId}", id);

                var existingProduct = await _productRepository.GetByIdAsync(id);
                if (existingProduct == null)
                {
                    _logger.LogWarning("Product with ID: {ProductId} not found", id);
                    return null;
                }

                product.Id = id;
                var updated = await _productRepository.UpdateAsync(id, product);

                return updated ? product : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating product with ID: {ProductId}", id);
                throw;
            }
        }
        public async Task<bool> DeleteProductAsync(string id)
        {
            try
            {
                _logger.LogInformation("Deleting product with ID: {ProductId}", id);

                var exists = await _productRepository.ExistsAsync(id);
                if (!exists)
                {
                    _logger.LogWarning("Product with ID: {ProductId} not found", id);
                    return false;
                }

                return await _productRepository.DeleteAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting product with ID: {ProductId}", id);
                throw;
            }
        }
        public async Task<PagedResult<Product>> GetProductsPagedAsync(int pageNumber, int pageSize)
        {
            try
            {
                _logger.LogInformation("Retrieving page {Page} with {Size} products", pageNumber, pageSize);
                return await _productRepository.GetPagedAsync(pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving paged products");
                throw;
            }
        }

    }
}
