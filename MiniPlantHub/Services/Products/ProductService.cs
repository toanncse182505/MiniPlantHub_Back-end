using MiniPlantHub.Data.DTOs;
using MiniPlantHub.Data.Entities;
using MiniPlantHub.Repositories.Products;

namespace MiniPlantHub.Services.Products;

    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

         public async Task<object> CreateProductAsync(CreateProductDto productDto) // ← Đổi return type
        {
            // Business validations
            if (!await _productRepository.CategoryExistsAsync(productDto.CategoryId))
            {
                throw new ArgumentException($"Category Id {productDto.CategoryId} không tồn tại hoặc đã bị vô hiệu hóa.");
            }

            // Kiểm tra SKU unique
            if (!string.IsNullOrEmpty(productDto.SKU))
            {
                if (await _productRepository.ExistsBySkuAsync(productDto.SKU))
                {
                    throw new ArgumentException($"SKU '{productDto.SKU}' đã tồn tại.");
                }
            }

            // Validation SalePrice
            if (productDto.SalePrice.HasValue && productDto.SalePrice > productDto.Price)
            {
                throw new ArgumentException("Giá sale không được lớn hơn giá gốc.");
            }

            // Tạo SKU tự động nếu không được cung cấp
            if (string.IsNullOrEmpty(productDto.SKU))
            {
                productDto.SKU = await _productRepository.GenerateSkuAsync();
            }

            // Tạo Product entity
            var product = MapToProduct(productDto);

            // Thêm ProductAttributes
            foreach (var attrDto in productDto.ProductAttributes)
            {
                var attribute = new ProductAttribute
                {
                    AttributeName = attrDto.AttributeName,
                    AttributeValue = attrDto.AttributeValue,
                    Unit = attrDto.Unit
                };
                product.ProductAttributes.Add(attribute);
            }

            // Thêm ProductImages
            AddProductImages(product, productDto.ProductImages, productDto.Name);

            // Save product to database
            var savedProduct = await _productRepository.AddAsync(product);

            // Load lại product với related data để trả về
            var productWithDetails = await _productRepository.GetByIdWithDetailsAsync(savedProduct.Id);

            // Trả về DTO object thay vì entity
            return new
            {
                productWithDetails.Id,
                productWithDetails.Name,
                productWithDetails.SKU,
                productWithDetails.CategoryId,
                Category = productWithDetails.Category?.Name ?? "Unknown", // Safe navigation
                productWithDetails.Description,
                productWithDetails.DetailedDescription,
                productWithDetails.Price,
                productWithDetails.SalePrice,
                productWithDetails.StockQuantity,
                productWithDetails.IsActive,
                productWithDetails.IsFeatured,
                productWithDetails.CreatedDate,
                productWithDetails.UpdatedDate,
                ProductAttributes = productWithDetails.ProductAttributes.Select(pa => new
                {
                    pa.AttributeName,
                    pa.AttributeValue,
                    pa.Unit
                }),
                ProductImages = productWithDetails.ProductImages.Select(pi => new
                {
                    pi.ImageUrl,
                    pi.AltText,
                    pi.IsPrimary,
                    pi.SortOrder
                }),
                AverageRating = 0.0, // Product mới tạo chưa có reviews
                ReviewCount = 0      // Product mới tạo chưa có reviews
            };
        }

        public async Task<object> GetProductByIdAsync(int id)
        {
            var product = await _productRepository.GetByIdWithDetailsAsync(id);
            if (product == null)
            {
                throw new KeyNotFoundException($"Product với ID {id} không tồn tại.");
            }

            // Tính average rating
            var avgRating = product.Reviews.Any() ? 
                Math.Round(product.Reviews.Average(r => r.Rating), 1) : 0;

            return new
            {
                product.Id,
                product.Name,
                product.SKU,
                product.CategoryId,
                Category = product.Category.Name,
                product.Description,
                product.DetailedDescription,
                product.Price,
                product.SalePrice,
                product.StockQuantity,
                product.IsActive,
                product.IsFeatured,
                product.CreatedDate,
                product.UpdatedDate,
                ProductAttributes = product.ProductAttributes.Select(pa => new
                {
                    pa.AttributeName,
                    pa.AttributeValue,
                    pa.Unit
                }),
                ProductImages = product.ProductImages.Select(pi => new
                {
                    pi.ImageUrl,
                    pi.AltText,
                    pi.IsPrimary,
                    pi.SortOrder
                }),
                AverageRating = avgRating,
                ReviewCount = product.Reviews.Count
            };
        }

        public async Task<object> GetProductsAsync(int? categoryId, bool? isFeatured, decimal? minPrice, 
            decimal? maxPrice, string search, int page, int pageSize, string orderBy, bool descending)
        {
            var (products, totalCount) = await _productRepository.GetPagedAsync(
                categoryId, isFeatured, minPrice, maxPrice, search, page, pageSize, orderBy, descending);

            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var productList = products.Select(p => new
            {
                p.Id,
                p.Name,
                p.SKU,
                CategoryName = p.Category.Name,
                p.Description,
                p.Price,
                p.SalePrice,
                p.StockQuantity,
                p.IsFeatured,
                p.CreatedDate,
                PrimaryImage = p.ProductImages.FirstOrDefault(img => img.IsPrimary)?.ImageUrl
            });

            return new
            {
                Data = productList,
                Pagination = new
                {
                    CurrentPage = page,
                    PageSize = pageSize,
                    TotalItems = totalCount,
                    TotalPages = totalPages,
                    HasNext = page < totalPages,
                    HasPrevious = page > 1
                },
                Filters = new { categoryId, isFeatured, minPrice, maxPrice, search, orderBy, descending }
            };
        }

        public async Task<Product> UpdateProductAsync(int id, UpdateProductDto productDto)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                throw new KeyNotFoundException($"Product với ID {id} không tồn tại.");
            }

            // Business validations
            if (!await _productRepository.CategoryExistsAsync(productDto.CategoryId))
            {
                throw new ArgumentException($"Category Id {productDto.CategoryId} không tồn tại hoặc đã bị vô hiệu hóa.");
            }

            // Kiểm tra SKU unique (ngoại trừ product hiện tại)
            if (!string.IsNullOrEmpty(productDto.SKU) && productDto.SKU != product.SKU)
            {
                if (await _productRepository.ExistsBySkuAsync(productDto.SKU, id))
                {
                    throw new ArgumentException($"SKU '{productDto.SKU}' đã tồn tại.");
                }
            }

            // Validation SalePrice
            if (productDto.SalePrice.HasValue && productDto.SalePrice > productDto.Price)
            {
                throw new ArgumentException("Giá sale không được lớn hơn giá gốc.");
            }

            // Update fields
            UpdateProductFields(product, productDto);

            return await _productRepository.UpdateAsync(product);
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            return await _productRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<ProductAttribute>> GetProductAttributesAsync(int id)
        {
            var product = await _productRepository.GetByIdWithDetailsAsync(id);
            if (product == null)
            {
                throw new KeyNotFoundException($"Product với ID {id} không tồn tại.");
            }
            return product.ProductAttributes;
        }

        public async Task<IEnumerable<ProductImage>> GetProductImagesAsync(int id)
        {
            var product = await _productRepository.GetByIdWithDetailsAsync(id);
            if (product == null)
            {
                throw new KeyNotFoundException($"Product với ID {id} không tồn tại.");
            }
            return product.ProductImages.OrderBy(img => img.SortOrder);
        }

        // Private helper methods
        private Product MapToProduct(CreateProductDto productDto)
        {
            return new Product
            {
                Name = productDto.Name,
                SKU = productDto.SKU,
                CategoryId = productDto.CategoryId,
                Description = productDto.Description,
                DetailedDescription = productDto.DetailedDescription,
                Price = productDto.Price,
                SalePrice = productDto.SalePrice,
                StockQuantity = productDto.StockQuantity,
                IsActive = productDto.IsActive,
                IsFeatured = productDto.IsFeatured,
                CreatedDate = DateTime.UtcNow
            };
        }

        private void AddProductImages(Product product, List<CreateProductImageDto> imagesDtos, string productName)
        {
            var hasPrimary = imagesDtos.Any(img => img.IsPrimary);
            for (int i = 0; i < imagesDtos.Count; i++)
            {
                var imgDto = imagesDtos[i];
                var image = new ProductImage
                {
                    ImageUrl = imgDto.ImageUrl,
                    AltText = imgDto.AltText ?? productName,
                    IsPrimary = hasPrimary ? imgDto.IsPrimary : (i == 0),
                    SortOrder = imgDto.SortOrder == 0 ? i + 1 : imgDto.SortOrder
                };
                product.ProductImages.Add(image);
            }
        }

        private void UpdateProductFields(Product product, UpdateProductDto productDto)
        {
            product.Name = productDto.Name;
            product.SKU = productDto.SKU;
            product.CategoryId = productDto.CategoryId;
            product.Description = productDto.Description;
            product.DetailedDescription = productDto.DetailedDescription;
            product.Price = productDto.Price;
            product.SalePrice = productDto.SalePrice;
            product.StockQuantity = productDto.StockQuantity;
            product.IsActive = productDto.IsActive;
            product.IsFeatured = productDto.IsFeatured;
        }
    }