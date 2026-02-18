using ECOM_API_NOSQL_DOTNET.Models;

namespace ECOM_API_NOSQL_DOTNET.Services.Interface
{
    public interface IProductService
    {
        Task<List<Product>> GetAllProductsAsync();
        Task<Product?> GetProductByIdAsync(string id);
        Task<List<Product>> GetProductsByCategorieAsync(string categorie);
        Task<Product> CreateProductAsync(Product product);
        Task<Product?> UpdateProductAsync(string id, Product product); 
        Task<bool> DeleteProductAsync(string id);
        Task<PagedResult<Product>> GetProductsPagedAsync(int pageNumber, int pageSize);
    }
}