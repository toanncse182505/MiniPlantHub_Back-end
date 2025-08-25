using Microsoft.EntityFrameworkCore;
using MiniPlantHub.Data;
using MiniPlantHub.Data.Entities;

namespace MiniPlantHub.Repositories.Products;

    public class ProductRepository : IProductRepository
    {
        private readonly PlantDbContext _context;

        public ProductRepository(PlantDbContext context)
        {
            _context = context;
        }

        public async Task<Product> GetByIdAsync(int id)
        {
            return await _context.Products.FindAsync(id);
        }

        public async Task<Product> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductAttributes)
                .Include(p => p.ProductImages.OrderBy(img => img.SortOrder))
                .Include(p => p.Reviews.Where(r => r.IsApproved))
                    .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductImages.Where(img => img.IsPrimary))
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.CreatedDate)
                .ToListAsync();
        }

        public async Task<(IEnumerable<Product> products, int totalCount)> GetPagedAsync(
            int? categoryId, bool? isFeatured, decimal? minPrice, decimal? maxPrice,
            string search, int page, int pageSize, string orderBy, bool descending)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Include(p => p.ProductImages.Where(img => img.IsPrimary))
                .Where(p => p.IsActive);

            // Apply filters
            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId);

            if (isFeatured.HasValue)
                query = query.Where(p => p.IsFeatured == isFeatured);

            if (minPrice.HasValue)
                query = query.Where(p => (p.SalePrice ?? p.Price) >= minPrice);

            if (maxPrice.HasValue)
                query = query.Where(p => (p.SalePrice ?? p.Price) <= maxPrice);

            if (!string.IsNullOrEmpty(search))
                query = query.Where(p => p.Name.Contains(search) || 
                                   p.Description.Contains(search) ||
                                   p.SKU.Contains(search));

            // Apply sorting
            query = orderBy.ToLower() switch
            {
                "name" => descending ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
                "price" => descending ? query.OrderByDescending(p => p.SalePrice ?? p.Price) : query.OrderBy(p => p.SalePrice ?? p.Price),
                "stock" => descending ? query.OrderByDescending(p => p.StockQuantity) : query.OrderBy(p => p.StockQuantity),
                _ => descending ? query.OrderByDescending(p => p.CreatedDate) : query.OrderBy(p => p.CreatedDate)
            };

            // Get total count before pagination
            var totalCount = await query.CountAsync();

            // Apply pagination
            var products = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (products, totalCount);
        }
        
        public async Task<IEnumerable<Product>> GetByIdsAsync(IEnumerable<int> ids)
        {
            return await _context.Products
                .Where(p => ids.Contains(p.Id) && p.IsActive)
                .ToListAsync();
        }


        public async Task<Product> GetBySkuAsync(string sku)
        {
            return await _context.Products.FirstOrDefaultAsync(p => p.SKU == sku);
        }

        public async Task<bool> ExistsBySkuAsync(string sku, int? excludeId = null)
        {
            var query = _context.Products.Where(p => p.SKU == sku);
            
            if (excludeId.HasValue)
                query = query.Where(p => p.Id != excludeId);

            return await query.AnyAsync();
        }

        public async Task<Product> AddAsync(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            // Load với related data
            return await GetByIdWithDetailsAsync(product.Id);
        }

        public async Task<Product> UpdateAsync(Product product)
        {
            product.UpdatedDate = DateTime.UtcNow;
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await GetByIdAsync(id);
            if (product == null) return false;

            // Soft delete
            product.IsActive = false;
            product.UpdatedDate = DateTime.UtcNow;
            
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<string> GenerateSkuAsync()
        {
            var lastProduct = await _context.Products
                .OrderByDescending(p => p.Id)
                .FirstOrDefaultAsync();

            var nextId = (lastProduct?.Id ?? 0) + 1;
            return $"PROD-{nextId:D6}";
        }

        public async Task<bool> CategoryExistsAsync(int categoryId)
        {
            return await _context.Categories
                .AnyAsync(c => c.Id == categoryId && c.IsActive);
        }
    }