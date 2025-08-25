using MiniPlantHub.Data.DTOs;
using MiniPlantHub.Data.Entities;

namespace MiniPlantHub.Services.Products;

public interface IProductService
{
    Task<object> CreateProductAsync(CreateProductDto productDto);
    Task<object> GetProductByIdAsync(int id);
    Task<object> GetProductsAsync(int? categoryId, bool? isFeatured, decimal? minPrice, 
        decimal? maxPrice, string search, int page, int pageSize, string orderBy, bool descending);
    Task<Product> UpdateProductAsync(int id, UpdateProductDto productDto);
    Task<bool> DeleteProductAsync(int id);
    Task<IEnumerable<ProductAttribute>> GetProductAttributesAsync(int id);
    Task<IEnumerable<ProductImage>> GetProductImagesAsync(int id);
}