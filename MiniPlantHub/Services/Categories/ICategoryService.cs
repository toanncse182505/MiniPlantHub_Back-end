using MiniPlantHub.Data.DTOs.RequestDtos.Categories;
using MiniPlantHub.Data.Entities;

namespace MiniPlantHub.Services.Categories;

public interface ICategoryService
{
    Task<Category> CreateCategoryAsync(CreateCategoryDto dto);
    Task<object> GetCategoryByIdAsync(int id);
    Task<object> GetAllCategoriesAsync();
    Task<object> GetParentCategoriesAsync();
    Task<object> GetSubCategoriesAsync(int parentId);
    Task<Category> UpdateCategoryAsync(int id, UpdateCategoryDto dto);
    Task<bool> DeleteCategoryAsync(int id);
}