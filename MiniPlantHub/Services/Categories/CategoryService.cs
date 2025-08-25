using MiniPlantHub.Data.DTOs.RequestDtos.Categories;
using MiniPlantHub.Data.Entities;
using MiniPlantHub.Repositories.Categories;

namespace MiniPlantHub.Services.Categories;

    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<Category> CreateCategoryAsync(CreateCategoryDto dto)
        {
            // Business validations
            if (await _categoryRepository.NameExistsAsync(dto.Name))
            {
                throw new ArgumentException($"Tên danh mục '{dto.Name}' đã tồn tại.");
            }

            // Kiểm tra parent category tồn tại
            if (dto.ParentCategoryId.HasValue)
            {
                if (!await _categoryRepository.ExistsAsync(dto.ParentCategoryId.Value))
                {
                    throw new ArgumentException($"Parent Category Id {dto.ParentCategoryId} không tồn tại.");
                }
            }

            var category = new Category
            {
                Name = dto.Name,
                Description = dto.Description,
                ImageUrl = dto.ImageUrl,
                IsActive = dto.IsActive,
                ParentCategoryId = dto.ParentCategoryId
            };

            return await _categoryRepository.AddAsync(category);
        }

        public async Task<object> GetCategoryByIdAsync(int id)
        {
            var category = await _categoryRepository.GetByIdWithDetailsAsync(id);
            if (category == null)
            {
                throw new KeyNotFoundException($"Category với ID {id} không tồn tại.");
            }

            return new
            {
                category.Id,
                category.Name,
                category.Description,
                category.ImageUrl,
                category.IsActive,
                category.ParentCategoryId,
                ParentCategory = category.ParentCategory?.Name,
                SubCategories = category.SubCategories.Select(sub => new
                {
                    sub.Id,
                    sub.Name,
                    sub.Description,
                    sub.ImageUrl,
                    sub.IsActive
                }),
                ProductCount = category.Products.Count(p => p.IsActive)
            };
        }

        public async Task<object> GetAllCategoriesAsync()
        {
            var categories = await _categoryRepository.GetAllWithHierarchyAsync();

            return categories.Select(c => new
            {
                c.Id,
                c.Name,
                c.Description,
                c.ImageUrl,
                c.IsActive,
                c.ParentCategoryId,
                SubCategories = c.SubCategories.Select(sub => new
                {
                    sub.Id,
                    sub.Name,
                    sub.Description,
                    sub.ImageUrl,
                    sub.IsActive
                }),
                SubCategoryCount = c.SubCategories.Count
            });
        }

        public async Task<object> GetParentCategoriesAsync()
        {
            var parentCategories = await _categoryRepository.GetParentCategoriesAsync();

            return parentCategories.Select(c => new
            {
                c.Id,
                c.Name,
                c.Description,
                c.ImageUrl,
                c.IsActive
            });
        }

        public async Task<object> GetSubCategoriesAsync(int parentId)
        {
            if (!await _categoryRepository.ExistsAsync(parentId))
            {
                throw new KeyNotFoundException($"Parent Category với ID {parentId} không tồn tại.");
            }

            var subCategories = await _categoryRepository.GetSubCategoriesAsync(parentId);

            return subCategories.Select(c => new
            {
                c.Id,
                c.Name,
                c.Description,
                c.ImageUrl,
                c.IsActive,
                c.ParentCategoryId
            });
        }

        public async Task<Category> UpdateCategoryAsync(int id, UpdateCategoryDto dto)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                throw new KeyNotFoundException($"Category với ID {id} không tồn tại.");
            }

            // Kiểm tra tên unique (ngoại trừ category hiện tại)
            if (await _categoryRepository.NameExistsAsync(dto.Name, id))
            {
                throw new ArgumentException($"Tên danh mục '{dto.Name}' đã tồn tại.");
            }

            // Kiểm tra parent category tồn tại
            if (dto.ParentCategoryId.HasValue)
            {
                if (dto.ParentCategoryId == id)
                {
                    throw new ArgumentException("Category không thể là parent của chính nó.");
                }

                if (!await _categoryRepository.ExistsAsync(dto.ParentCategoryId.Value))
                {
                    throw new ArgumentException($"Parent Category Id {dto.ParentCategoryId} không tồn tại.");
                }
            }

            // Update fields
            category.Name = dto.Name;
            category.Description = dto.Description;
            category.ImageUrl = dto.ImageUrl;
            category.IsActive = dto.IsActive;
            category.ParentCategoryId = dto.ParentCategoryId;

            return await _categoryRepository.UpdateAsync(category);
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                throw new KeyNotFoundException($"Category với ID {id} không tồn tại.");
            }

            // Kiểm tra có subcategories không
            if (await _categoryRepository.HasChildrenAsync(id))
            {
                throw new InvalidOperationException("Không thể xóa category có subcategories. Vui lòng xóa subcategories trước.");
            }

            return await _categoryRepository.DeleteAsync(id);
        }
    }