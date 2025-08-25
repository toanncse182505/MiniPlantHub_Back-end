using MiniPlantHub.Data.Entities;

namespace MiniPlantHub.Repositories.Products;

public interface IProductRepository
{
    Task<Product> GetByIdAsync(int id);
    Task<IEnumerable<Product>> GetByIdsAsync(IEnumerable<int> ids);
    Task<Product> GetByIdWithDetailsAsync(int id);
    Task<IEnumerable<Product>> GetAllAsync();
    Task<(IEnumerable<Product> products, int totalCount)> GetPagedAsync(
        int? categoryId, bool? isFeatured, decimal? minPrice, decimal? maxPrice,
        string search, int page, int pageSize, string orderBy, bool descending);
    Task<Product> GetBySkuAsync(string sku);
    Task<bool> ExistsBySkuAsync(string sku, int? excludeId = null);
    Task<Product> AddAsync(Product product);
    Task<Product> UpdateAsync(Product product);
    Task<bool> DeleteAsync(int id);
    Task<string> GenerateSkuAsync();
    Task<bool> CategoryExistsAsync(int categoryId);
}