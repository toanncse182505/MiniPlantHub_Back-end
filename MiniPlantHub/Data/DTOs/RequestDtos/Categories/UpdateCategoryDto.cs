using System.ComponentModel.DataAnnotations;

namespace MiniPlantHub.Data.DTOs.RequestDtos.Categories;

public class UpdateCategoryDto
{
    [Required(ErrorMessage = "Tên danh mục là bắt buộc")]
    [StringLength(100, ErrorMessage = "Tên danh mục không được vượt quá 100 ký tự")]
    public string Name { get; set; }

    [StringLength(500, ErrorMessage = "Mô tả không được vượt quá 500 ký tự")]
    public string Description { get; set; }

    [StringLength(200, ErrorMessage = "URL hình ảnh không được vượt quá 200 ký tự")]
    [Url(ErrorMessage = "URL hình ảnh không đúng định dạng")]
    public string ImageUrl { get; set; }

    public bool IsActive { get; set; } = true;

    public int? ParentCategoryId { get; set; }
}