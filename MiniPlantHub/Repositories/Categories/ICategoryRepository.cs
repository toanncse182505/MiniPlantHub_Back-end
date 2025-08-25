using MiniPlantHub.Data.Entities;

namespace MiniPlantHub.Repositories.Categories;

public interface ICategoryRepository
{
    Task<Category> GetByIdAsync(int id);
    Task<Category> GetByIdWithDetailsAsync(int id);
    Task<IEnumerable<Category>> GetAllAsync();
    Task<IEnumerable<Category>> GetAllWithHierarchyAsync();
    Task<IEnumerable<Category>> GetParentCategoriesAsync();
    Task<IEnumerable<Category>> GetSubCategoriesAsync(int parentId);
    Task<Category> AddAsync(Category category);
    Task<Category> UpdateAsync(Category category);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<bool> HasChildrenAsync(int id);
    Task<bool> NameExistsAsync(string name, int? excludeId = null);
}