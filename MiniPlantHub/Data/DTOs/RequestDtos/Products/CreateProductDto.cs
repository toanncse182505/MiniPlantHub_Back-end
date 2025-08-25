using System.ComponentModel.DataAnnotations;

namespace MiniPlantHub.Data.DTOs;

    public class CreateProductDto
    {
        [Required(ErrorMessage = "Tên sản phẩm là bắt buộc")]
        [StringLength(200, ErrorMessage = "Tên sản phẩm không được vượt quá 200 ký tự")]
        public string Name { get; set; }

        [StringLength(100, ErrorMessage = "SKU không được vượt quá 100 ký tự")]
        public string SKU { get; set; }

        [Required(ErrorMessage = "CategoryId là bắt buộc")]
        public int CategoryId { get; set; }

        [StringLength(1000, ErrorMessage = "Mô tả không được vượt quá 1000 ký tự")]
        public string Description { get; set; }

        [StringLength(2000, ErrorMessage = "Mô tả chi tiết không được vượt quá 2000 ký tự")]
        public string DetailedDescription { get; set; }

        [Required(ErrorMessage = "Giá sản phẩm là bắt buộc")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá phải lớn hơn hoặc bằng 0")]
        public decimal Price { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Giá sale phải lớn hơn hoặc bằng 0")]
        public decimal? SalePrice { get; set; }

        [Required(ErrorMessage = "Số lượng kho là bắt buộc")]
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng kho phải lớn hơn hoặc bằng 0")]
        public int StockQuantity { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsFeatured { get; set; } = false;

        public List<CreateProductAttributeDto> ProductAttributes { get; set; } = new();
        
        public List<CreateProductImageDto> ProductImages { get; set; } = new();
    }