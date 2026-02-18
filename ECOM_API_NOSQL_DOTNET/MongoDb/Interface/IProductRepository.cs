using ECOM_API_NOSQL_DOTNET.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ECOM_API_NOSQL_DOTNET.MongoDb.Interface
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(string id);
        Task<List<Product>> GetByCategorieAsync(string categorie);
        Task<Product> CreateAsync(Product product);
        Task<bool> UpdateAsync(string id, Product product);
        Task<bool> DeleteAsync(string id);
        Task<bool> ExistsAsync(string id);
        Task<PagedResult<Product>> GetPagedAsync(int pageNumber, int pageSize);
    }
}